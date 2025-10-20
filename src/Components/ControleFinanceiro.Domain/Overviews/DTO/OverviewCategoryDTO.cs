namespace ControleFinanceiro.Domain.Overviews.DTO
{
    public record OverviewCategoryDTO
    {
        public string Category { get; set; } = default!;
        public decimal Value { get; set; }
    }
}