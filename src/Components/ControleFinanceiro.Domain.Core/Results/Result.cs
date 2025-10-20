using System.Text.Json.Serialization;
using ControleFinanceiro.Domain.Core.Notifications;
using ControleFinanceiro.Domain.Core.Queries;

namespace ControleFinanceiro.Domain.Core.Results
{
    public class Result<T> : Notifiable where T : class
    {
        public Result()
        {
            QueryResult = new QueryResult<T>([]);
        }

        public Result(T? item)
        {
            if (item is not null)
                QueryResult = new QueryResult<T>(item);
        }

        public Result(ICollection<T> registros)
        {
            QueryResult = new QueryResult<T>(registros);
        }

        [JsonIgnore]
        public readonly string _dominio = typeof(T).Name.ToString().Replace("QueryResult", "");

        public QueryResult<T> QueryResult { get; private set; } = default!;

        private Dictionary<string, object>? _metadata;

        public void SetMetadata<TMeta>(string key, TMeta value)
        {
            _metadata ??= [];
            _metadata[key] = value!;
        }

        public TMeta? GetMetadata<TMeta>(string key)
        {
            if (_metadata is null)
                return default;

            return _metadata.TryGetValue(key, out var value) ? (TMeta)value : default!;
        }
    }
}