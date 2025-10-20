using ControleFinanceiro.Domain.Core.Queries;

namespace ControleFinanceiro.Domain.Expenses.Queries
{
    public class GetExpenseListQuery : Query
    {
        public DateTime? TargetMonthYear { get; set; }
        public int? CardId { get; set; }

        public override bool IsValid()
        {
            return base.IsValid();
        }
    }
}