using ControleFinanceiro.Domain.Core.Commands;

namespace ControleFinanceiro.Domain.Cards.Commands
{
    public class UpdateCardCommand(int id, string name, int dueDate, int bestPurchaseDate, bool isActive) : Command
    {
        public int Id { get; private set; } = id;
        public string Name { get; private set; } = name;
        public int DueDate { get; private set; } = dueDate;
        public int BestPurchaseDay { get; private set; } = bestPurchaseDate;
        public bool IsActive { get; private set; } = isActive;

        public override bool IsValid()
        {
            if (Id <= 0)
                AddNotification(nameof(Id), "Deve ser maior que zero");

            if (string.IsNullOrEmpty(Name))
                AddNotification(nameof(Name), "Deve ser fornecido");

            if (DueDate <= 0)
                AddNotification(nameof(DueDate), "Deve ser maior que zero");

            if (BestPurchaseDay <= 0)
                AddNotification("Melhor dia para compra", "Deve ser maior que zero");

            return Valid;
        }
    }
}