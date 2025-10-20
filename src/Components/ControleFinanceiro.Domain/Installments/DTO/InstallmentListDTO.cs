namespace ControleFinanceiro.Domain.Installments.DTO
{
    public record InstallmentListDTO
    {
        public int Id { get; init; }
        public int ExpenseId { get; init; }
        public string Description { get; init; } = default!;
        public decimal InstallmentValue { get; init; }
        public int InstallmentNumber { get; init; }
        public int? InstallmentQty { get; init; }
        public decimal TotalAmount { get; init; }
        public DateTime PurchaseDate { get; init; }
        public string CategoryName { get; init; } = default!;
        public string CardName { get; init; } = default!;
        public bool IsRecurring { get; init; }
        public DateTime? EndDate { get; init; }
        public bool IsPaid { get; init; }
        public bool IsChecked { get; init; }
    }
}