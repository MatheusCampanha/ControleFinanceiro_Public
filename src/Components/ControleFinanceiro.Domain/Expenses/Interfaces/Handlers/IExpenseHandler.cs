using ControleFinanceiro.Domain.Core.Commands;
using ControleFinanceiro.Domain.Core.Results;
using ControleFinanceiro.Domain.Expenses.Commands;
using ControleFinanceiro.Domain.Expenses.DTO;

namespace ControleFinanceiro.Domain.Expenses.Interfaces.Handlers
{
    public interface IExpenseHandler
    {
        Task<Result<ExpenseDTO>> Handle();

        Task<Result<ExpenseDTO>> Handle(CreateExpenseCommand command);

        Task<Result<ExpenseDTO>> Handle(List<ExpenseDTO> expenses);

        Task<CommandResult> Handle(UpdateExpenseCommand command);

        Task<CommandResult> Handle(string targetMonthYear);

        Task<CommandResult> DeleteRange(List<int> expToDelete);
    }
}