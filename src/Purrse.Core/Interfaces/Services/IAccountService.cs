using Purrse.Core.DTOs;

namespace Purrse.Core.Interfaces.Services;

public interface IAccountService
{
    Task<List<AccountResponse>> GetAllAsync(Guid userId);
    Task<AccountResponse?> GetByIdAsync(Guid userId, Guid accountId);
    Task<AccountResponse> CreateAsync(Guid userId, CreateAccountRequest request);
    Task<AccountResponse> UpdateAsync(Guid userId, Guid accountId, UpdateAccountRequest request);
    Task DeleteAsync(Guid userId, Guid accountId);
    Task<List<BalanceHistoryEntry>> GetBalanceHistoryAsync(Guid userId, Guid accountId, DateTime startDate, DateTime endDate);
    Task RecalculateBalanceAsync(Guid userId, Guid accountId);
}
