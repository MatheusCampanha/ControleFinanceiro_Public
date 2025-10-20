using ControleFinanceiro.Domain.Core.Commands;

namespace ControleFinanceiro.Domain.Installments.Commands
{
    public class CreateInstallmentCommand(int expenseId, int installmentNumber, decimal amount, string billMonthYear, DateTime? dueDate) : Command
    {
        public int ExpenseId { get; private set; } = expenseId;
        public int InstallmentNumber { get; private set; } = installmentNumber;
        public decimal Amount { get; private set; } = amount;
        public string BillMonthYear { get; private set; } = billMonthYear;
        public DateTime? DueDate { get; set; } = dueDate;

        public override bool IsValid()
        {
            return Valid;
        }
    }
}