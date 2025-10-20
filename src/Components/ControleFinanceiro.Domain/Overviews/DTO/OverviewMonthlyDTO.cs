namespace ControleFinanceiro.Domain.Overviews.DTO
{
    public record OverviewMonthlyDTO
    {
        public int Identifier { get; set; }
        public string Description { get; set; } = default!;
        public decimal Value { get; set; }
        public string TargetMonthYear { get; set; } = default!;
        public DateTime? DueDate { get; set; } = default!;
        public bool IsPaid { get; set; }
        public bool IsCardRelated { get; set; } = default!;
    }
}