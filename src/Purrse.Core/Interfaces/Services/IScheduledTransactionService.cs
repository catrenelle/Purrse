using Purrse.Core.DTOs;

namespace Purrse.Core.Interfaces.Services;

public interface IScheduledTransactionService
{
    Task<List<ScheduledTransactionResponse>> GetAllAsync(Guid userId);
    Task<ScheduledTransactionResponse?> GetByIdAsync(Guid userId, Guid id);
    Task<ScheduledTransactionResponse> CreateAsync(Guid userId, CreateScheduledTransactionRequest request);
    Task<ScheduledTransactionResponse> UpdateAsync(Guid userId, Guid id, UpdateScheduledTransactionRequest request);
    Task DeleteAsync(Guid userId, Guid id);
    Task SkipAsync(Guid userId, Guid id);
    Task<TransactionResponse> PostNowAsync(Guid userId, Guid id);
    Task ProcessDueTransactionsAsync();
}
