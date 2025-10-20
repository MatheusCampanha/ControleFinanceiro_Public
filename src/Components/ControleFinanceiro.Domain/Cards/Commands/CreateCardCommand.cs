using ControleFinanceiro.Domain.Core.Commands;

namespace ControleFinanceiro.Domain.Cards.Commands
{
    public class CreateCardCommand(string name, int dueDate, int bestPurchaseDate) : Command
    {
        public string Name { get; private set; } = name;
        public int DueDate { get; private set; } = dueDate;
        public int BestPurchaseDay { get; private set; } = bestPurchaseDate;

        public override bool IsValid()
        {
            if (string.IsNullOrEmpty(Name))
                AddNotification("Nome", "Deve ser fornecido");

            if (DueDate <= 0)
                AddNotification("Dia Vencimento", "Deve ser maior que zero");

            if (BestPurchaseDay <= 0)
                AddNotification("Melhor dia para compra", "Deve ser maior que zero");

            return Valid;
        }
    }
}