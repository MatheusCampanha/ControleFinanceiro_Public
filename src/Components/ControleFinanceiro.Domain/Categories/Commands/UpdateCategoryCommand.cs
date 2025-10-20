using ControleFinanceiro.Domain.Core.Commands;

namespace ControleFinanceiro.Domain.Categories.Commands
{
    public class UpdateCategoryCommand(int id, string name, bool isActive) : Command
    {
        public int Id { get; private set; } = id;
        public string Name { get; private set; } = name;
        public bool IsActive { get; private set; } = isActive;

        public override bool IsValid()
        {
            if (Id <= 0)
                AddNotification(nameof(Id), "Deve ser maior que zero");

            if (string.IsNullOrEmpty(Name))
                AddNotification(nameof(Name), "Deve ser preenchido");

            return Valid;
        }
    }
}