using ControleFinanceiro.Domain.Core.Commands;
using ControleFinanceiro.Domain.Expenses.DTO;

namespace ControleFinanceiro.Domain.Installments.Commands
{
    public class GenerateInstallmentsCommand(ExpenseDTO expense) : Command
    {
        public ExpenseDTO Expense { get; private set; } = expense;

        public override bool IsValid()
        {
            return Valid;
        }
    }
}