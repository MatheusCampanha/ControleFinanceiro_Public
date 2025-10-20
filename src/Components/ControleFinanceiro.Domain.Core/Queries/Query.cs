using ControleFinanceiro.Domain.Core.Notifications;

namespace ControleFinanceiro.Domain.Core.Queries
{
    public class Query : Notifiable
    {
        public int CurrentPage { get; set; } = 1;
        public int ItensPerPage { get; set; } = 200;

        public virtual bool IsValid()
        {
            if (CurrentPage < 1)
                AddNotification("PaginaAtual", "Pagina Atual deve ser maior que zero");

            if (ItensPerPage < 1)
                AddNotification("RegistrosPorPagina", "Registros Por Pagina deve ser maior que 0");

            return Valid;
        }
    }
}