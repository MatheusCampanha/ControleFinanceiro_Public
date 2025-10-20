using ControleFinanceiro.Domain.Core.Results;
using ControleFinanceiro.Domain.Expenses.Interfaces.Handlers;
using ControleFinanceiro.Domain.Installments.Interfaces.Repositories;
using ControleFinanceiro.Domain.Overviews.DTO;
using ControleFinanceiro.Domain.Overviews.Interfaces.Handlers;

namespace ControleFinanceiro.Domain.Overviews.Handlers
{
    public class OverviewHandler(IInstallmentRepository installmentRepository, IExpenseHandler expenseHandler) : IOverviewHandler
    {
        private readonly IInstallmentRepository _installmentRepository = installmentRepository;
        private readonly IExpenseHandler _expenseHandler = expenseHandler;

        public async Task<Result<OverviewMonthlyDTO>> Handle(string targetMonthYear)
        {
            var errorResult = new Result<OverviewMonthlyDTO>();

            var ensureExpensesResult = await _expenseHandler.Handle(targetMonthYear);
            if (ensureExpensesResult.Invalid)
            {
                errorResult.AddNotifications(ensureExpensesResult);
                return errorResult;
            }

            return await _installmentRepository.GetByTargetMonthYearResult(targetMonthYear);
        }
    }
}