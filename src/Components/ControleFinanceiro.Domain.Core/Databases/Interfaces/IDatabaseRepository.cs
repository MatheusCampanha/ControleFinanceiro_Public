using ControleFinanceiro.Domain.Core.Commands;

namespace ControleFinanceiro.Domain.Core.Databases.Interfaces
{
    public interface IDatabaseRepository
    {
        Task<CommandResult> CreateTables();

        Task<CommandResult> ApplySchemaMigration();

        Task<CommandResult> DeleteLocalData();
    }
}