using ControleFinanceiro.Domain.Core.Queries;

namespace ControleFinanceiro.Domain.Cards.Queries
{
    public class CardQuery : Query
    {
        public int? Id { get; set; }
        public string? Name { get; set; }
        public bool? IsActive { get; set; }
    }
}