namespace ControleFinanceiro.Domain.Cards.DTO
{
    public record CardDTO
    {
        public int Id { get; init; }
        public string Name { get; init; } = default!;
        public int DueDate { get; init; }
        public int BestPurchaseDay { get; init; }
        public bool IsActive { get; init; }
    }
}