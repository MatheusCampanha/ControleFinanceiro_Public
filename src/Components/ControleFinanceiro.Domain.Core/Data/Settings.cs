namespace ControleFinanceiro.Domain.Core.Data
{
    public class Settings
    {
        public ConnectionStrings ConnectionStrings { get; set; } = default!;
        public AzureAd AzureAd { get; set; } = default!;
    }

    public class ConnectionStrings
    {
        public string DBApplication { get; set; } = default!;
    }

    public class AzureAd
    {
        public string Instance { get; set; } = default!;
        public string ClientId { get; set; } = default!;
        public string TenantId { get; set; } = default!;
        public string RedirectUri { get; set; } = default!;
        public string Scopes { get; set; } = default!;
    }
}