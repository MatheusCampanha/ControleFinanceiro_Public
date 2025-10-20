namespace ControleFinanceiro.Domain.Installments.DTO
{
    public record InstallmentDTO
    {
        public int Id { get; init; }
        public int ExpenseId { get; init; }
        public int InstallmentNumber { get; init; }
        public decimal Amount { get; init; }
        public string BillMonthYear { get; init; } = default!;
        public DateTime? DueDate { get; init; }
        public bool IsPaid { get; init; }
        public bool IsChecked { get; init; }
    }
}