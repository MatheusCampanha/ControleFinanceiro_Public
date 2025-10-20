using System.Globalization;
using ControleFinanceiro.Domain.Cards.DTO;
using ControleFinanceiro.Domain.Core.Commands;
using ControleFinanceiro.Domain.Core.Results;
using ControleFinanceiro.Domain.Expenses.Commands;
using ControleFinanceiro.Domain.Expenses.DTO;
using ControleFinanceiro.Domain.Expenses.Interfaces.Handlers;
using ControleFinanceiro.Domain.Expenses.Interfaces.Repositories;
using ControleFinanceiro.Domain.Expenses.Queries;
using ControleFinanceiro.Domain.Installments.Commands;
using ControleFinanceiro.Domain.Installments.Interfaces.Handlers;

namespace ControleFinanceiro.Domain.Expenses.Handlers
{
    public class ExpenseHandler(IExpenseRepository expenseRepository, IInstallmentHandler installmentHandler) : IExpenseHandler
    {
        private readonly IExpenseRepository _expenseRepository = expenseRepository;
        private readonly IInstallmentHandler _installmentHandler = installmentHandler;

        public async Task<Result<ExpenseDTO>> Handle()
        {
            return await _expenseRepository.GetAllResult();
        }

        public async Task<Result<ExpenseDTO>> Handle(CreateExpenseCommand command)
        {
            var errorResult = new Result<ExpenseDTO>();

            var uniqueResult = await _expenseRepository.GetByQueryResult(new GetExpenseQuery
            {
                Description = command.Description,
                PurchaseDate = command.PurchaseDate,
                EndDate = command.EndDate,
                TotalAmount = command.TotalAmount,
                InstallmentQty = command.InstallmentQty,
                IsRecurring = command.IsRecurring,
                CategoryId = command.CategoryId,
                CardId = command.CardId,
                IsActive = true,
                DueDate = command.DueDate
            });

            if (uniqueResult.Invalid)
            {
                errorResult.AddNotifications(uniqueResult);
                return errorResult;
            }

            if (uniqueResult.QueryResult.Itens.Count != 0)
            {
                errorResult.AddNotification("Dados", "Duplicados");
                return errorResult;
            }

            var expense = new Expense(
                command.Description,
                command.PurchaseDate,
                command.EndDate,
                command.TotalAmount,
                command.InstallmentQty,
                command.IsRecurring,
                command.CategoryId,
                command.CardId,
                command.DueDate,
                isActive: true
            );

            if (expense.Invalid)
            {
                errorResult.AddNotifications(expense);
                return errorResult;
            }

            var expenseResult = await _expenseRepository.Create(expense);
            if (expenseResult.Invalid)
            {
                errorResult.AddNotifications(expenseResult);
                return errorResult;
            }
            var createExpenseResult = expenseResult.QueryResult.Itens.First();

            var installmentResult = await _installmentHandler.Handle(new GenerateInstallmentsCommand(createExpenseResult));
            if (installmentResult.Invalid)
            {
                errorResult.AddNotifications(installmentResult);
                return errorResult;
            }

            // NOVO: Marcar como paga se a fatura do cartão já foi paga para o mês da primeira parcela
            if (command.CardId.HasValue)
            {
                // Descobrir o mês/ano da primeira parcela
                var firstInstallmentMonth = command.PurchaseDate.ToString("MM/yyyy");

                // Buscar se já existe alguma parcela desse cartão e mês marcada como paga
                var getInstallmentsResult = await _installmentHandler.GetByCardAndMonth(command.CardId.Value, firstInstallmentMonth);
                if (getInstallmentsResult.Valid && getInstallmentsResult.QueryResult.Itens.Any(i => i.IsPaid))
                {
                    // Buscar as parcelas criadas para essa despesa e mês
                    var createdInstallmentsResult = await _installmentHandler.GetByExpenseAndMonth(createExpenseResult.Id, firstInstallmentMonth);
                    if (createdInstallmentsResult.Valid)
                    {
                        foreach (var inst in createdInstallmentsResult.QueryResult.Itens)
                        {
                            // Marcar como paga
                            await _installmentHandler.Handle(new TogglePaymentCommand(firstInstallmentMonth, inst.Id, false));
                        }
                    }
                }
            }

            return expenseResult;
        }

        public async Task<Result<ExpenseDTO>> Handle(List<ExpenseDTO> importedExpenses)
        {
            var errorResult = new Result<ExpenseDTO>();

            try
            {
                var existingExpenseResult = await _expenseRepository.GetAll();
                if (existingExpenseResult.Invalid)
                {
                    errorResult.AddNotifications(existingExpenseResult);
                    return errorResult;
                }

                var existingExpense = existingExpenseResult.QueryResult.Itens.ToList();

                var expenseList = new List<ExpenseDTO>();
                var expenseMap = new Dictionary<int, int>();

                foreach (var importedExpense in importedExpenses)
                {
                    var createResult = await _expenseRepository.Create(new Expense(
                            importedExpense.Description,
                            importedExpense.PurchaseDate,
                            importedExpense.EndDate,
                            importedExpense.TotalAmount,
                            importedExpense.InstallmentQty,
                            importedExpense.IsRecurring,
                            importedExpense.CategoryId,
                            importedExpense.CardId,
                            importedExpense.DueDate,
                            importedExpense.IsActive
                        ));

                    if (createResult.Invalid)
                    {
                        errorResult.AddNotifications(createResult);
                        return errorResult;
                    }
                    var created = createResult.QueryResult.Itens.First();

                    expenseMap[importedExpense.Id] = created.Id;
                    expenseList.Add(created);
                }

                var result = new Result<ExpenseDTO>(expenseList);
                result.SetMetadata("ExpenseMap", expenseMap);

                return result;
            }
            catch (Exception ex)
            {
                errorResult.AddNotification("Erro ao sincrozinar categorias", ex.Message);
                return errorResult;
            }
        }

        public async Task<CommandResult> Handle(UpdateExpenseCommand command)
        {
            var result = new CommandResult();

            var expenseResult = await _expenseRepository.GetById(command.Id);
            if (expenseResult.Invalid)
            {
                result.AddNotifications(expenseResult);
                return result;
            }
            var expense = expenseResult.QueryResult.Itens.First();

            var uniqueResult = await _expenseRepository.GetByQueryResult(new GetExpenseQuery
            {
                Description = command.Description,
                PurchaseDate = command.PurchaseDate,
                EndDate = command.EndDate,
                TotalAmount = command.TotalAmount,
                InstallmentQty = command.InstallmentQty,
                IsRecurring = command.IsRecurring,
                CategoryId = command.CategoryId,
                CardId = command.CardId,
                DueDate = command.DueDate,
                IsActive = command.IsActive
            });

            if (uniqueResult.Invalid)
            {
                result.AddNotifications(uniqueResult);
                return result;
            }

            var unique = uniqueResult.QueryResult?.Itens?.FirstOrDefault();
            if (unique is not null && unique?.Id != command.Id)
            {
                result.AddNotification("Dados", "Duplicados");
                return result;
            }

            // Salva o EndDate antigo para comparação
            var oldEndDate = expense.EndDate;

            expense.SetDescription(command.Description);
            expense.SetPurchaseDate(command.PurchaseDate);
            expense.SetEndDate(command.EndDate);
            expense.SetTotalAmount(command.TotalAmount);
            expense.SetInstallmentQty(command.InstallmentQty);
            expense.SetIsRecurring(command.IsRecurring);
            expense.SetCategoryId(command.CategoryId);
            expense.SetCardId(command.CardId);
            expense.SetDueDate(command.DueDate);
            expense.SetIsActive(command.IsActive);

            if (expense.Invalid)
            {
                result.AddNotifications(expense);
                return result;
            }

            var updatedResult = await _expenseRepository.Update(expense);
            if (updatedResult.Invalid)
            {
                result.AddNotifications(updatedResult);
                return result;
            }

            if (expense.IsRecurring && command.EndDate.HasValue)
            {
                var deleteAfterResult = await _installmentHandler.DeleteRangeAfterMonth(expense.Id, command.EndDate.Value);
                if (deleteAfterResult.Invalid)
                {
                    result.AddNotifications(deleteAfterResult);
                    return result;
                }
            }

            if (HasChangedInstallmentStructure(expense, command))
            {
                //Delete Installment Unpaied
                var deleteInsUnpaidResult = await _installmentHandler.Handle(expense.Id);
                if (deleteInsUnpaidResult.Invalid)
                {
                    result.AddNotifications(deleteInsUnpaidResult);
                    return result;
                }

                var updatedDTO = updatedResult.QueryResult.Itens.First();

                //Generate new Installments
                var installmentResult = await _installmentHandler.Handle(new GenerateInstallmentsCommand(updatedDTO));
                if (installmentResult.Invalid)
                {
                    result.AddNotifications(installmentResult);
                    return result;
                }
            }
            else
            {
                var now = DateTime.Now;
                var currentMonthYear = now.ToString("MM/yyyy");

                var allInstallmentsResult = await _installmentHandler.Handle();
                var installmentsForExpense = allInstallmentsResult.QueryResult?.Itens?.Where(x => x.ExpenseId == expense.Id && !x.IsPaid);
                if (installmentsForExpense != null && installmentsForExpense.Any())
                {
                    foreach (var installment in installmentsForExpense)
                    {
                        await _installmentHandler.Handle(new UpdateInstallmentCommand(
                            installment.Id,
                            expense.TotalAmount / (expense.InstallmentQty ?? 1), // ajuste conforme sua lógica de cálculo
                            installment.BillMonthYear,
                            expense.DueDate,
                            expense.CardId
                        ));
                    }
                }
            }

            return result;
        }

        public async Task<CommandResult> Handle(string targetMonthYear)
        {
            var result = new CommandResult();

            var startDate = DateTime.ParseExact("01/" + targetMonthYear, "dd/MM/yyyy", new CultureInfo("pt-BR"));
            var endDate = startDate.AddMonths(1).AddDays(-1);

            var recurringActives = await _expenseRepository.GetRecurringActiveResult(startDate, endDate);
            if (recurringActives.Invalid)
            {
                result.AddNotifications(recurringActives);
                return result;
            }
            var expensesToCreate = recurringActives.QueryResult?.Itens;

            if (expensesToCreate is not null && expensesToCreate.Count > 0)
            {
                foreach (var expense in expensesToCreate)
                {
                    var toCreateResult = await _installmentHandler.Handle(new EnsureRecurringInstallmentsCommand(expense, targetMonthYear));
                    if (toCreateResult.Invalid)
                    {
                        result.AddNotifications(toCreateResult);
                        return result;
                    }
                }
            }

            return result;
        }

        private static bool HasChangedInstallmentStructure(Expense existing, UpdateExpenseCommand command)
        {
            bool amountChanged = existing.TotalAmount != command.TotalAmount;
            bool installmentQtyChanged = existing.InstallmentQty != command.InstallmentQty;
            bool purchaseDateChanged = existing.PurchaseDate.Date != command.PurchaseDate.Date;
            bool cardChanged = existing.CardId != command.CardId;
            bool endDateChanged = existing.EndDate?.Date != command.EndDate?.Date;
            bool dueDateChanged = existing.DueDate != command.DueDate;

            return amountChanged || installmentQtyChanged || purchaseDateChanged || cardChanged || endDateChanged || dueDateChanged;
        }

        public async Task<CommandResult> DeleteRange(List<int> expToDelete)
        {
            var result = new CommandResult();

            if (expToDelete == null || expToDelete.Count == 0)
                return result;

            foreach (var card in expToDelete)
            {
                var getResult = await _expenseRepository.GetByIdResult(card);
                if (getResult.Invalid)
                {
                    result.AddNotifications(getResult);
                    continue;
                }

                var entity = getResult.QueryResult?.Itens?.FirstOrDefault();
                if (entity != null)
                {
                    var deleteResult = await _expenseRepository.Delete(entity);
                    if (deleteResult.Invalid)
                        result.AddNotifications(deleteResult);
                }
            }

            return result;
        }
    }
}