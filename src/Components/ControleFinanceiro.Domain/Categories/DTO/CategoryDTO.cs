namespace ControleFinanceiro.Domain.Categories.DTO
{
    public record CategoryDTO
    {
        public int Id { get; init; }
        public string Name { get; init; } = default!;
        public bool IsActive { get; init; }
    }
}