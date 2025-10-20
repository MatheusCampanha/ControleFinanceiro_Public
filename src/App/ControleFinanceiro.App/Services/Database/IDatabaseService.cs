using ControleFinanceiro.App.Models;
using ControleFinanceiro.Domain.Core.Commands;
using ControleFinanceiro.Domain.Core.Results;

namespace ControleFinanceiro.App.Services.Database
{
    public interface IDatabaseService
    {
        Task<Result<BackupJsonDTO>> ExportJson();

        Task<CommandResult> MergeData(BackupJsonDTO imported);

        Task<CommandResult> CreateTables();

        Task<CommandResult> ApplySchemaMigration();
    }
}