using Purrse.Core.DTOs;

namespace Purrse.Core.Interfaces.Services;

public interface ILoanService
{
    Task<LoanDetailResponse?> GetLoanDetailAsync(Guid userId, Guid accountId);
    Task<LoanDetailResponse> CreateLoanDetailAsync(Guid userId, Guid accountId, CreateLoanDetailRequest request);
    Task<LoanDetailResponse> UpdateLoanDetailAsync(Guid userId, Guid accountId, CreateLoanDetailRequest request);
    Task<List<AmortizationEntryResponse>> GetAmortizationScheduleAsync(Guid userId, Guid accountId);
    Task<PayoffScenarioResponse> CalculatePayoffScenarioAsync(Guid userId, Guid accountId, PayoffScenarioRequest request);
    Task<LoanDefaultsResponse> GetLoanDefaultsAsync(Guid userId, Guid accountId);
}
