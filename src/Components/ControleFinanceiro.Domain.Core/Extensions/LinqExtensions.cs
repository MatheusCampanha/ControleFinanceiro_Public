using System.Globalization;
using System.Text;

namespace ControleFinanceiro.Domain.Core.Extensions
{
    public static class LinqExtensions
    {
        public static IOrderedEnumerable<T> OrderByAccentInsensitive<T>(
        this IEnumerable<T> source,
        Func<T, string> selector)
        {
            return source.OrderBy(x => RemoveDiacritics(selector(x)));
        }

        public static IOrderedEnumerable<T> ThenByAccentInsensitive<T>(
            this IOrderedEnumerable<T> source,
            Func<T, string> selector)
        {
            return source.ThenBy(x => RemoveDiacritics(selector(x)));
        }

        public static IOrderedEnumerable<T> ThenByDescendingAccentInsensitive<T>(
            this IOrderedEnumerable<T> source,
            Func<T, string> selector)
        {
            return source.ThenByDescending(x => RemoveDiacritics(selector(x)));
        }

        private static string RemoveDiacritics(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return text;

            var normalized = text.Normalize(NormalizationForm.FormD);
            var chars = normalized
                .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                .ToArray();

            return new string(chars).Normalize(NormalizationForm.FormC);
        }
    }
}