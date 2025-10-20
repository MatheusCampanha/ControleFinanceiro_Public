using ControleFinanceiro.Domain.Cards.DTO;
using ControleFinanceiro.Domain.Categories.DTO;
using ControleFinanceiro.Domain.Expenses.DTO;
using ControleFinanceiro.Domain.Installments.DTO;

namespace ControleFinanceiro.App.Models
{
    public class BackupJsonDTO
    {
        public DateTime BackupDate { get; set; } = DateTime.UtcNow;
        public ICollection<CardDTO> Cards { get; set; } = [];
        public ICollection<CategoryDTO> Categories { get; set; } = [];
        public ICollection<ExpenseDTO> Expenses { get; set; } = [];
        public ICollection<InstallmentDTO> Installments { get; set; } = [];
    }
}