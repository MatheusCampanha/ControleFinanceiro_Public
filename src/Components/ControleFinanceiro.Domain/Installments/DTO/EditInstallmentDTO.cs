namespace ControleFinanceiro.Domain.Installments.DTO
{
    public record EditInstallmentDTO
    {
        public int Id { get; init; }
        public string Description { get; init; } = default!;
        public decimal Amount { get; init; }
        public string BillMonthYear { get; init; } = default!;
        public DateTime? DueDate { get; init; }
        public int? CardId { get; init; }
    }
}