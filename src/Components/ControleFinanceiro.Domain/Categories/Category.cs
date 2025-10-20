using ControleFinanceiro.Domain.Core.Entities;

namespace ControleFinanceiro.Domain.Categories
{
    public class Category : Entity
    {
        protected Category()
        { }

        public Category(string name, bool isActive)
        {
            SetName(name);
            SetIsActive(isActive);
        }

        public string Name { get; private set; } = default!;
        public bool IsActive { get; private set; }

        public void SetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                AddNotification("Category.name", "Deve ser preenchido");

            if (Valid)
                Name = name;
        }

        public void SetIsActive(bool isActive)
        {
            if (Valid)
                IsActive = isActive;
        }
    }
}