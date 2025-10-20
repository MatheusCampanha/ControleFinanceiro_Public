using System.Text.Json.Serialization;
using ControleFinanceiro.Domain.Core.Notifications;

namespace ControleFinanceiro.Domain.Core.Queries
{
    public class QueryResult<T> : Notifiable where T : class
    {
        [JsonIgnore]
        public readonly string _dominio = typeof(T).Name.ToString().Replace("QueryResult", "");

        public QueryResult(T item)
        {
            CurrentPage = 1;
            Itens = [item];

            ItensPerpage = Itens.Count;
            TotalItens = Itens.Count;
        }

        public QueryResult(ICollection<T> itens)
        {
            CurrentPage = 1;
            Itens = itens;

            ItensPerpage = Itens.Count;
            TotalItens = Itens.Count;
        }

        public int CurrentPage { get; private set; }
        public int ItensPerpage { get; private set; }
        public long TotalItens { get; private set; }
        public ICollection<T> Itens { get; private set; }
    }
}