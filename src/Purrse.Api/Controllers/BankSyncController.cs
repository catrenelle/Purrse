using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Purrse.Core.DTOs;
using Purrse.Core.Interfaces.Services;
using System.Security.Claims;

namespace Purrse.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/bank-sync")]
public class BankSyncController : ControllerBase
{
    private readonly IBankSyncService _bankSyncService;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<BankSyncController> _logger;
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public BankSyncController(IBankSyncService bankSyncService, IServiceScopeFactory scopeFactory, ILogger<BankSyncController> logger)
    {
        _bankSyncService = bankSyncService;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    [HttpGet("connections")]
    public async Task<ActionResult<List<SyncConnectionResponse>>> GetConnections()
        => Ok(await _bankSyncService.GetConnectionsAsync(UserId));

    [HttpGet("connections/{id}")]
    public async Task<ActionResult<SyncConnectionResponse>> GetConnection(Guid id)
        => Ok(await _bankSyncService.GetConnectionAsync(UserId, id));

    [HttpPut("connections/{id}")]
    public async Task<ActionResult<SyncConnectionResponse>> UpdateConnection(Guid id, UpdateConnectionRequest request)
        => Ok(await _bankSyncService.UpdateConnectionAsync(UserId, id, request));

    [HttpDelete("connections/{id}")]
    public async Task<IActionResult> DeleteConnection(Guid id)
    {
        await _bankSyncService.DeleteConnectionAsync(UserId, id);
        return NoContent();
    }

    [HttpGet("plaid/credentials")]
    public async Task<ActionResult<PlaidCredentialsResponse>> GetPlaidCredentials()
        => Ok(await _bankSyncService.GetPlaidCredentialsAsync(UserId));

    [HttpPost("plaid/credentials")]
    public async Task<ActionResult<PlaidCredentialsResponse>> SavePlaidCredentials(SavePlaidCredentialsRequest request)
        => Ok(await _bankSyncService.SavePlaidCredentialsAsync(UserId, request));

    [HttpPost("plaid/create-link-token")]
    public async Task<ActionResult<CreateLinkTokenResponse>> CreatePlaidLinkToken()
        => Ok(await _bankSyncService.CreatePlaidLinkTokenAsync(UserId));

    [HttpPost("plaid/complete-link")]
    public async Task<ActionResult<SyncConnectionResponse>> CompletePlaidLink(CreatePlaidConnectionRequest request)
        => Ok(await _bankSyncService.CompletePlaidLinkAsync(UserId, request));

    [HttpPost("simplefin/connect")]
    public async Task<ActionResult<List<SyncConnectionResponse>>> ConnectSimpleFin(CreateSimpleFinConnectionRequest request)
        => Ok(await _bankSyncService.CreateSimpleFinConnectionAsync(UserId, request));

    [HttpGet("connections/{id}/discover-accounts")]
    public async Task<ActionResult<List<DiscoveredAccountResponse>>> DiscoverAccounts(Guid id)
        => Ok(await _bankSyncService.DiscoverAccountsAsync(UserId, id));

    [HttpPost("connections/{id}/link-account")]
    public async Task<ActionResult<LinkedAccountResponse>> LinkAccount(Guid id, LinkAccountRequest request)
        => Ok(await _bankSyncService.LinkAccountAsync(UserId, id, request));

    [HttpPut("linked-accounts/{id}")]
    public async Task<ActionResult<LinkedAccountResponse>> UpdateLinkedAccount(Guid id, UpdateLinkedAccountRequest request)
        => Ok(await _bankSyncService.UpdateLinkedAccountAsync(UserId, id, request));

    [HttpPost("connections/{id}/reset-sync")]
    public async Task<IActionResult> ResetSync(Guid id)
    {
        await _bankSyncService.ResetSyncDatesAsync(UserId, id);
        return NoContent();
    }

    [HttpPost("connections/{id}/sync-now")]
    public IActionResult SyncNow(Guid id)
    {
        var userId = UserId;
        _ = Task.Run(async () =>
        {
            using var scope = _scopeFactory.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IBankSyncService>();
            try { await service.SyncNowAsync(userId, id); }
            catch (Exception ex) { _logger.LogError(ex, "Background sync failed for connection {Id}", id); }
        });
        return Accepted();
    }

    [HttpPost("sync-all")]
    public IActionResult SyncAll()
    {
        var userId = UserId;
        _ = Task.Run(async () =>
        {
            using var scope = _scopeFactory.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IBankSyncService>();
            try { await service.SyncAllAsync(userId); }
            catch (Exception ex) { _logger.LogError(ex, "Background sync-all failed for user {UserId}", userId); }
        });
        return Accepted();
    }

    [HttpGet("sync-logs")]
    public async Task<ActionResult<List<SyncLogResponse>>> GetSyncLogs([FromQuery] Guid? connectionId, [FromQuery] int limit = 50)
        => Ok(await _bankSyncService.GetSyncLogsAsync(UserId, connectionId, limit));
}
