using ControleFinanceiro.Domain.Categories.DTO;
using ControleFinanceiro.Domain.Categories.Queries;
using ControleFinanceiro.Domain.Core.Commands;
using ControleFinanceiro.Domain.Core.Results;

namespace ControleFinanceiro.Domain.Categories.Interfaces.Repositories
{
    public interface ICategoryRepository
    {
        Task<Result<Category>> GetById(int id);

        Task<Result<Category>> GetAll();

        Task<Result<CategoryDTO>> GetAllResult();

        Task<Result<CategoryDTO>> GetByIdResult(int id);

        Task<Result<CategoryDTO>> GetByQueryResult(CategoryQuery query);

        Task<Result<CategoryDTO>> Create(Category category);

        Task<Result<CategoryDTO>> Update(Category category);

        Task<CommandResult> Delete(CategoryDTO entity);
    }
}