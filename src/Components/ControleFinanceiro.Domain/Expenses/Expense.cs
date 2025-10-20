using ControleFinanceiro.Domain.Core.Entities;

namespace ControleFinanceiro.Domain.Expenses
{
    public class Expense : Entity
    {
        protected Expense()
        { }

        public Expense(string description, DateTime purchaseDate, DateTime? endDate, decimal totalAmount, int? installmentQty, bool isRecurring, int categoryId, int? cardId, int? dueDate, bool isActive)
        {
            SetDescription(description);
            SetPurchaseDate(purchaseDate);
            SetEndDate(endDate);
            SetTotalAmount(totalAmount);
            SetInstallmentQty(installmentQty);
            SetIsRecurring(isRecurring);
            SetCategoryId(categoryId);
            SetCardId(cardId);
            SetDueDate(dueDate);
            SetIsActive(isActive);
        }

        public string Description { get; private set; } = default!;
        public DateTime PurchaseDate { get; private set; }
        public DateTime? EndDate { get; private set; }
        public decimal TotalAmount { get; private set; }
        public int? InstallmentQty { get; private set; }
        public bool IsRecurring { get; private set; }
        public int CategoryId { get; private set; }
        public int? CardId { get; private set; }
        public int? DueDate { get; private set; }
        public bool IsActive { get; private set; }

        public void SetDescription(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
                AddNotification("Expense.description", "Deve ser fornecido");

            if (Valid)
                Description = description;
        }

        public void SetPurchaseDate(DateTime purchaseDate)
        {
            if (Valid)
                PurchaseDate = purchaseDate;
        }

        public void SetEndDate(DateTime? endDate)
        {
            if (Valid)
                EndDate = endDate;
        }

        public void SetTotalAmount(decimal totalAmount)
        {
            if (totalAmount <= 0)
                AddNotification("Expense.totalAmount", "Deve ser maior que zero");

            if (Valid)
                TotalAmount = totalAmount;
        }

        public void SetInstallmentQty(int? installmentQty)
        {
            if (installmentQty.HasValue && installmentQty <= 0)
                AddNotification("Expense.installmentQty", "Deve ser maior que zero");

            if (Valid)
                InstallmentQty = installmentQty;
        }

        public void SetIsRecurring(bool isRecurring)
        {
            if (Valid)
                IsRecurring = isRecurring;
        }

        public void SetCategoryId(int categoryId)
        {
            if (categoryId <= 0)
                AddNotification("Expense.categoryId", "Deve ser maior que zero");

            if (Valid)
                CategoryId = categoryId;
        }

        public void SetCardId(int? cardId)
        {
            if (cardId.HasValue && cardId <= 0)
                AddNotification("Expense.cardId", "Deve ser maior que zero");

            if (Valid)
                CardId = cardId;
        }

        public void SetDueDate(int? dueDate)
        {
            if (dueDate.HasValue && dueDate <= 0)
                AddNotification("Expense.dueDate", "Deve ser maior que zero");

            if (Valid)
                DueDate = dueDate;
        }

        public void SetIsActive(bool isActive)
        {
            if (Valid)
                IsActive = isActive;
        }
    }
}