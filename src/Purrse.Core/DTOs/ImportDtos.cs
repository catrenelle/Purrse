using Purrse.Core.Enums;

namespace Purrse.Core.DTOs;

public record ImportUploadResponse(
    Guid BatchId,
    int TotalTransactions,
    int NewTransactions,
    int PossibleDuplicates,
    List<ImportedTransactionPreview> Previews
);

public record ImportedTransactionPreview(
    int Index,
    DateTime Date,
    decimal Amount,
    string? PayeeName,
    string? Memo,
    string? FitId,
    DuplicateMatch? DuplicateMatch
);

public record DuplicateMatch(
    Guid ExistingTransactionId,
    double Confidence,
    string MatchReason
);

public record ResolveDuplicatesRequest(List<DuplicateResolution> Resolutions);

public record DuplicateResolution(int Index, DuplicateAction Action);

public enum DuplicateAction
{
    Import,
    Skip,
    Merge
}
