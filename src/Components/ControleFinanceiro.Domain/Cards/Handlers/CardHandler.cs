using ControleFinanceiro.Domain.Cards.Commands;
using ControleFinanceiro.Domain.Cards.DTO;
using ControleFinanceiro.Domain.Cards.Interface.Handlers;
using ControleFinanceiro.Domain.Cards.Interface.Repositories;
using ControleFinanceiro.Domain.Cards.Queries;
using ControleFinanceiro.Domain.Core.Commands;
using ControleFinanceiro.Domain.Core.Results;

namespace ControleFinanceiro.Domain.Cards.Handlers
{
    public class CardHandler(ICardRepository cardRepository) : ICardHandler
    {
        private readonly ICardRepository _cardRepository = cardRepository;

        public async Task<Result<CardDTO>> Handle()
        {
            return await _cardRepository.GetAllResult();
        }

        public async Task<Result<CardDTO>> Handle(CreateCardCommand command)
        {
            var errorResult = new Result<CardDTO>();

            if (!command.IsValid())
            {
                errorResult.AddNotifications(command);
                return errorResult;
            }

            var uniqueResult = await _cardRepository.GetByQueryResult(new CardQuery { Name = command.Name });
            if (uniqueResult.Invalid)
            {
                errorResult.AddNotifications(uniqueResult);
                return errorResult;
            }

            var unique = uniqueResult.QueryResult?.Itens?.FirstOrDefault();
            if (unique is not null)
            {
                errorResult.AddNotification("Nome", "Já cadastrado");
                return errorResult;
            }

            var card = new Card(
                name: command.Name,
                dueDate: command.DueDate,
                bestPurchaseDate: command.BestPurchaseDay,
                isActive: true
            );

            if (card.Invalid)
            {
                errorResult.AddNotifications(card);
                return errorResult;
            }

            return await _cardRepository.Create(card);
        }

        public async Task<Result<CardDTO>> Handle(ICollection<CardDTO> importedCards)
        {
            var errorResult = new Result<CardDTO>();

            try
            {
                var cardList = new List<CardDTO>();
                var cardMap = new Dictionary<int, int>();

                foreach (var importedCard in importedCards)
                {
                    var newCard = new Card(
                            name: importedCard.Name,
                            dueDate: importedCard.DueDate,
                            bestPurchaseDate: importedCard.BestPurchaseDay,
                            isActive: importedCard.IsActive);

                    var createResult = await _cardRepository.Create(newCard);
                    if (createResult.Invalid)
                    {
                        errorResult.AddNotifications(createResult);
                        return errorResult;
                    }

                    var created = createResult.QueryResult.Itens.First();
                    cardMap[importedCard.Id] = created.Id;
                    cardList.Add(created);
                }

                var result = new Result<CardDTO>(cardList);
                result.SetMetadata("CardMap", cardMap);

                return result;
            }
            catch (Exception ex)
            {
                errorResult.AddNotification("Erro ao sincrozinar cartões", ex.Message);
                return errorResult;
            }
        }

        public async Task<CommandResult> Handle(UpdateCardCommand command)
        {
            var result = new CommandResult();

            if (!command.IsValid())
            {
                result.AddNotifications(command);
                return result;
            }

            var uniqueResult = await _cardRepository.GetByQueryResult(new CardQuery { Name = command.Name });
            if (uniqueResult.Invalid)
            {
                result.AddNotifications(uniqueResult);
                return result;
            }

            var unique = uniqueResult.QueryResult?.Itens?.FirstOrDefault();
            if (unique?.Id != command.Id)
            {
                result.AddNotification("Nome", "Já cadastrado");
                return result;
            }

            var cardResult = await _cardRepository.GetById(command.Id);
            if (cardResult.Invalid)
            {
                result.AddNotifications(cardResult);
                return result;
            }

            var card = cardResult.QueryResult.Itens.First();

            card.SetName(command.Name);
            card.SetDueDate(command.DueDate);
            card.SetBestPurchaseDay(command.BestPurchaseDay);
            card.SetIsActive(command.IsActive);

            if (card.Invalid)
            {
                result.AddNotifications(card);
                return result;
            }

            await _cardRepository.Update(card);

            return result;
        }

        public async Task<CommandResult> DeleteRange(List<int> cardsToDelete)
        {
            var result = new CommandResult();

            if (cardsToDelete == null || cardsToDelete.Count == 0)
                return result;

            foreach (var card in cardsToDelete)
            {
                var getResult = await _cardRepository.GetByIdResult(card);
                if (getResult.Invalid)
                {
                    result.AddNotifications(getResult);
                    continue;
                }

                var entity = getResult.QueryResult?.Itens?.FirstOrDefault();
                if (entity != null)
                {
                    var deleteResult = await _cardRepository.Delete(entity);
                    if (deleteResult.Invalid)
                        result.AddNotifications(deleteResult);
                }
            }

            return result;
        }
    }
}