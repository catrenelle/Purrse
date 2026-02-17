namespace Purrse.Core.DTOs;

public record DashboardResponse(
    decimal NetWorth,
    decimal TotalAssets,
    decimal TotalLiabilities,
    List<AccountSummaryResponse> Accounts,
    List<TransactionResponse> RecentTransactions,
    SpendingSummary SpendingSummary,
    List<UpcomingBill> UpcomingBills
);

public record SpendingSummary(
    decimal ThisMonth,
    decimal LastMonth,
    decimal ChangePercent,
    List<CategorySpending> TopCategories
);

public record UpcomingBill(
    Guid Id,
    string PayeeName,
    decimal Amount,
    DateTime DueDate,
    string AccountName,
    bool AutoPost
);
