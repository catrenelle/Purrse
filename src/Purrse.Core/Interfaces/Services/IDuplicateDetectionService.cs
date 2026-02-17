using Purrse.Core.DTOs;
using Purrse.Core.Models;

namespace Purrse.Core.Interfaces.Services;

public interface IDuplicateDetectionService
{
    Task<DuplicateMatch?> FindDuplicateAsync(Guid accountId, DateTime date, decimal amount, string? payeeName, string? fitId, string? checkNumber);
    double CalculateConfidence(Transaction existing, DateTime date, decimal amount, string? payeeName, string? fitId, string? checkNumber);
}
