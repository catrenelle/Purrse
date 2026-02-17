using Purrse.Core.DTOs;
using Purrse.Core.Models;

namespace Purrse.Core.Interfaces.Services;

public interface IPayeeService
{
    Task<List<PayeeResponse>> GetAllAsync(Guid userId);
    Task<PayeeResponse?> GetByIdAsync(Guid userId, Guid payeeId);
    Task<PayeeResponse> CreateAsync(Guid userId, CreatePayeeRequest request);
    Task<PayeeResponse> UpdateAsync(Guid userId, Guid payeeId, UpdatePayeeRequest request);
    Task DeleteAsync(Guid userId, Guid payeeId);
    Task AddAliasAsync(Guid userId, Guid payeeId, string alias);
    Task RemoveAliasAsync(Guid userId, Guid payeeId, Guid aliasId);
    Task<Payee?> MatchPayeeAsync(Guid userId, string importedName);
}
