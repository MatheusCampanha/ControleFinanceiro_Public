using ControleFinanceiro.Domain.Core.Entities;

namespace ControleFinanceiro.Domain.Installments
{
    public class Installment : Entity
    {
        protected Installment()
        { }

        public Installment(int expenseId, int installmentNumber, decimal amount, string billMonthYear, DateTime? dueDate, bool isPaid, bool isChecked)
        {
            SetExpenseId(expenseId);
            SetInstallmentNumber(installmentNumber);
            SetAmount(amount);
            SetBillMonthYear(billMonthYear);
            SetDueDate(dueDate);
            SetIsPaid(isPaid);
            SetIsChecked(isChecked);
        }

        public int ExpenseId { get; private set; }
        public int InstallmentNumber { get; private set; }
        public decimal Amount { get; private set; }
        public string BillMonthYear { get; private set; } = default!;
        public DateTime? DueDate { get; set; }
        public bool IsPaid { get; private set; }
        public bool IsChecked { get; private set; }

        public void SetExpenseId(int expenseId)
        {
            if (expenseId <= 0)
                AddNotification("Expense.expenseId", "Deve ser maior que zero");

            if (Valid)
                ExpenseId = expenseId;
        }

        public void SetInstallmentNumber(int installmentNumber)
        {
            if (installmentNumber <= 0)
                AddNotification("Expense.installmentNumber", "Deve ser maior que zero");

            if (Valid)
                InstallmentNumber = installmentNumber;
        }

        public void SetAmount(decimal amount)
        {
            if (amount <= 0)
                AddNotification("Expense.amount", "Deve ser maior que zero");

            if (Valid)
                Amount = amount;
        }

        public void SetBillMonthYear(string billMonthYear)
        {
            if (string.IsNullOrWhiteSpace(billMonthYear))
                AddNotification("Installment.billMonthYear", "Deve ser fornecido");

            if (Valid)
                BillMonthYear = billMonthYear;
        }

        public void SetDueDate(DateTime? dueDate)
        {
            if (Valid)
                DueDate = dueDate;
        }

        public void SetIsPaid(bool isPaid)
        {
            if (Valid)
                IsPaid = isPaid;
        }

        public void SetIsChecked(bool isChecked)
        {
            if (Valid)
                IsChecked = isChecked;
        }
    }
}