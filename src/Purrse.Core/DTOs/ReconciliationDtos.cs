namespace Purrse.Core.DTOs;

public record StartReconciliationRequest(DateTime StatementDate, decimal StatementBalance);

public record ReconciliationResponse(
    Guid Id,
    Guid AccountId,
    DateTime StatementDate,
    decimal StatementBalance,
    decimal ClearedBalance,
    decimal Difference,
    bool IsCompleted,
    List<TransactionResponse> UnclearedTransactions
);
