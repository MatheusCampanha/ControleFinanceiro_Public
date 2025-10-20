namespace ControleFinanceiro.App.Models
{
    public class ConferenceState
    {
        public int? SelectedCardId { get; set; }
        public DateTime SelectedMonth { get; set; }
        public List<int> CheckedIds { get; set; } = new();
        public string? SortOption { get; set; }
    }
}