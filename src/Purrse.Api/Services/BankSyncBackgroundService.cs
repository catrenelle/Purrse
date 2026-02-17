using Microsoft.EntityFrameworkCore;
using Purrse.Core.Interfaces.Services;
using Purrse.Data;

namespace Purrse.Api.Services;

public class BankSyncBackgroundService : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly ILogger<BankSyncBackgroundService> _logger;
    private readonly TimeSpan _checkInterval;

    public BankSyncBackgroundService(IServiceProvider services, IConfiguration configuration, ILogger<BankSyncBackgroundService> logger)
    {
        _services = services;
        _logger = logger;

        var minutes = configuration.GetValue("BankSync:BackgroundCheckIntervalMinutes", 15);
        _checkInterval = TimeSpan.FromMinutes(minutes);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Bank sync background service started with {Interval} min interval", _checkInterval.TotalMinutes);

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(_checkInterval, stoppingToken);

            try
            {
                await ProcessDueSyncs(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in bank sync background service");
            }
        }
    }

    private async Task ProcessDueSyncs(CancellationToken stoppingToken)
    {
        using var scope = _services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PurrseDbContext>();
        var bankSyncService = scope.ServiceProvider.GetRequiredService<IBankSyncService>();

        var now = DateTime.UtcNow;
        var dueConnections = await db.SyncConnections
            .Where(c => c.IsActive)
            .Where(c => c.LastSyncAt == null || c.LastSyncAt.Value.AddMinutes(c.SyncIntervalMinutes) < now)
            .Select(c => new { c.Id, c.UserId, c.InstitutionName })
            .ToListAsync(stoppingToken);

        _logger.LogInformation("Found {Count} connections due for sync", dueConnections.Count);

        foreach (var conn in dueConnections)
        {
            if (stoppingToken.IsCancellationRequested) break;

            try
            {
                _logger.LogInformation("Auto-syncing connection {Id} ({Name})", conn.Id, conn.InstitutionName);
                await bankSyncService.SyncNowAsync(conn.UserId, conn.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to auto-sync connection {Id} ({Name})", conn.Id, conn.InstitutionName);
            }
        }
    }
}
