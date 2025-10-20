using ControleFinanceiro.Domain.Core.Queries;

namespace ControleFinanceiro.Domain.Expenses.Queries
{
    public class GetExpenseQuery : Query
    {
        public int? Id { get; set; }
        public string? Description { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? TotalAmount { get; set; }
        public int? InstallmentQty { get; set; }
        public bool? IsRecurring { get; set; }
        public int? CategoryId { get; set; }
        public int? CardId { get; set; }
        public bool? IsActive { get; set; }
        public int? DueDate { get; set; }
    }
}