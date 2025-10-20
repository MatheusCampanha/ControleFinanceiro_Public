using System.Data;
using ControleFinanceiro.Domain.Categories;
using ControleFinanceiro.Domain.Categories.DTO;
using ControleFinanceiro.Domain.Categories.Interfaces.Repositories;
using ControleFinanceiro.Domain.Categories.Queries;
using ControleFinanceiro.Domain.Core.Commands;
using ControleFinanceiro.Domain.Core.Data;
using ControleFinanceiro.Domain.Core.Extensions;
using ControleFinanceiro.Domain.Core.Results;
using ControleFinanceiro.Infra.Data.Repositories.Queries;
using Dapper;
using Npgsql;

namespace ControleFinanceiro.Infra.Data.Repositories
{
    public class CategoryRepository(Settings settings) : ICategoryRepository
    {
        private readonly Settings _settings = settings;

        public async Task<Result<Category>> GetById(int id)
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var param = new DynamicParameters();
                param.Add("@Id", id, DbType.Int32);

                var result = await connection.QueryFirstOrDefaultAsync<Category>(
                    CategoryRepositoryDicQueries.GetById, param);

                return new Result<Category>(result);
            }
            catch (PostgresException ex)
            {
                var result = new Result<Category>();
                result.AddNotification("DatabaseError", $"Erro PostgreSQL: {ex.Message}");
                return result;
            }
            catch (Exception ex)
            {
                var result = new Result<Category>();
                result.AddNotification("UnexpectedError", $"Erro inesperado: {ex.Message}");
                return result;
            }
        }

        public async Task<Result<Category>> GetAll()
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);

                var queryResult = await connection.QueryAsync<Category>(
                    CategoryRepositoryDicQueries.GetAll, commandType: CommandType.Text);

                return new Result<Category>(queryResult.ToList());
            }
            catch (PostgresException ex)
            {
                var result = new Result<Category>();
                result.AddNotification("DatabaseError", $"Erro PostgreSQL: {ex.Message}");
                return result;
            }
            catch (Exception ex)
            {
                var result = new Result<Category>();
                result.AddNotification("UnexpectedError", $"Erro inesperado: {ex.Message}");
                return result;
            }
        }

        public async Task<Result<CategoryDTO>> GetAllResult()
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);

                var queryResult = await connection.QueryAsync<CategoryDTO>(
                    CategoryRepositoryDicQueries.GetAll, commandType: CommandType.Text);

                return new Result<CategoryDTO>(queryResult.ToList());
            }
            catch (PostgresException ex)
            {
                var result = new Result<CategoryDTO>();
                result.AddNotification("DatabaseError", $"Erro PostgreSQL: {ex.Message}");
                return result;
            }
            catch (Exception ex)
            {
                var result = new Result<CategoryDTO>();
                result.AddNotification("UnexpectedError", $"Erro inesperado: {ex.Message}");
                return result;
            }
        }

        public async Task<Result<CategoryDTO>> GetByIdResult(int id)
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var param = new DynamicParameters();
                param.Add("@Id", id, DbType.Int32);

                var result = await connection.QueryFirstOrDefaultAsync<CategoryDTO>(
                    CategoryRepositoryDicQueries.GetById, param);

                return new Result<CategoryDTO>(result);
            }
            catch (PostgresException ex)
            {
                var result = new Result<CategoryDTO>();
                result.AddNotification("DatabaseError", $"Erro PostgreSQL: {ex.Message}");
                return result;
            }
            catch (Exception ex)
            {
                var result = new Result<CategoryDTO>();
                result.AddNotification("UnexpectedError", $"Erro inesperado: {ex.Message}");
                return result;
            }
        }

        public async Task<Result<CategoryDTO>> GetByQueryResult(CategoryQuery query)
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var param = new DynamicParameters();
                param.Add("@Id", query.Id, DbType.Int32);
                param.Add("@Name", query.Name, DbType.String);
                param.Add("@IsActive", query.IsActive, DbType.Boolean);

                var queryResult = await connection.QueryAsync<CategoryDTO>(
                    CategoryRepositoryDicQueries.GetByQuery, param, commandType: CommandType.Text);

                return new Result<CategoryDTO>(
                    queryResult.OrderByDescending(c => c.IsActive)
                               .ThenByAccentInsensitive(c => c.Name)
                               .ToList());
            }
            catch (PostgresException ex)
            {
                var result = new Result<CategoryDTO>();
                result.AddNotification("DatabaseError", $"Erro PostgreSQL: {ex.Message}");
                return result;
            }
            catch (Exception ex)
            {
                var result = new Result<CategoryDTO>();
                result.AddNotification("UnexpectedError", $"Erro inesperado: {ex.Message}");
                return result;
            }
        }

        public async Task<Result<CategoryDTO>> Create(Category category)
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var param = new DynamicParameters();
                param.Add("@Name", category.Name);
                param.Add("@IsActive", category.IsActive);

                var id = await connection.QuerySingleAsync<int>(
                    CategoryRepositoryDicQueries.Create, param, commandType: CommandType.Text);

                return new Result<CategoryDTO>(new CategoryDTO
                {
                    Id = id,
                    Name = category.Name,
                    IsActive = category.IsActive
                });
            }
            catch (PostgresException ex)
            {
                var result = new Result<CategoryDTO>();
                result.AddNotification("DatabaseError", $"Erro PostgreSQL: {ex.Message}");
                return result;
            }
            catch (Exception ex)
            {
                var result = new Result<CategoryDTO>();
                result.AddNotification("UnexpectedError", $"Erro inesperado: {ex.Message}");
                return result;
            }
        }

        public async Task<Result<CategoryDTO>> Update(Category category)
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var param = new DynamicParameters();
                param.Add("@Id", category.Id);
                param.Add("@Name", category.Name);
                param.Add("@IsActive", category.IsActive);

                await connection.ExecuteAsync(CategoryRepositoryDicQueries.Update, param, commandType: CommandType.Text);

                return new Result<CategoryDTO>(new CategoryDTO
                {
                    Id = category.Id,
                    Name = category.Name,
                    IsActive = category.IsActive
                });
            }
            catch (PostgresException ex)
            {
                var result = new Result<CategoryDTO>();
                result.AddNotification("DatabaseError", $"Erro PostgreSQL: {ex.Message}");
                return result;
            }
            catch (Exception ex)
            {
                var result = new Result<CategoryDTO>();
                result.AddNotification("UnexpectedError", $"Erro inesperado: {ex.Message}");
                return result;
            }
        }

        public async Task<CommandResult> Delete(CategoryDTO entity)
        {
            try
            {
                await using var connection = new NpgsqlConnection(_settings.ConnectionStrings.DBApplication);
                var param = new { entity.Id };

                await connection.ExecuteAsync(CategoryRepositoryDicQueries.Delete, param, commandType: CommandType.Text);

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