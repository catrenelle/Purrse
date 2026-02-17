using Purrse.Core.Enums;

namespace Purrse.Core.DTOs;

// Provider credentials
public record SavePlaidCredentialsRequest(string ClientId, string Secret, string Environment);
public record PlaidCredentialsResponse(bool IsConfigured, string Environment);

// Plaid
public record CreatePlaidConnectionRequest(string PublicToken);
public record CreateLinkTokenResponse(string LinkToken, string Expiration);

// SimpleFIN
public record CreateSimpleFinConnectionRequest(string SetupToken);

// Connection management
public record SyncConnectionResponse(
    Guid Id,
    SyncProvider Provider,
    string InstitutionName,
    string? InstitutionId,
    bool IsActive,
    int SyncIntervalMinutes,
    DateTime? LastSyncAt,
    string? LastSyncError,
    DateTime CreatedAt,
    List<LinkedAccountResponse> LinkedAccounts);

public record LinkedAccountResponse(
    Guid Id,
    string ExternalAccountId,
    string ExternalAccountName,
    string? ExternalAccountType,
    string? ExternalAccountMask,
    decimal? LastKnownBalance,
    bool IsEnabled,
    Guid? AccountId,
    string? AccountName,
    DateTime? LastSyncAt);

public record UpdateConnectionRequest(bool IsActive, int SyncIntervalMinutes);

// Account linking
public record LinkAccountRequest(Guid LinkedAccountId, Guid? AccountId, bool AutoCreate);
public record UpdateLinkedAccountRequest(Guid? AccountId, bool IsEnabled);

public record DiscoveredAccountResponse(
    string ExternalAccountId,
    string Name,
    string? Type,
    string? Mask,
    decimal? Balance,
    string? Currency);

// Sync results
public record SyncResultResponse(
    int TotalAccounts,
    int AccountsSynced,
    int TransactionsFetched,
    int TransactionsImported,
    int TransactionsSkipped,
    List<SyncAccountResult> AccountResults);

public record SyncAccountResult(
    string ExternalAccountName,
    string? PurrseAccountName,
    int Fetched,
    int Imported,
    int Skipped,
    string? Error);

// Sync logs
public record SyncLogResponse(
    Guid Id,
    Guid ConnectionId,
    string InstitutionName,
    Guid? LinkedAccountId,
    string? LinkedAccountName,
    SyncStatus Status,
    int TransactionsFetched,
    int TransactionsImported,
    int TransactionsSkipped,
    string? ErrorMessage,
    DateTime StartedAt,
    DateTime? CompletedAt,
    TimeSpan? Duration);
