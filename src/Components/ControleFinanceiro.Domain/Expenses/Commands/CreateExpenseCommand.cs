using ControleFinanceiro.Domain.Core.Commands;

namespace ControleFinanceiro.Domain.Expenses.Commands
{
    public class CreateExpenseCommand(string description, DateTime purchaseDate, DateTime? endDate, decimal totalAmount, int? installmentQty, bool isRecurring, int categoryId, int? cardId, int? dueDate) : Command
    {
        public string Description { get; private set; } = description;
        public DateTime PurchaseDate { get; private set; } = purchaseDate;
        public DateTime? EndDate { get; private set; } = endDate;
        public decimal TotalAmount { get; private set; } = totalAmount;
        public int? InstallmentQty { get; private set; } = installmentQty;
        public bool IsRecurring { get; private set; } = isRecurring;
        public int CategoryId { get; private set; } = categoryId;
        public int? CardId { get; private set; } = cardId;
        public int? DueDate { get; set; } = dueDate;

        public override bool IsValid()
        {
            return Valid;
        }
    }
}