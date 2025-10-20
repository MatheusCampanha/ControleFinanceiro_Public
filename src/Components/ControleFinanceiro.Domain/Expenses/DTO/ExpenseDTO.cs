namespace ControleFinanceiro.Domain.Expenses.DTO
{
    public record ExpenseDTO
    {
        public int Id { get; init; }
        public string Description { get; init; } = default!;
        public DateTime PurchaseDate { get; init; }
        public DateTime? EndDate { get; init; }
        public decimal TotalAmount { get; init; }
        public int? InstallmentQty { get; init; }
        public bool IsRecurring { get; init; }
        public int CategoryId { get; init; }
        public string CategoryName { get; init; } = default!;
        public int? CardId { get; init; }
        public string? CardName { get; init; }
        public int? DueDate { get; init; }
        public bool IsActive { get; init; }
    }
}