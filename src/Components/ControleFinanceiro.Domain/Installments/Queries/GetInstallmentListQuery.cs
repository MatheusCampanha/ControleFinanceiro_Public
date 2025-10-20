using ControleFinanceiro.Domain.Core.Queries;

namespace ControleFinanceiro.Domain.Installments.Queries
{
    public class GetInstallmentListQuery : Query
    {
        public string? TargetMonthYear { get; set; }
        public int? CardId { get; set; }

        public override bool IsValid()
        {
            return base.IsValid();
        }
    }
}