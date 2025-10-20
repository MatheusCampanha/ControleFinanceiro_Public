namespace ControleFinanceiro.Domain.Core.Helpers
{
    public class DateHelper
    {
        public static int GetMonthDifferenceInclusive(DateTime start, DateTime end)
        {
            return (end.Year - start.Year) * 12 + end.Month - start.Month + 1;
        }

        public static List<string> GetBillMonthsWithCard(DateTime purchaseDate, int count, int bestPurchaseDay)
        {
            var billMonths = new List<string>();

            var faturaMonth = (purchaseDate.Day >= bestPurchaseDay)
                ? purchaseDate.AddMonths(1)
                : purchaseDate;

            bool primeiraParcelaNaFatura = bestPurchaseDay <= 10;

            var firstParcelMonth = primeiraParcelaNaFatura
                ? faturaMonth
                : faturaMonth.AddMonths(1);

            for (int i = 0; i < count; i++)
            {
                var month = firstParcelMonth.AddMonths(i);
                billMonths.Add($"{month.Month:D2}/{month.Year}");
            }

            return billMonths;
        }

        public static List<string> GetBillMonths(DateTime purchaseDate, int count)
        {
            var billMonths = new List<string>();

            var firstMonth = new DateTime(purchaseDate.Year, purchaseDate.Month, 1);

            for (int i = 0; i < count; i++)
            {
                var month = firstMonth.AddMonths(i);
                billMonths.Add(month.ToString("MM/yyyy"));
            }

            return billMonths;
        }

        public static DateTime GetDueDateFromBillMonth(string billMonthYear, int dueDay)
        {
            // Parse MM/yyyy format
            var parts = billMonthYear.Split('/');
            var month = int.Parse(parts[0]);
            var year = int.Parse(parts[1]);

            // Handle last day of month for months with less days
            var maxDaysInMonth = DateTime.DaysInMonth(year, month);
            var adjustedDueDay = Math.Min(dueDay, maxDaysInMonth);

            return new DateTime(year, month, adjustedDueDay);
        }
    }
}