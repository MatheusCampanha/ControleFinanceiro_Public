using ControleFinanceiro.Domain.Core.Commands;
using ControleFinanceiro.Domain.Core.Results;
using ControleFinanceiro.Domain.Installments.Commands;
using ControleFinanceiro.Domain.Installments.DTO;
using ControleFinanceiro.Domain.Installments.Queries;
using ControleFinanceiro.Domain.Overviews.DTO;

namespace ControleFinanceiro.Domain.Installments.Interfaces.Repositories
{
    public interface IInstallmentRepository
    {
        Task<Result<Installment>> GetById(int id);

        Task<Result<EditInstallmentDTO>> GetByIdResult(int id);

        Task<Result<Installment>> GetAll();

        Task<Result<InstallmentDTO>> GetAllResult();

        Task<Result<InstallmentDTO>> GetByQueryResult(GetInstallmentQuery query);

        Task<Result<InstallmentListDTO>> GetForListResult(GetInstallmentListQuery query);

        Task<Result<OverviewMonthlyDTO>> GetByTargetMonthYearResult(string targetMonthYear);

        Task<Result<OverviewCategoryDTO>> GetGroupedByCategoryResult(string startDate, string endDate, int? cardId);

        Task<Result<InstallmentDTO>> Create(Installment installment);

        Task<CommandResult> Update(Installment installment);

        Task<CommandResult> DeleteUnpaidByExpenseId(int expenseId);

        Task<CommandResult> Delete(int installmentId);

        Task<CommandResult> TogglePayment(TogglePaymentCommand command);

        Task<CommandResult> Delete(InstallmentDTO entity);

        Task<CommandResult> DeleteAfterMonth(int expenseId, string billMonthYear);

        Task<CommandResult> CheckInstallments(List<int> installmentIds);

        Task<Result<InstallmentDTO>> GetByCardAndMonth(int cardId, string billMonthYear);

        Task<Result<InstallmentDTO>> GetByExpenseAndMonth(int expenseId, string billMonthYear);
    }
}