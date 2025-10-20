using ControleFinanceiro.Domain.Cards;
using ControleFinanceiro.Domain.Cards.DTO;
using ControleFinanceiro.Domain.Cards.Interface.Repositories;
using ControleFinanceiro.Domain.Core.Commands;
using ControleFinanceiro.Domain.Core.Helpers;
using ControleFinanceiro.Domain.Core.Results;
using ControleFinanceiro.Domain.Installments.Commands;
using ControleFinanceiro.Domain.Installments.DTO;
using ControleFinanceiro.Domain.Installments.Interfaces.Handlers;
using ControleFinanceiro.Domain.Installments.Interfaces.Repositories;
using ControleFinanceiro.Domain.Installments.Queries;

namespace ControleFinanceiro.Domain.Installments.Handlers
{
    public class InstallmentHandler(IInstallmentRepository installmentRepository, ICardRepository cardRepository) : IInstallmentHandler
    {
        private readonly IInstallmentRepository _installmentRepository = installmentRepository;
        private readonly ICardRepository _cardRepository = cardRepository;

        public async Task<CommandResult> DeleteRange(List<int> instToDelete)
        {
            var result = new CommandResult();

            if (instToDelete == null || instToDelete.Count == 0)
                return result;

            foreach (var card in instToDelete)
            {
                var getResult = await _installmentRepository.GetByIdResult(card);
                if (getResult.Invalid)
                {
                    result.AddNotifications(getResult);
                    continue;
                }

                var entity = getResult.QueryResult?.Itens?.FirstOrDefault();
                if (entity != null)
                {
                    var deleteResult = await _installmentRepository.Delete(entity.Id);
                    if (deleteResult.Invalid)
                        result.AddNotifications(deleteResult);
                }
            }

            return result;
        }

        public async Task<Result<InstallmentDTO>> Handle()
        {
            return await _installmentRepository.GetAllResult();
        }

        public async Task<CommandResult> Handle(GenerateInstallmentsCommand command)
        {
            var result = new CommandResult();
            var expense = command.Expense;

            CardDTO? card = null;
            if (expense.CardId.HasValue)
            {
                var cardResult = await _cardRepository.GetByIdResult(expense.CardId.Value);
                if (cardResult.Invalid)
                {
                    result.AddNotifications(cardResult);
                    return result;
                }
                card = cardResult.QueryResult.Itens.First();
            }
            
            if (expense.InstallmentQty.HasValue)
            {
                var totalInstallments = ValueHelper.GetTotalInstallment(expense.TotalAmount, expense.InstallmentQty.Value);

                List<string> billMonths;
                if (expense.CardId.HasValue)
                    billMonths = DateHelper.GetBillMonthsWithCard(expense.PurchaseDate, expense.InstallmentQty.Value, card!.BestPurchaseDay);
                else
                    billMonths = DateHelper.GetBillMonths(expense.PurchaseDate, expense.InstallmentQty.Value);

                for (int i = 1; i <= expense.InstallmentQty.Value; i++)
                {
                    DateTime? dueDate = ReturnInstallmentDueDate(expense.DueDate, card?.DueDate, billMonths[i - 1]);

                    var createInstallment = new CreateInstallmentCommand(
                        expense.Id,
                        i,
                        totalInstallments[i - 1],
                        billMonths[i - 1],
                        dueDate
                    );

                    var createResult = await Handle(createInstallment);
                    if (createResult.Invalid)
                    {
                        result.AddNotifications(createResult);
                        return result;
                    }
                }
            }
            else
            {
                var installmentCounter = expense.EndDate.HasValue
                    ? DateHelper.GetMonthDifferenceInclusive(expense.PurchaseDate, expense.EndDate.Value)
                    : 1;

                for (int i = 1; i <= installmentCounter; i++)
                {
                    var referenceDate = expense.PurchaseDate.AddMonths(i - 1);

                    var billMonthYear = card is not null
                        ? DateHelper.GetBillMonthsWithCard(referenceDate, 1, card.BestPurchaseDay).First()
                        : referenceDate.ToString("MM/yyyy");

                    DateTime? dueDate = ReturnInstallmentDueDate(expense.DueDate, card?.DueDate, billMonthYear);

                    var createInstallment = new CreateInstallmentCommand(
                        expense.Id,
                        i,
                        expense.TotalAmount,
                        billMonthYear,
                        dueDate
                    );

                    var createResult = await Handle(createInstallment);
                    if (createResult.Invalid)
                    {
                        result.AddNotifications(createResult);
                        return result;
                    }
                }
            }

            return result;
        }

        public async Task<CommandResult> Handle(List<InstallmentDTO> importedInstallments)
        {
            var result = new CommandResult();

            try
            {
                var existingInstallmentsResult = await _installmentRepository.GetAll();
                if (existingInstallmentsResult.Invalid)
                {
                    result.AddNotifications(existingInstallmentsResult);
                    return result;
                }

                var existingInstallment = existingInstallmentsResult.QueryResult.Itens.ToList();

                foreach (var importedInstallment in importedInstallments)
                {
                    var createResult = await _installmentRepository.Create(new Installment(
                            importedInstallment.ExpenseId,
                            importedInstallment.InstallmentNumber,
                            importedInstallment.Amount,
                            importedInstallment.BillMonthYear,
                            importedInstallment.DueDate,
                            importedInstallment.IsPaid,
                            importedInstallment.IsChecked
                        ));

                    if (createResult.Invalid)
                    {
                        result.AddNotifications(createResult);
                        return result;
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                result.AddNotification("Erro ao sincrozinar categorias", ex.Message);
                return result;
            }
        }

        public async Task<Result<InstallmentDTO>> Handle(CreateInstallmentCommand command)
        {
            var errorResult = new Result<InstallmentDTO>();

            var installment = new Installment(
                command.ExpenseId,
                command.InstallmentNumber,
                command.Amount,
                command.BillMonthYear,
                command.DueDate,
                isPaid: false,
                isChecked: false
            );

            if (installment.Invalid)
            {
                errorResult.AddNotifications(command);
                return errorResult;
            }

            return await _installmentRepository.Create(installment);
        }

        public async Task<CommandResult> Handle(UpdateInstallmentCommand command)
        {
            var errorResult = new CommandResult();

            var installmentResult = await _installmentRepository.GetById(command.Id);
            if (installmentResult.Invalid)
            {
                errorResult.AddNotifications(installmentResult);
                return errorResult;
            }
            var installment = installmentResult.QueryResult.Itens.First();

            CardDTO? card = null;
            if (command.CardId.HasValue)
            {
                var cardResult = await _cardRepository.GetByIdResult(command.CardId.Value);
                if (cardResult.Invalid)
                {
                    errorResult.AddNotifications(cardResult);
                    return errorResult;
                }
                card = cardResult.QueryResult.Itens.First();
            }

            var dueDate = ReturnInstallmentDueDate(command.ExpenseDueDate, card?.DueDate, command.BillMonthYear);

            installment.SetAmount(command.Amount);
            installment.SetBillMonthYear(command.BillMonthYear);
            installment.SetDueDate(dueDate);

            var result = await _installmentRepository.Update(installment);
            if (result.Invalid)
            {
                errorResult.AddNotifications(result);
                return errorResult;
            }

            return result;
        }

        public async Task<CommandResult> Handle(int expenseId)
        {
            var errorResult = new CommandResult();

            var result = await _installmentRepository.DeleteUnpaidByExpenseId(expenseId);
            if (result.Invalid)
            {
                errorResult.AddNotifications(result);
                return errorResult;
            }

            return result;
        }

        public async Task<CommandResult> Handle(EnsureRecurringInstallmentsCommand command)
        {
            var result = new CommandResult();

            var installmentResult = await _installmentRepository.GetByQueryResult(new GetInstallmentQuery { ExpenseId = command.Expense.Id, BillMonthYear = command.TargetMonthYear });
            if (installmentResult.Invalid)
            {
                result.AddNotifications(installmentResult);
                return result;
            }

            //If already exists
            if (installmentResult.QueryResult?.Itens?.Count > 0)
                return result;

            CardDTO? card = null;
            if (command.Expense.CardId.HasValue)
            {
                var cardResult = await _cardRepository.GetByIdResult(command.Expense.CardId.Value);
                if (cardResult.Invalid)
                {
                    result.AddNotifications(cardResult);
                    return result;
                }
                card = cardResult.QueryResult.Itens.First();
            }

            var dueDate = ReturnInstallmentDueDate(command.Expense.DueDate, card?.DueDate, command.TargetMonthYear);

            var createInstallmentCommand = new CreateInstallmentCommand(
                command.Expense.Id,
                1,
                command.Expense.TotalAmount,
                command.TargetMonthYear,
                dueDate
            );

            var createInstallmentResult = await Handle(createInstallmentCommand);
            if (createInstallmentResult.Invalid)
                result.AddNotifications(createInstallmentResult);

            return result;
        }

        public async Task<CommandResult> Handle(TogglePaymentCommand command)
        {
            var result = await _installmentRepository.TogglePayment(command);
            if (result.Invalid)
                result.AddNotifications(result);

            return result;
        }

        public async Task<CommandResult> DeleteRangeAfterMonth(int expenseId, DateTime endDate)
        {
            var billMonthYear = endDate.ToString("MM/yyyy");
            return await _installmentRepository.DeleteAfterMonth(expenseId, billMonthYear);
        }

        public async Task<Result<InstallmentDTO>> GetByCardAndMonth(int cardId, string billMonthYear)
            => await _installmentRepository.GetByCardAndMonth(cardId, billMonthYear);

        public async Task<Result<InstallmentDTO>> GetByExpenseAndMonth(int expenseId, string billMonthYear)
            => await _installmentRepository.GetByExpenseAndMonth(expenseId, billMonthYear);

        private static DateTime? ReturnInstallmentDueDate(int? expenseDueDate, int? cardDueDate, string billMonthYear)
        {
            DateTime? dueDate = null;
            if (cardDueDate.HasValue)
                dueDate = DateHelper.GetDueDateFromBillMonth(billMonthYear, cardDueDate.Value);
            else if (expenseDueDate.HasValue)
                dueDate = DateHelper.GetDueDateFromBillMonth(billMonthYear, expenseDueDate.Value);

            return dueDate;
        }
    }
}