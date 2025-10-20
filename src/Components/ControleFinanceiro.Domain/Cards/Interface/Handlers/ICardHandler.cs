using ControleFinanceiro.Domain.Cards.Commands;
using ControleFinanceiro.Domain.Cards.DTO;
using ControleFinanceiro.Domain.Core.Commands;
using ControleFinanceiro.Domain.Core.Results;

namespace ControleFinanceiro.Domain.Cards.Interface.Handlers
{
    public interface ICardHandler
    {
        Task<Result<CardDTO>> Handle();

        Task<Result<CardDTO>> Handle(CreateCardCommand command);

        Task<Result<CardDTO>> Handle(ICollection<CardDTO> importedCards);

        Task<CommandResult> Handle(UpdateCardCommand command);

        Task<CommandResult> DeleteRange(List<int> cardsToDelete);
    }
}