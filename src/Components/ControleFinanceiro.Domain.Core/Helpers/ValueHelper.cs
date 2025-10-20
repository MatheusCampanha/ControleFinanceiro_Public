namespace ControleFinanceiro.Domain.Core.Helpers
{
    public static class ValueHelper
    {
        public static List<decimal> GetTotalInstallment(decimal totalValue, int installmentCount)
        {
            var installments = new List<decimal>();

            decimal baseValue = Math.Floor((totalValue / installmentCount) * 100) / 100;

            decimal totalBase = baseValue * installmentCount;

            decimal difference = totalValue - totalBase;

            int extraCents = (int)Math.Round(difference * 100);

            for (int i = 0; i < installmentCount; i++)
            {
                decimal value = baseValue;

                if (i < extraCents)
                    value += 0.01m;

                installments.Add(value);
            }

            return installments;
        }
    }
}