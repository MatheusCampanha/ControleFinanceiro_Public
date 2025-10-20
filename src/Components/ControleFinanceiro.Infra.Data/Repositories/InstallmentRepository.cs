using System.Data;
using ControleFinanceiro.Domain.Core.Commands;
using ControleFinanceiro.Domain.Core.Data;
using ControleFinanceiro.Domain.Core.Extensions;
using ControleFinanceiro.Domain.Core.Results;
using ControleFinanceiro.Domain.Expenses;
using ControleFinanceiro.Domain.Installments;
using ControleFinanceiro.Domain.Installments.Commands;
using ControleFinanceiro.Domain.Installments.DTO;
using ControleFinanceiro.Domain.Installments.Interfaces.Repositories;
using ControleFinanceiro.Domain.Installments.Queries;
using ControleFinanceiro.Domain.Overviews.DTO;
using ControleFinanceiro.Infra.Data.Repositories.Queries;
using Dapper;
using Npgsql;

namespace ControleFinanceiro.Infra.Data.Repositories
{
    public class InstallmentRepository(Settings settings) : IInstallmentRepository
    {
        private readonly Settings _settings = settings;

        public async Task<Result<Installment>> GetById(int id)
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var param = new DynamicParameters();
                param.Add("@Id", id, DbType.Int32);

                var result = await connection.QueryFirstOrDefaultAsync<Installment>(
                    InstallmentRepositoryDicQueries.GetById, param, commandType: CommandType.Text);

                return new Result<Installment>(result);
            }
            catch (PostgresException ex)
            {
                var result = new Result<Installment>();
                result.AddNotification("DatabaseError", $"Erro PostgreSQL: {ex.Message}");
                return result;
            }
            catch (Exception ex)
            {
                var result = new Result<Installment>();
                result.AddNotification("UnexpectedError", $"Erro inesperado: {ex.Message}");
                return result;
            }
        }

        public async Task<Result<EditInstallmentDTO>> GetByIdResult(int id)
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var param = new DynamicParameters();
                param.Add("@Id", id, DbType.Int32);

                var result = await connection.QueryFirstOrDefaultAsync<EditInstallmentDTO>(
                    InstallmentRepositoryDicQueries.GetById, param, commandType: CommandType.Text);

                return new Result<EditInstallmentDTO>(result);
            }
            catch (PostgresException ex)
            {
                var result = new Result<EditInstallmentDTO>();
                result.AddNotification("DatabaseError", $"Erro PostgreSQL: {ex.Message}");
                return result;
            }
            catch (Exception ex)
            {
                var result = new Result<EditInstallmentDTO>();
                result.AddNotification("UnexpectedError", $"Erro inesperado: {ex.Message}");
                return result;
            }
        }

        public async Task<Result<Installment>> GetAll()
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var queryResult = await connection.QueryAsync<Installment>(
                    InstallmentRepositoryDicQueries.GetAll, commandType: CommandType.Text);

                return new Result<Installment>(queryResult.ToList());
            }
            catch (PostgresException ex)
            {
                var result = new Result<Installment>();
                result.AddNotification("DatabaseError", $"Erro PostgreSQL: {ex.Message}");
                return result;
            }
            catch (Exception ex)
            {
                var result = new Result<Installment>();
                result.AddNotification("UnexpectedError", $"Erro inesperado: {ex.Message}");
                return result;
            }
        }

        public async Task<Result<InstallmentDTO>> GetAllResult()
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var queryResult = await connection.QueryAsync<InstallmentDTO>(
                    InstallmentRepositoryDicQueries.GetAll, commandType: CommandType.Text);

                return new Result<InstallmentDTO>(queryResult.ToList());
            }
            catch (PostgresException ex)
            {
                var result = new Result<InstallmentDTO>();
                result.AddNotification("DatabaseError", $"Erro PostgreSQL: {ex.Message}");
                return result;
            }
            catch (Exception ex)
            {
                var result = new Result<InstallmentDTO>();
                result.AddNotification("UnexpectedError", $"Erro inesperado: {ex.Message}");
                return result;
            }
        }

        public async Task<Result<InstallmentDTO>> GetByQueryResult(GetInstallmentQuery query)
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var param = new DynamicParameters();
                param.Add("@Id", query.Id, DbType.Int32);
                param.Add("@ExpenseId", query.ExpenseId, DbType.Int32);
                param.Add("@InstallmentNumber", query.InstallmentNumber, DbType.Int32);
                param.Add("@Amount", query.Amount, DbType.Decimal);
                param.Add("@BillMonthYear", query.BillMonthYear, DbType.String);
                param.Add("@IsPaid", query.IsPaid, DbType.Boolean);

                var queryResult = await connection.QueryAsync<InstallmentDTO>(
                    InstallmentRepositoryDicQueries.GetByQuery, param, commandType: CommandType.Text);

                return new Result<InstallmentDTO>(queryResult.ToList());
            }
            catch (PostgresException ex)
            {
                var result = new Result<InstallmentDTO>();
                result.AddNotification("DatabaseError", $"Erro PostgreSQL: {ex.Message}");
                return result;
            }
            catch (Exception ex)
            {
                var result = new Result<InstallmentDTO>();
                result.AddNotification("UnexpectedError", $"Erro inesperado: {ex.Message}");
                return result;
            }
        }

        public async Task<Result<InstallmentListDTO>> GetForListResult(GetInstallmentListQuery query)
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var param = new DynamicParameters();
                param.Add("@TargetMonthYear", query.TargetMonthYear, DbType.String);
                param.Add("@CardId", query.CardId, DbType.Int32);

                var queryResult = await connection.QueryAsync<InstallmentListDTO>(
                    InstallmentRepositoryDicQueries.GetForList, param, commandType: CommandType.Text);

                var itens = queryResult
                    .OrderByAccentInsensitive(i => i.CardName)
                    .ThenByAccentInsensitive(i => i.Description)
                    .ThenByDescending(i => i.InstallmentValue)
                    .ThenBy(i => i.InstallmentNumber)
                    .ToList();

                return new Result<InstallmentListDTO>(itens);
            }
            catch (PostgresException ex)
            {
                var result = new Result<InstallmentListDTO>();
                result.AddNotification("DatabaseError", $"Erro PostgreSQL: {ex.Message}");
                return result;
            }
            catch (Exception ex)
            {
                var result = new Result<InstallmentListDTO>();
                result.AddNotification("UnexpectedError", $"Erro inesperado: {ex.Message}");
                return result;
            }
        }

        public async Task<Result<OverviewMonthlyDTO>> GetByTargetMonthYearResult(string targetMonthYear)
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var param = new DynamicParameters();
                param.Add("@TargetMonthYear", targetMonthYear, DbType.String);

                var queryResult = await connection.QueryAsync<OverviewMonthlyDTO>(
                    InstallmentRepositoryDicQueries.GetByTargetMonthYear, param, commandType: CommandType.Text);

                var itens = queryResult
                    .OrderBy(i => i.IsPaid)
                    .ThenByDescending(i => i.IsCardRelated)
                    .ThenByAccentInsensitive(i => i.Description)
                    .ThenByDescending(i => i.Value)
                    .ToList();

                return new Result<OverviewMonthlyDTO>(itens);
            }
            catch (PostgresException ex)
            {
                var result = new Result<OverviewMonthlyDTO>();
                result.AddNotification("DatabaseError", $"Erro PostgreSQL: {ex.Message}");
                return result;
            }
            catch (Exception ex)
            {
                var result = new Result<OverviewMonthlyDTO>();
                result.AddNotification("UnexpectedError", $"Erro inesperado: {ex.Message}");
                return result;
            }
        }

        public async Task<Result<OverviewCategoryDTO>> GetGroupedByCategoryResult(string startDate, string endDate, int? cardId)
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var param = new DynamicParameters();
                param.Add("@StartDate", startDate, DbType.String);
                param.Add("@EndDate", endDate, DbType.String);
                param.Add("@CardId", cardId, DbType.Int32);

                var queryResult = await connection.QueryAsync<OverviewCategoryDTO>(
                    InstallmentRepositoryDicQueries.GetGroupedByCategory, param, commandType: CommandType.Text);

                return new Result<OverviewCategoryDTO>(queryResult.ToList());
            }
            catch (PostgresException ex)
            {
                var result = new Result<OverviewCategoryDTO>();
                result.AddNotification("DatabaseError", $"Erro PostgreSQL: {ex.Message}");
                return result;
            }
            catch (Exception ex)
            {
                var result = new Result<OverviewCategoryDTO>();
                result.AddNotification("UnexpectedError", $"Erro inesperado: {ex.Message}");
                return result;
            }
        }

        public async Task<Result<InstallmentDTO>> Create(Installment installment)
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var param = new DynamicParameters();
                param.Add("@ExpenseId", installment.ExpenseId);
                param.Add("@InstallmentNumber", installment.InstallmentNumber);
                param.Add("@BillMonthYear", installment.BillMonthYear);
                param.Add("@DueDate", installment.DueDate);
                param.Add("@Amount", installment.Amount);
                param.Add("@IsPaid", installment.IsPaid);

                var id = await connection.QuerySingleAsync<int>(
                    InstallmentRepositoryDicQueries.Create, param, commandType: CommandType.Text);

                return new Result<InstallmentDTO>(new InstallmentDTO
                {
                    Id = id,
                    ExpenseId = installment.ExpenseId,
                    InstallmentNumber = installment.InstallmentNumber,
                    BillMonthYear = installment.BillMonthYear,
                    DueDate = installment.DueDate,
                    Amount = installment.Amount,
                    IsPaid = installment.IsPaid
                });
            }
            catch (PostgresException ex)
            {
                var result = new Result<InstallmentDTO>();
                result.AddNotification("DatabaseError", $"Erro PostgreSQL: {ex.Message}");
                return result;
            }
            catch (Exception ex)
            {
                var result = new Result<InstallmentDTO>();
                result.AddNotification("UnexpectedError", $"Erro inesperado: {ex.Message}");
                return result;
            }
        }

        public async Task<CommandResult> Update(Installment installment)
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var param = new DynamicParameters();
                param.Add("@Id", installment.Id);
                param.Add("@BillMonthYear", installment.BillMonthYear);
                param.Add("@Amount", installment.Amount);
                param.Add("@DueDate", installment.DueDate);

                await connection.ExecuteAsync(InstallmentRepositoryDicQueries.Update, param, commandType: CommandType.Text);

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

        public async Task<CommandResult> DeleteUnpaidByExpenseId(int expenseId)
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var param = new DynamicParameters();
                param.Add("@ExpenseId", expenseId, DbType.Int32);

                await connection.ExecuteAsync(InstallmentRepositoryDicQueries.DeleteUnpaidByExpenseId, param, commandType: CommandType.Text);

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

        public async Task<CommandResult> Delete(int installmentId)
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var param = new DynamicParameters();
                param.Add("@InstallmentId", installmentId, DbType.Int32);

                await connection.ExecuteAsync(InstallmentRepositoryDicQueries.Delete, param, commandType: CommandType.Text);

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

        public async Task<CommandResult> TogglePayment(TogglePaymentCommand command)
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var param = new DynamicParameters();
                param.Add("@TargetMonthYear", command.TargetMonthYear, DbType.String);
                param.Add("@Identifier", command.Identifier, DbType.Int32);
                param.Add("@IsCardRelated", command.IsCardRelated, DbType.Boolean);

                await connection.ExecuteAsync(InstallmentRepositoryDicQueries.TogglePayment, param, commandType: CommandType.Text);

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

        public async Task<CommandResult> Delete(InstallmentDTO entity)
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var param = new { entity.Id };

                await connection.ExecuteAsync(InstallmentRepositoryDicQueries.Delete, param, commandType: CommandType.Text);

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

        public async Task<CommandResult> DeleteAfterMonth(int expenseId, string billMonthYear)
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var param = new DynamicParameters();
                param.Add("@ExpenseId", expenseId, DbType.Int32);
                param.Add("@BillMonthYear", billMonthYear, DbType.String);

                await connection.ExecuteAsync(InstallmentRepositoryDicQueries.DeleteAfterMonth, param, commandType: CommandType.Text);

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

        public async Task<Result<InstallmentDTO>> GetByCardAndMonth(int cardId, string billMonthYear)
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var queryResult = await connection.QueryAsync<InstallmentDTO>(
                    InstallmentRepositoryDicQueries.GetByCardAndMonth,
                    new { CardId = cardId, BillMonthYear = billMonthYear });

                return new Result<InstallmentDTO>(queryResult.ToList());
            }
            catch (PostgresException ex)
            {
                var result = new Result<InstallmentDTO>();
                result.AddNotification("DatabaseError", $"Erro PostgreSQL: {ex.Message}");
                return result;
            }
            catch (Exception ex)
            {
                var result = new Result<InstallmentDTO>();
                result.AddNotification("UnexpectedError", $"Erro inesperado: {ex.Message}");
                return result;
            }
        }

        public async Task<Result<InstallmentDTO>> GetByExpenseAndMonth(int expenseId, string billMonthYear)
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var queryResult = await connection.QueryAsync<InstallmentDTO>(
                    InstallmentRepositoryDicQueries.GetByExpenseAndMonth,
                    new { ExpenseId = expenseId, BillMonthYear = billMonthYear });

                return new Result<InstallmentDTO>(queryResult.ToList());
            }
            catch (PostgresException ex)
            {
                var result = new Result<InstallmentDTO>();
                result.AddNotification("DatabaseError", $"Erro PostgreSQL: {ex.Message}");
                return result;
            }
            catch (Exception ex)
            {
                var result = new Result<InstallmentDTO>();
                result.AddNotification("UnexpectedError", $"Erro inesperado: {ex.Message}");
                return result;
            }
        }

        public async Task<CommandResult> CheckInstallments(List<int> installmentIds)
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var param = new DynamicParameters();
                param.Add("@InstallmentIds", installmentIds);

                await connection.ExecuteAsync(InstallmentRepositoryDicQueries.ToggleIsChecked, param, commandType: CommandType.Text);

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