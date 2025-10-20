using ControleFinanceiro.Domain.Core.Queries;

namespace ControleFinanceiro.Domain.Installments.Queries
{
    public class GetInstallmentQuery : Query
    {
        public int? Id { get; set; }
        public int? ExpenseId { get; set; }
        public int? InstallmentNumber { get; set; }
        public decimal? Amount { get; set; }
        public string? BillMonthYear { get; set; } = default!;
        public bool? IsPaid { get; set; }
        public bool? IsChecked { get; set; }

        public override bool IsValid()
        {
            return base.IsValid();
        }
    }
}