using ControleFinanceiro.Domain.Core.Queries;

namespace ControleFinanceiro.Domain.Categories.Queries
{
    public class CategoryQuery : Query
    {
        public int? Id { get; set; }
        public string? Name { get; set; }
        public bool? IsActive { get; set; }

        public override bool IsValid()
        {
            return base.IsValid();
        }
    }
}