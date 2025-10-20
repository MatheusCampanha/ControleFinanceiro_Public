using ControleFinanceiro.Domain.Core.Commands;
using ControleFinanceiro.Domain.Expenses.DTO;

namespace ControleFinanceiro.Domain.Installments.Commands
{
    public class EnsureRecurringInstallmentsCommand(ExpenseDTO expense, string targetMonthYear) : Command
    {
        public ExpenseDTO Expense { get; private set; } = expense;
        public string TargetMonthYear { get; private set; } = targetMonthYear;

        public override bool IsValid()
        {
            return Valid;
        }
    }
}