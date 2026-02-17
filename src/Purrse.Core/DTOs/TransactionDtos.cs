using Purrse.Core.Enums;

namespace Purrse.Core.DTOs;

public record CreateTransactionRequest(
    Guid AccountId,
    DateTime Date,
    decimal Amount,
    string? PayeeName,
    Guid? PayeeId,
    Guid? CategoryId,
    string? Memo,
    string? ReferenceNumber,
    string? CheckNumber,
    TransactionType Type,
    List<SplitRequest>? Splits
);

public record UpdateTransactionRequest(
    DateTime Date,
    decimal Amount,
    string? PayeeName,
    Guid? PayeeId,
    Guid? CategoryId,
    string? Memo,
    string? ReferenceNumber,
    string? CheckNumber,
    TransactionType Type,
    TransactionStatus Status,
    List<SplitRequest>? Splits
);

public record SplitRequest(Guid? CategoryId, decimal Amount, string? Memo);

public record TransactionResponse(
    Guid Id,
    Guid AccountId,
    string? AccountName,
    DateTime Date,
    decimal Amount,
    Guid? PayeeId,
    string? PayeeName,
    Guid? CategoryId,
    string? CategoryName,
    string? Memo,
    string? ReferenceNumber,
    string? CheckNumber,
    TransactionType Type,
    TransactionStatus Status,
    bool IsVoid,
    Guid? TransferTransactionId,
    Guid? ImportBatchId,
    List<SplitResponse>? Splits,
    DateTime CreatedAt
);

public record SplitResponse(Guid Id, Guid? CategoryId, string? CategoryName, decimal Amount, string? Memo);

public record CreateTransferRequest(
    Guid FromAccountId,
    Guid ToAccountId,
    DateTime Date,
    decimal Amount,
    string? Memo
);

public record TransactionSearchRequest(
    Guid? AccountId,
    DateTime? StartDate,
    DateTime? EndDate,
    decimal? MinAmount,
    decimal? MaxAmount,
    string? PayeeName,
    Guid? CategoryId,
    TransactionStatus? Status,
    string? SearchText,
    int Page = 1,
    int PageSize = 50
);

public record PagedResult<T>(List<T> Items, int TotalCount, int Page, int PageSize, int TotalPages);
