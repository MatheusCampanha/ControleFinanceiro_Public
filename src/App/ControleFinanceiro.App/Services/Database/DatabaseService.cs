using ControleFinanceiro.App.Models;
using ControleFinanceiro.Domain.Cards.Interface.Handlers;
using ControleFinanceiro.Domain.Categories.Interfaces.Handlers;
using ControleFinanceiro.Domain.Core.Commands;
using ControleFinanceiro.Domain.Core.Databases.Interfaces;
using ControleFinanceiro.Domain.Core.Results;
using ControleFinanceiro.Domain.Expenses.Interfaces.Handlers;
using ControleFinanceiro.Domain.Installments.Interfaces.Handlers;

namespace ControleFinanceiro.App.Services.Database
{
    public class DatabaseService(ICardHandler cardHandler, ICategoryHandler categoryHandler, IExpenseHandler expenseHandler, IInstallmentHandler installmentHandler, IDatabaseRepository databaseRepository) : IDatabaseService
    {
        private readonly ICardHandler _cardHandler = cardHandler;
        private readonly ICategoryHandler _categoryHandler = categoryHandler;
        private readonly IExpenseHandler _expenseHandler = expenseHandler;
        private readonly IInstallmentHandler _installmentHandler = installmentHandler;
        private readonly IDatabaseRepository _databaseRepository = databaseRepository;

        public async Task<CommandResult> ApplySchemaMigration()
        {
            var result = await _databaseRepository.ApplySchemaMigration();
            if (result.Invalid)
            {
                var errorResult = new CommandResult();
                errorResult.AddNotifications(result);
                return errorResult;
            }

            return result;
        }

        public async Task<CommandResult> CreateTables()
        {
            var result = await _databaseRepository.CreateTables();
            if (result.Invalid)
            {
                var errorResult = new CommandResult();
                errorResult.AddNotifications(result);
                return errorResult;
            }

            return result;
        }

        public async Task<Result<BackupJsonDTO>> ExportJson()
        {
            var errorResult = new Result<BackupJsonDTO>();

            var cardTask = _cardHandler.Handle();
            var categoryTask = _categoryHandler.Handle();
            var expenseTask = _expenseHandler.Handle();
            var installmentTask = _installmentHandler.Handle();

            await Task.WhenAll(cardTask, categoryTask, expenseTask, installmentTask);

            var cardResult = await cardTask;
            if (cardResult.Invalid)
            {
                errorResult.AddNotifications(cardResult);
                return errorResult;
            }

            var categoryResult = await categoryTask;
            if (categoryResult.Invalid)
            {
                errorResult.AddNotifications(categoryResult);
                return errorResult;
            }

            var expenseResult = await expenseTask;
            if (expenseResult.Invalid)
            {
                errorResult.AddNotifications(expenseResult);
                return errorResult;
            }

            var installmentResult = await installmentTask;
            if (installmentResult.Invalid)
            {
                errorResult.AddNotifications(installmentResult);
                return errorResult;
            }

            var backup = new BackupJsonDTO
            {
                BackupDate = DateTime.UtcNow,
                Cards = cardResult.QueryResult.Itens,
                Categories = categoryResult.QueryResult.Itens,
                Expenses = expenseResult.QueryResult.Itens,
                Installments = installmentResult.QueryResult.Itens
            };

            return new Result<BackupJsonDTO>(backup);
        }

        public async Task<CommandResult> MergeData(BackupJsonDTO imported)
        {
            var result = new CommandResult();

            var deleteLocalResult = await _databaseRepository.DeleteLocalData();
            if (deleteLocalResult.Invalid)
            {
                result.AddNotifications(deleteLocalResult);
                return result;
            }

            var cardSyncResult = await _cardHandler.Handle(imported.Cards);
            if (cardSyncResult.Invalid)
            {
                result.AddNotifications(cardSyncResult);
                return result;
            }

            var cardMap = cardSyncResult.GetMetadata<Dictionary<int, int>>("CardMap")
                          ?? [];

            var categorySyncResult = await _categoryHandler.Handle(imported.Categories);
            if (categorySyncResult.Invalid)
            {
                result.AddNotifications(categorySyncResult);
                return result;
            }

            var categoryMap = categorySyncResult.GetMetadata<Dictionary<int, int>>("CategoryMap")
                              ?? [];

            var expensesForImport = imported.Expenses
                .Select(e =>
                {
                    var localCategoryId = categoryMap.TryGetValue(e.CategoryId, out var catId) ? catId : 0;

                    int? localCardId = null;
                    if (e.CardId.HasValue && cardMap.TryGetValue(e.CardId.Value, out var cId))
                        localCardId = cId;

                    return e with
                    {
                        CategoryId = localCategoryId,
                        CardId = localCardId,
                    };
                })
                .ToList();

            var expensesSyncResult = await _expenseHandler.Handle(expensesForImport);
            if (expensesSyncResult.Invalid)
            {
                result.AddNotifications(expensesSyncResult);
                return result;
            }

            var expenseMap = expensesSyncResult.GetMetadata<Dictionary<int, int>>("ExpenseMap")
                             ?? [];

            var installmentsForImport = imported.Installments
                .Select(i =>
                {
                    return expenseMap.TryGetValue(i.ExpenseId, out var newExpenseId)
                       ? i with { ExpenseId = newExpenseId }
                       : null!;
                })
                .Where(i => i is not null)
                .ToList();

            var installmentSyncResult = await _installmentHandler.Handle(installmentsForImport);
            if (installmentSyncResult.Invalid)
            {
                result.AddNotifications(installmentSyncResult);
                return result;
            }

            return result;
        }
    }
}