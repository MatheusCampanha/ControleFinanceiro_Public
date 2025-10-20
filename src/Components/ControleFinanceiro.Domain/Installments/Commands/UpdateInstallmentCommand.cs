using ControleFinanceiro.Domain.Core.Commands;

namespace ControleFinanceiro.Domain.Installments.Commands
{
    public class UpdateInstallmentCommand(int id, decimal amount, string billMonthYear, int? dueDate, int? cardId) : Command
    {
        public int Id { get; private set; } = id;
        public decimal Amount { get; private set; } = amount;
        public string BillMonthYear { get; private set; } = billMonthYear;
        public int? ExpenseDueDate { get; set; } = dueDate;
        public int? CardId { get; set; } = cardId;

        public override bool IsValid()
        {
            return Valid;
        }
    }
}