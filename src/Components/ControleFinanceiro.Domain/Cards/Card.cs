using ControleFinanceiro.Domain.Core.Entities;

namespace ControleFinanceiro.Domain.Cards
{
    public class Card : Entity
    {
        protected Card()
        { }

        public Card(string name, int dueDate, int bestPurchaseDate, bool isActive)
        {
            SetName(name);
            SetDueDate(dueDate);
            SetBestPurchaseDay(bestPurchaseDate);
            SetIsActive(isActive);
        }

        public string Name { get; private set; } = default!;
        public int DueDate { get; private set; }
        public int BestPurchaseDay { get; private set; }
        public bool IsActive { get; private set; }

        public void SetName(string name)
        {
            if (string.IsNullOrEmpty(name))
                AddNotification("Card.name", "Deve ser fornecido");

            if (Valid)
                Name = name;
        }

        public void SetDueDate(int dueDate)
        {
            if (dueDate <= 0)
                AddNotification("Card.dueDate", "Deve ser maior que zero");

            if (Valid)
                DueDate = dueDate;
        }

        public void SetBestPurchaseDay(int bestPurchaseDate)
        {
            if (bestPurchaseDate <= 0)
                AddNotification("Card.bestPurchaseDate", "Deve ser maior que zero");

            if (Valid)
                BestPurchaseDay = bestPurchaseDate;
        }

        public void SetIsActive(bool isActive)
        {
            if (Valid)
                IsActive = isActive;
        }
    }
}