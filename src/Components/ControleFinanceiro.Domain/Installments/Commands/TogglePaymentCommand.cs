using ControleFinanceiro.Domain.Core.Commands;

namespace ControleFinanceiro.Domain.Installments.Commands
{
    public class TogglePaymentCommand(string targetMonthYear, int identifier, bool isCardRelated) : Command
    {
        public string TargetMonthYear { get; set; } = targetMonthYear;
        public int Identifier { get; private set; } = identifier;
        public bool IsCardRelated { get; private set; } = isCardRelated;

        public override bool IsValid()
        {
            return Valid;
        }
    }
}