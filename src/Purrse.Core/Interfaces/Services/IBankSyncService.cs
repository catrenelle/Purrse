using Purrse.Core.DTOs;

namespace Purrse.Core.Interfaces.Services;

public interface IBankSyncService
{
    // Connection CRUD
    Task<List<SyncConnectionResponse>> GetConnectionsAsync(Guid userId);
    Task<SyncConnectionResponse> GetConnectionAsync(Guid userId, Guid connectionId);
    Task<SyncConnectionResponse> UpdateConnectionAsync(Guid userId, Guid connectionId, UpdateConnectionRequest request);
    Task DeleteConnectionAsync(Guid userId, Guid connectionId);

    // Provider credentials
    Task<PlaidCredentialsResponse> GetPlaidCredentialsAsync(Guid userId);
    Task<PlaidCredentialsResponse> SavePlaidCredentialsAsync(Guid userId, SavePlaidCredentialsRequest request);

    // Plaid flow
    Task<CreateLinkTokenResponse> CreatePlaidLinkTokenAsync(Guid userId);
    Task<SyncConnectionResponse> CompletePlaidLinkAsync(Guid userId, CreatePlaidConnectionRequest request);

    // SimpleFIN flow
    Task<List<SyncConnectionResponse>> CreateSimpleFinConnectionAsync(Guid userId, CreateSimpleFinConnectionRequest request);

    // Account linking
    Task<List<DiscoveredAccountResponse>> DiscoverAccountsAsync(Guid userId, Guid connectionId);
    Task<LinkedAccountResponse> LinkAccountAsync(Guid userId, Guid connectionId, LinkAccountRequest request);
    Task<LinkedAccountResponse> UpdateLinkedAccountAsync(Guid userId, Guid linkedAccountId, UpdateLinkedAccountRequest request);

    // Sync
    Task<SyncResultResponse> SyncNowAsync(Guid userId, Guid connectionId);
    Task ResetSyncDatesAsync(Guid userId, Guid connectionId);
    Task<SyncResultResponse> SyncAllAsync(Guid userId);

    // Logs
    Task<List<SyncLogResponse>> GetSyncLogsAsync(Guid userId, Guid? connectionId = null, int limit = 50);
}
