using ControleFinanceiro.Domain.Cards.DTO;
using ControleFinanceiro.Domain.Cards.Queries;
using ControleFinanceiro.Domain.Core.Commands;
using ControleFinanceiro.Domain.Core.Results;

namespace ControleFinanceiro.Domain.Cards.Interface.Repositories
{
    public interface ICardRepository
    {
        Task<Result<Card>> GetById(int id);

        Task<Result<Card>> GetAll();

        Task<Result<CardDTO>> GetAllResult();

        Task<Result<CardDTO>> GetByQueryResult(CardQuery query);

        Task<Result<CardDTO>> GetByIdResult(int id);

        Task<Result<CardDTO>> Create(Card card);

        Task<Result<CardDTO>> Update(Card card);

        Task<CommandResult> Delete(CardDTO entity);
    }
}