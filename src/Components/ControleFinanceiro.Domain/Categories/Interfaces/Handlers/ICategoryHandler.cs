using ControleFinanceiro.Domain.Categories.Commands;
using ControleFinanceiro.Domain.Categories.DTO;
using ControleFinanceiro.Domain.Core.Commands;
using ControleFinanceiro.Domain.Core.Results;

namespace ControleFinanceiro.Domain.Categories.Interfaces.Handlers
{
    public interface ICategoryHandler
    {
        Task<Result<CategoryDTO>> Handle();

        Task<Result<CategoryDTO>> Handle(string name);

        Task<Result<CategoryDTO>> Handle(ICollection<CategoryDTO> categories);

        Task<CommandResult> Handle(UpdateCategoryCommand command);

        Task<CommandResult> DeleteRange(List<int> catsToDelete);
    }
}