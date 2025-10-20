using System.Data;
using ControleFinanceiro.Domain.Cards;
using ControleFinanceiro.Domain.Cards.DTO;
using ControleFinanceiro.Domain.Cards.Interface.Repositories;
using ControleFinanceiro.Domain.Cards.Queries;
using ControleFinanceiro.Domain.Core.Commands;
using ControleFinanceiro.Domain.Core.Data;
using ControleFinanceiro.Domain.Core.Extensions;
using ControleFinanceiro.Domain.Core.Results;
using ControleFinanceiro.Infra.Data.Repositories.Queries;
using Dapper;
using Npgsql;

namespace ControleFinanceiro.Infra.Data.Repositories
{
    public class CardRepository(Settings settings) : ICardRepository
    {
        private readonly Settings _settings = settings;

        public async Task<Result<Card>> GetById(int id)
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var param = new DynamicParameters();
                param.Add("@Id", id, DbType.Int32);

                var result = await connection.QueryFirstOrDefaultAsync<Card>(
                    CardRepositoryDicQueries.GetById, param, commandType: CommandType.Text);

                return new Result<Card>(result);
            }
            catch (PostgresException ex)
            {
                var result = new Result<Card>();
                result.AddNotification("DatabaseError", $"Erro PostgreSQL: {ex.Message}");
                return result;
            }
            catch (Exception ex)
            {
                var result = new Result<Card>();
                result.AddNotification("UnexpectedError", $"Erro inesperado: {ex.Message}");
                return result;
            }
        }

        public async Task<Result<Card>> GetAll()
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var queryResult = await connection.QueryAsync<Card>(
                    CardRepositoryDicQueries.GetAll, commandType: CommandType.Text);

                return new Result<Card>(queryResult.ToList());
            }
            catch (PostgresException ex)
            {
                var result = new Result<Card>();
                result.AddNotification("DatabaseError", $"Erro PostgreSQL: {ex.Message}");
                return result;
            }
            catch (Exception ex)
            {
                var result = new Result<Card>();
                result.AddNotification("UnexpectedError", $"Erro inesperado: {ex.Message}");
                return result;
            }
        }

        public async Task<Result<CardDTO>> GetAllResult()
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var queryResult = await connection.QueryAsync<CardDTO>(
                    CardRepositoryDicQueries.GetAll, commandType: CommandType.Text);

                return new Result<CardDTO>(queryResult.ToList());
            }
            catch (PostgresException ex)
            {
                var result = new Result<CardDTO>();
                result.AddNotification("DatabaseError", $"Erro PostgreSQL: {ex.Message}");
                return result;
            }
            catch (Exception ex)
            {
                var result = new Result<CardDTO>();
                result.AddNotification("UnexpectedError", $"Erro inesperado: {ex.Message}");
                return result;
            }
        }

        public async Task<Result<CardDTO>> GetByQueryResult(CardQuery query)
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var param = new DynamicParameters();
                param.Add("@Id", query.Id, DbType.Int32);
                param.Add("@Name", query.Name, DbType.String);
                param.Add("@IsActive", query.IsActive, DbType.Boolean);

                var queryResult = await connection.QueryAsync<CardDTO>(
                    CardRepositoryDicQueries.GetByQuery, param, commandType: CommandType.Text);

                return new Result<CardDTO>(
                    queryResult.OrderByDescending(c => c.IsActive)
                               .ThenByAccentInsensitive(c => c.Name)
                               .ToList());
            }
            catch (PostgresException ex)
            {
                var result = new Result<CardDTO>();
                result.AddNotification("DatabaseError", $"Erro PostgreSQL: {ex.Message}");
                return result;
            }
            catch (Exception ex)
            {
                var result = new Result<CardDTO>();
                result.AddNotification("UnexpectedError", $"Erro inesperado: {ex.Message}");
                return result;
            }
        }

        public async Task<Result<CardDTO>> GetByIdResult(int id)
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var param = new DynamicParameters();
                param.Add("@Id", id, DbType.Int32);

                var result = await connection.QueryFirstOrDefaultAsync<CardDTO>(
                    CardRepositoryDicQueries.GetById, param, commandType: CommandType.Text);

                return new Result<CardDTO>(result);
            }
            catch (PostgresException ex)
            {
                var result = new Result<CardDTO>();
                result.AddNotification("DatabaseError", $"Erro PostgreSQL: {ex.Message}");
                return result;
            }
            catch (Exception ex)
            {
                var result = new Result<CardDTO>();
                result.AddNotification("UnexpectedError", $"Erro inesperado: {ex.Message}");
                return result;
            }
        }

        public async Task<Result<CardDTO>> Create(Card card)
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var param = new DynamicParameters();
                param.Add("@Name", card.Name);
                param.Add("@DueDate", card.DueDate);
                param.Add("@BestPurchaseDay", card.BestPurchaseDay);
                param.Add("@IsActive", card.IsActive);

                var id = await connection.QuerySingleAsync<int>(
                    CardRepositoryDicQueries.Create, param, commandType: CommandType.Text);

                return new Result<CardDTO>(new CardDTO
                {
                    Id = id,
                    Name = card.Name,
                    DueDate = card.DueDate,
                    BestPurchaseDay = card.BestPurchaseDay,
                    IsActive = card.IsActive
                });
            }
            catch (PostgresException ex)
            {
                var result = new Result<CardDTO>();
                result.AddNotification("DatabaseError", $"Erro PostgreSQL: {ex.Message}");
                return result;
            }
            catch (Exception ex)
            {
                var result = new Result<CardDTO>();
                result.AddNotification("UnexpectedError", $"Erro inesperado: {ex.Message}");
                return result;
            }
        }

        public async Task<Result<CardDTO>> Update(Card card)
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var param = new DynamicParameters();
                param.Add("@Id", card.Id);
                param.Add("@Name", card.Name);
                param.Add("@DueDate", card.DueDate);
                param.Add("@BestPurchaseDay", card.BestPurchaseDay);
                param.Add("@IsActive", card.IsActive);

                await connection.ExecuteAsync(CardRepositoryDicQueries.Update, param, commandType: CommandType.Text);

                return new Result<CardDTO>(new CardDTO
                {
                    Id = card.Id,
                    Name = card.Name,
                    DueDate = card.DueDate,
                    BestPurchaseDay = card.BestPurchaseDay,
                    IsActive = card.IsActive
                });
            }
            catch (PostgresException ex)
            {
                var result = new Result<CardDTO>();
                result.AddNotification("DatabaseError", $"Erro PostgreSQL: {ex.Message}");
                return result;
            }
            catch (Exception ex)
            {
                var result = new Result<CardDTO>();
                result.AddNotification("UnexpectedError", $"Erro inesperado: {ex.Message}");
                return result;
            }
        }

        public async Task<CommandResult> Delete(CardDTO entity)
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var param = new { entity.Id };

                await connection.ExecuteAsync(CardRepositoryDicQueries.Delete, param, commandType: CommandType.Text);

                return new CommandResult();
            }
            catch (PostgresException ex)
            {
                var result = new CommandResult();
                result.AddNotification("DatabaseError", $"Erro PostgreSQL: {ex.Message}");
                return result;
            }
            catch (Exception ex)
            {
                var result = new CommandResult();
                result.AddNotification("UnexpectedError", $"Erro inesperado: {ex.Message}");
                return result;
            }
        }
    }
}