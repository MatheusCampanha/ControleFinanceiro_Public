using ControleFinanceiro.Domain.Core.Commands;
using ControleFinanceiro.Domain.Core.Results;
using ControleFinanceiro.Domain.Expenses.DTO;
using ControleFinanceiro.Domain.Expenses.Queries;

namespace ControleFinanceiro.Domain.Expenses.Interfaces.Repositories
{
    public interface IExpenseRepository
    {
        Task<Result<Expense>> GetById(int id);

        Task<Result<ExpenseDTO>> GetByIdResult(int id);

        Task<Result<Expense>> GetAll();

        Task<Result<ExpenseDTO>> GetAllResult();

        Task<Result<ExpenseDTO>> GetByQueryResult(GetExpenseQuery query);

        Task<Result<ExpenseDTO>> GetForListResult(GetExpenseListQuery query);

        Task<Result<ExpenseDTO>> GetRecurringActiveResult(DateTime startDate, DateTime endDate);

        Task<Result<ExpenseDTO>> Create(Expense expense);

        Task<Result<ExpenseDTO>> Update(Expense expense);

        Task<CommandResult> Delete(ExpenseDTO entity);
    }
}