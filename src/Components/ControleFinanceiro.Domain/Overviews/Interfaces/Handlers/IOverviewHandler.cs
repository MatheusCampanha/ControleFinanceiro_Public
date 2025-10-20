using ControleFinanceiro.Domain.Core.Results;
using ControleFinanceiro.Domain.Overviews.DTO;

namespace ControleFinanceiro.Domain.Overviews.Interfaces.Handlers
{
    public interface IOverviewHandler
    {
        Task<Result<OverviewMonthlyDTO>> Handle(string targetMonthYear);
    }
}