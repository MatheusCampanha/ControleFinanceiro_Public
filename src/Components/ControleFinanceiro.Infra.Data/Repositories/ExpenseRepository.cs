using System.Data;
using ControleFinanceiro.Domain.Core.Commands;
using ControleFinanceiro.Domain.Core.Data;
using ControleFinanceiro.Domain.Core.Extensions;
using ControleFinanceiro.Domain.Core.Results;
using ControleFinanceiro.Domain.Expenses;
using ControleFinanceiro.Domain.Expenses.DTO;
using ControleFinanceiro.Domain.Expenses.Interfaces.Repositories;
using ControleFinanceiro.Domain.Expenses.Queries;
using ControleFinanceiro.Infra.Data.Repositories.Queries;
using Dapper;
using Npgsql;

namespace ControleFinanceiro.Infra.Data.Repositories
{
    public class ExpenseRepository(Settings settings) : IExpenseRepository
    {
        private readonly Settings _settings = settings;

        public async Task<Result<Expense>> GetById(int id)
        {
            try
            {
                using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var param = new DynamicParameters();
                param.Add("@Id", id, DbType.Int32);

                var result = await connection.QueryFirstOrDefaultAsync<Expense>(ExpenseRepositoryDicQueries.GetById, param, commandType: CommandType.Text);

                return new Result<Expense>(result);
            }
            catch (PostgresException ex)
            {
                var result = new Result<Expense>();
                result.AddNotification("DatabaseError", $"Erro ao acessar o banco de dados: {ex.Message}");
                return result;
            }
            catch (Exception ex)
            {
                var result = new Result<Expense>();
                result.AddNotification("UnexpectedError", $"Erro inesperado: {ex.Message}");
                return result;
            }
        }

        public async Task<Result<Expense>> GetAll()
        {
            try
            {
                using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);

                var result = await connection.QueryAsync<Expense>(ExpenseRepositoryDicQueries.GetAll, commandType: CommandType.Text);
                var itens = result.ToList();

                return new Result<Expense>(itens);
            }
            catch (PostgresException ex)
            {
                var result = new Result<Expense>();
                result.AddNotification("DatabaseError", $"Erro ao acessar o banco de dados: {ex.Message}");
                return result;
            }
            catch (Exception ex)
            {
                var result = new Result<Expense>();
                result.AddNotification("UnexpectedError", $"Erro inesperado: {ex.Message}");
                return result;
            }
        }

        public async Task<Result<ExpenseDTO>> GetAllResult()
        {
            try
            {
                using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);

                var result = await connection.QueryAsync<ExpenseDTO>(ExpenseRepositoryDicQueries.GetAll, commandType: CommandType.Text);
                var itens = result.ToList();

                return new Result<ExpenseDTO>(itens);
            }
            catch (PostgresException ex)
            {
                var result = new Result<ExpenseDTO>();
                result.AddNotification("DatabaseError", $"Erro ao acessar o banco de dados: {ex.Message}");
                return result;
            }
            catch (Exception ex)
            {
                var result = new Result<ExpenseDTO>();
                result.AddNotification("UnexpectedError", $"Erro inesperado: {ex.Message}");
                return result;
            }
        }

        public async Task<Result<ExpenseDTO>> GetByIdResult(int id)
        {
            try
            {
                using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var param = new DynamicParameters();
                param.Add("@Id", id, DbType.Int32);

                var result = await connection.QueryFirstOrDefaultAsync<ExpenseDTO>(ExpenseRepositoryDicQueries.GetById, param, commandType: CommandType.Text);

                return new Result<ExpenseDTO>(result);
            }
            catch (PostgresException ex)
            {
                var result = new Result<ExpenseDTO>();
                result.AddNotification("DatabaseError", $"Erro ao acessar o banco de dados: {ex.Message}");
                return result;
            }
            catch (Exception ex)
            {
                var result = new Result<ExpenseDTO>();
                result.AddNotification("UnexpectedError", $"Erro inesperado: {ex.Message}");
                return result;
            }
        }

        public async Task<Result<ExpenseDTO>> GetRecurringActiveResult(DateTime startDate, DateTime endDate)
        {
            try
            {
                using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var param = new DynamicParameters();
                param.Add("@StartDate", startDate, DbType.Date);
                param.Add("@EndDate", endDate, DbType.Date);

                var result = await connection.QueryAsync<ExpenseDTO>(ExpenseRepositoryDicQueries.GetRecurringActive, param, commandType: CommandType.Text);
                var itens = result.ToList();

                return new Result<ExpenseDTO>(itens);
            }
            catch (PostgresException ex)
            {
                var result = new Result<ExpenseDTO>();
                result.AddNotification("DatabaseError", $"Erro ao acessar o banco de dados: {ex.Message}");
                return result;
            }
            catch (Exception ex)
            {
                var result = new Result<ExpenseDTO>();
                result.AddNotification("UnexpectedError", $"Erro inesperado: {ex.Message}");
                return result;
            }
        }

        public async Task<Result<ExpenseDTO>> GetByQueryResult(GetExpenseQuery query)
        {
            try
            {
                using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var param = new DynamicParameters();
                param.Add("@Id", query.Id, DbType.Int32);
                param.Add("@Description", query.Description, DbType.String);
                param.Add("@PurchaseDate", query.PurchaseDate, DbType.Date);
                param.Add("@EndDate", query.EndDate, DbType.Date);
                param.Add("@TotalAmount", query.TotalAmount, DbType.Decimal);
                param.Add("@InstallmentQty", query.InstallmentQty, DbType.Int32);
                param.Add("@IsRecurring", query.IsRecurring, DbType.Boolean);
                param.Add("@CategoryId", query.CategoryId, DbType.Int32);
                param.Add("@CardId", query.CardId, DbType.Int32);
                param.Add("@IsActive", query.IsActive, DbType.Boolean);
                param.Add("@DueDate", query.DueDate, DbType.Int32);

                var queryResult = await connection.QueryAsync<ExpenseDTO>(ExpenseRepositoryDicQueries.GetByQuery, param, commandType: CommandType.Text);
                var itens = queryResult.ToList();

                return new Result<ExpenseDTO>(itens);
            }
            catch (PostgresException ex)
            {
                var result = new Result<ExpenseDTO>();
                result.AddNotification("DatabaseError", $"Erro ao acessar o banco de dados: {ex.Message}");
                return result;
            }
            catch (Exception ex)
            {
                var result = new Result<ExpenseDTO>();
                result.AddNotification("UnexpectedError", $"Erro inesperado: {ex.Message}");
                return result;
            }
        }

        public async Task<Result<ExpenseDTO>> Create(Expense expense)
        {
            try
            {
                using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var param = new DynamicParameters();
                param.Add("@Description", expense.Description);
                param.Add("@PurchaseDate", expense.PurchaseDate);
                param.Add("@EndDate", expense.EndDate);
                param.Add("@TotalAmount", expense.TotalAmount);
                param.Add("@InstallmentQty", expense.InstallmentQty);
                param.Add("@IsRecurring", expense.IsRecurring);
                param.Add("@CategoryId", expense.CategoryId);
                param.Add("@CardId", expense.CardId);
                param.Add("@IsActive", expense.IsActive);

                var id = await connection.QuerySingleAsync<int>(ExpenseRepositoryDicQueries.Create, param, commandType: CommandType.Text);

                return new Result<ExpenseDTO>(new ExpenseDTO
                {
                    Id = id,
                    Description = expense.Description,
                    PurchaseDate = expense.PurchaseDate,
                    TotalAmount = expense.TotalAmount,
                    InstallmentQty = expense.InstallmentQty,
                    IsRecurring = expense.IsRecurring,
                    CategoryId = expense.CategoryId,
                    CardId = expense.CardId,
                    IsActive = expense.IsActive
                });
            }
            catch (PostgresException ex)
            {
                var result = new Result<ExpenseDTO>();
                result.AddNotification("DatabaseError", $"Erro ao acessar o banco de dados: {ex.Message}");
                return result;
            }
            catch (Exception ex)
            {
                var result = new Result<ExpenseDTO>();
                result.AddNotification("UnexpectedError", $"Erro inesperado: {ex.Message}");
                return result;
            }
        }

        public async Task<Result<ExpenseDTO>> Update(Expense expense)
        {
            try
            {
                using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var param = new DynamicParameters();
                param.Add("@Id", expense.Id);
                param.Add("@Description", expense.Description);
                param.Add("@PurchaseDate", expense.PurchaseDate);
                param.Add("@EndDate", expense.EndDate);
                param.Add("@TotalAmount", expense.TotalAmount);
                param.Add("@InstallmentQty", expense.InstallmentQty);
                param.Add("@IsRecurring", expense.IsRecurring);
                param.Add("@CategoryId", expense.CategoryId);
                param.Add("@CardId", expense.CardId);
                param.Add("@DueDate", expense.DueDate);
                param.Add("@IsActive", expense.IsActive);

                await connection.ExecuteAsync(ExpenseRepositoryDicQueries.Update, param, commandType: CommandType.Text);

                return new Result<ExpenseDTO>(new ExpenseDTO
                {
                    Id = expense.Id,
                    Description = expense.Description,
                    PurchaseDate = expense.PurchaseDate,
                    TotalAmount = expense.TotalAmount,
                    InstallmentQty = expense.InstallmentQty,
                    IsRecurring = expense.IsRecurring,
                    CategoryId = expense.CategoryId,
                    CardId = expense.CardId,
                    IsActive = expense.IsActive
                });
            }
            catch (PostgresException ex)
            {
                var result = new Result<ExpenseDTO>();
                result.AddNotification("DatabaseError", $"Erro ao acessar o banco de dados: {ex.Message}");
                return result;
            }
            catch (Exception ex)
            {
                var result = new Result<ExpenseDTO>();
                result.AddNotification("UnexpectedError", $"Erro inesperado: {ex.Message}");
                return result;
            }
        }

        public async Task<Result<ExpenseDTO>> GetForListResult(GetExpenseListQuery query)
        {
            try
            {
                using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var param = new DynamicParameters();
                param.Add("@TargetMonthYear", query.TargetMonthYear, DbType.Date);
                param.Add("@CardId", query.CardId, DbType.Int32);

                var queryResult = await connection.QueryAsync<ExpenseDTO>(ExpenseRepositoryDicQueries.GetForList, param, commandType: CommandType.Text);
                var itens = queryResult
                    .OrderByAccentInsensitive(i => i.Description)
                    .ToList();

                return new Result<ExpenseDTO>(itens);
            }
            catch (PostgresException ex)
            {
                var result = new Result<ExpenseDTO>();
                result.AddNotification("DatabaseError", $"Erro ao acessar o banco de dados: {ex.Message}");
                return result;
            }
            catch (Exception ex)
            {
                var result = new Result<ExpenseDTO>();
                result.AddNotification("UnexpectedError", $"Erro inesperado: {ex.Message}");
                return result;
            }
        }

        public async Task<CommandResult> Delete(ExpenseDTO entity)
        {
            try
            {
                using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var param = new { entity.Id };

                await connection.ExecuteAsync(ExpenseRepositoryDicQueries.Delete, param, commandType: CommandType.Text);

                return new CommandResult();
            }
            catch (PostgresException ex)
            {
                var result = new CommandResult();
                result.AddNotification("DatabaseError", $"Erro ao acessar o banco de dados: {ex.Message}");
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