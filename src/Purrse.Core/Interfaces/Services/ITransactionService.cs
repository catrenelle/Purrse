using Purrse.Core.DTOs;

namespace Purrse.Core.Interfaces.Services;

public interface ITransactionService
{
    Task<PagedResult<TransactionResponse>> GetByAccountAsync(Guid userId, Guid accountId, int page, int pageSize);
    Task<TransactionResponse?> GetByIdAsync(Guid userId, Guid transactionId);
    Task<TransactionResponse> CreateAsync(Guid userId, CreateTransactionRequest request);
    Task<TransactionResponse> UpdateAsync(Guid userId, Guid transactionId, UpdateTransactionRequest request);
    Task DeleteAsync(Guid userId, Guid transactionId);
    Task<PagedResult<TransactionResponse>> SearchAsync(Guid userId, TransactionSearchRequest request);
    Task<(TransactionResponse From, TransactionResponse To)> CreateTransferAsync(Guid userId, CreateTransferRequest request);
    Task VoidAsync(Guid userId, Guid transactionId);
}
