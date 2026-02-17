using Purrse.Core.DTOs;

namespace Purrse.Core.Interfaces.Services;

public interface IBudgetService
{
    Task<BudgetResponse?> GetByMonthAsync(Guid userId, int year, int month);
    Task<BudgetResponse> CreateAsync(Guid userId, CreateBudgetRequest request);
    Task<BudgetResponse> UpdateAsync(Guid userId, Guid budgetId, UpdateBudgetRequest request);
    Task DeleteAsync(Guid userId, Guid budgetId);
    Task<List<BudgetItemResponse>> GetActualsAsync(Guid userId, Guid budgetId);
}
