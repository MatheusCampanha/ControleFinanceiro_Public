using ControleFinanceiro.Domain.Categories.Commands;
using ControleFinanceiro.Domain.Categories.DTO;
using ControleFinanceiro.Domain.Categories.Interfaces.Handlers;
using ControleFinanceiro.Domain.Categories.Interfaces.Repositories;
using ControleFinanceiro.Domain.Categories.Queries;
using ControleFinanceiro.Domain.Core.Commands;
using ControleFinanceiro.Domain.Core.Results;

namespace ControleFinanceiro.Domain.Categories.Handlers
{
    public class CategoryHandler(ICategoryRepository categoryRepository) : ICategoryHandler
    {
        private readonly ICategoryRepository _categoryRepository = categoryRepository;

        public async Task<CommandResult> DeleteRange(List<int> catsToDelete)
        {
            var result = new CommandResult();

            if (catsToDelete == null || catsToDelete.Count == 0)
                return result;

            foreach (var card in catsToDelete)
            {
                var getResult = await _categoryRepository.GetByIdResult(card);
                if (getResult.Invalid)
                {
                    result.AddNotifications(getResult);
                    continue;
                }

                var entity = getResult.QueryResult?.Itens?.FirstOrDefault();
                if (entity != null)
                {
                    var deleteResult = await _categoryRepository.Delete(entity);
                    if (deleteResult.Invalid)
                        result.AddNotifications(deleteResult);
                }
            }

            return result;
        }

        public async Task<Result<CategoryDTO>> Handle()
        {
            return await _categoryRepository.GetAllResult();
        }

        public async Task<Result<CategoryDTO>> Handle(string name)
        {
            var errorResult = new Result<CategoryDTO>();

            var uniqueResult = await _categoryRepository.GetByQueryResult(new CategoryQuery { Name = name });
            if (uniqueResult.Invalid)
            {
                errorResult.AddNotifications(uniqueResult);
                return errorResult;
            }

            var unique = uniqueResult.QueryResult?.Itens?.FirstOrDefault();
            if (unique is not null)
            {
                if (!unique.IsActive)
                    errorResult.AddNotification("Nome", "Categoria já existe e está inativa");
                else
                    errorResult.AddNotification("Nome", "Categoria já existe");

                return errorResult;
            }

            var category = new Category(name, isActive: true);
            if (category.Invalid)
            {
                errorResult.AddNotifications(category);
                return errorResult;
            }

            return await _categoryRepository.Create(category);
        }

        public async Task<Result<CategoryDTO>> Handle(ICollection<CategoryDTO> importedCategories)
        {
            var errorResult = new Result<CategoryDTO>();

            try
            {
                var existingCategoryResult = await _categoryRepository.GetAll();
                if (existingCategoryResult.Invalid)
                {
                    errorResult.AddNotifications(existingCategoryResult);
                    return errorResult;
                }

                var existingCategory = existingCategoryResult.QueryResult.Itens.ToList();
                var categoryList = new List<CategoryDTO>();
                var categoryMap = new Dictionary<int, int>();

                foreach (var importedCategory in importedCategories)
                {
                    var newCategory = new Category(importedCategory.Name, importedCategory.IsActive);

                    var createResult = await _categoryRepository.Create(newCategory);
                    if (createResult.Invalid)
                    {
                        errorResult.AddNotifications(createResult);
                        return errorResult;
                    }

                    var created = createResult.QueryResult.Itens.First();
                    categoryMap[importedCategory.Id] = created.Id;
                    categoryList.Add(created);
                }

                var result = new Result<CategoryDTO>(categoryList);
                result.SetMetadata("CategoryMap", categoryMap);

                return result;
            }
            catch (Exception ex)
            {
                errorResult.AddNotification("Erro ao sincrozinar categorias", ex.Message);
                return errorResult;
            }
        }

        public async Task<CommandResult> Handle(UpdateCategoryCommand command)
        {
            var result = new CommandResult();

            var categoryResult = await _categoryRepository.GetById(command.Id);
            var category = categoryResult.QueryResult?.Itens?.FirstOrDefault();
            if (category is null)
            {
                result.AddNotifications(categoryResult);
                return result;
            }

            var uniqueResult = await _categoryRepository.GetByQueryResult(new CategoryQuery { Name = command.Name });
            if (uniqueResult.Invalid)
            {
                result.AddNotifications(uniqueResult);
                return result;
            }

            var unique = uniqueResult.QueryResult?.Itens?.FirstOrDefault();
            if (unique is not null && unique.Id != command.Id)
            {
                if (!unique.IsActive)
                    result.AddNotification("Nome", "Categoria já existe e está inativa");
                else
                    result.AddNotification("Nome", "Categoria já existe");

                return result;
            }

            category.SetName(command.Name);
            category.SetIsActive(command.IsActive);

            if (category.Invalid)
            {
                result.AddNotifications(category);
                return result;
            }

            await _categoryRepository.Update(category);

            return result;
        }
    }
}