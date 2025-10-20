using System.Data;
using ControleFinanceiro.Domain.Core.Commands;
using ControleFinanceiro.Domain.Core.Data;
using ControleFinanceiro.Domain.Core.Databases.Interfaces;
using ControleFinanceiro.Infra.Data.Repositories.Queries;
using Dapper;
using Npgsql;

namespace ControleFinanceiro.Infra.Data.Repositories
{
    public class DatabaseRepository(Settings settings) : IDatabaseRepository
    {
        private readonly Settings _settings = settings;

        public async Task<CommandResult> ApplySchemaMigration()
        {
            var result = new CommandResult();

            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);

                var tablesToDrop = new[]
                {
                "Installment",
                "Expense",
                "Category",
                "Card"
            };

                foreach (var table in tablesToDrop)
                {
                    var tableExists = await connection.QueryFirstAsync<int>(
                        @"SELECT COUNT(*)
                      FROM information_schema.tables
                      WHERE table_schema = 'public'
                      AND table_name = @tableName",
                        new { tableName = table.ToLower() });

                    if (tableExists > 0)
                    {
                        await connection.ExecuteAsync($"DROP TABLE IF EXISTS {table} CASCADE;");
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                result.AddNotification("MigrationError", $"Erro ao aplicar migração: {ex.Message}");
                return result;
            }
        }

        public async Task<CommandResult> CreateTables()
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                await connection.ExecuteAsync(DatabaseRepositoryDicQueries.CreateTable, commandType: CommandType.Text);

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

        public async Task<CommandResult> DeleteLocalData()
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                await connection.ExecuteAsync(DatabaseRepositoryDicQueries.DeleteLocalData, commandType: CommandType.Text);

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