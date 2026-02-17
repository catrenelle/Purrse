using Purrse.Core.Enums;

namespace Purrse.Core.DTOs;

public record CreateAccountRequest(
    string Name,
    AccountType Type,
    string? Institution,
    string? AccountNumber,
    decimal Balance,
    decimal? CreditLimit,
    decimal? InterestRate,
    string? Notes
);

public record UpdateAccountRequest(
    string Name,
    AccountType Type,
    string? Institution,
    string? AccountNumber,
    decimal? CreditLimit,
    decimal? InterestRate,
    string? Notes,
    bool IsActive,
    int SortOrder
);

public record AccountResponse(
    Guid Id,
    string Name,
    AccountType Type,
    string? Institution,
    string? AccountNumber,
    decimal Balance,
    decimal? CreditLimit,
    decimal? InterestRate,
    bool IsActive,
    bool IsClosed,
    string? Notes,
    int SortOrder,
    DateTime CreatedAt,
    bool HasLoanDetail
);

public record AccountSummaryResponse(
    Guid Id,
    string Name,
    AccountType Type,
    string? Institution,
    decimal Balance,
    decimal? CreditLimit
);

public record BalanceHistoryEntry(DateTime Date, decimal Balance);
