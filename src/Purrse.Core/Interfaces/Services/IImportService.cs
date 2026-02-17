using Purrse.Core.DTOs;

namespace Purrse.Core.Interfaces.Services;

public interface IImportService
{
    Task<ImportUploadResponse> UploadAsync(Guid userId, Guid accountId, string fileName, Stream fileStream);
    Task<ImportBatchResponse> ConfirmBatchAsync(Guid userId, Guid batchId);
    Task<ImportBatchResponse> ResolveDuplicatesAsync(Guid userId, Guid batchId, ResolveDuplicatesRequest request);
    Task<List<ImportBatchResponse>> GetBatchesAsync(Guid userId);
}

public record ImportBatchResponse(
    Guid Id,
    Guid AccountId,
    string AccountName,
    string FileName,
    string FileType,
    int TotalCount,
    int ImportedCount,
    int DuplicateCount,
    int SkippedCount,
    int MergedCount,
    string Status,
    DateTime ImportedAt
);
