using ControleFinanceiro.Domain.Core.Commands;
using ControleFinanceiro.Domain.Core.Results;
using ControleFinanceiro.Domain.Installments.Commands;
using ControleFinanceiro.Domain.Installments.DTO;

namespace ControleFinanceiro.Domain.Installments.Interfaces.Handlers
{
    public interface IInstallmentHandler
    {
        Task<Result<InstallmentDTO>> Handle();

        Task<CommandResult> Handle(GenerateInstallmentsCommand command);

        Task<Result<InstallmentDTO>> Handle(CreateInstallmentCommand command);

        Task<CommandResult> Handle(List<InstallmentDTO> installments);

        Task<CommandResult> Handle(UpdateInstallmentCommand command);

        Task<CommandResult> Handle(int expenseId);

        Task<CommandResult> Handle(EnsureRecurringInstallmentsCommand command);

        Task<CommandResult> Handle(TogglePaymentCommand command);

        Task<CommandResult> DeleteRange(List<int> instToDelete);

        Task<CommandResult> DeleteRangeAfterMonth(int expenseId, DateTime endDate);

        Task<Result<InstallmentDTO>> GetByCardAndMonth(int cardId, string billMonthYear);

        Task<Result<InstallmentDTO>> GetByExpenseAndMonth(int expenseId, string billMonthYear);
    }
}