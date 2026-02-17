namespace Purrse.Core.Models;

public class LinkedAccount
{
    public Guid Id { get; set; }
    public Guid SyncConnectionId { get; set; }
    public Guid? AccountId { get; set; }
    public string ExternalAccountId { get; set; } = string.Empty;
    public string ExternalAccountName { get; set; } = string.Empty;
    public string? ExternalAccountType { get; set; }
    public string? ExternalAccountMask { get; set; }
    public decimal? LastKnownBalance { get; set; }
    public bool IsEnabled { get; set; } = true;
    public DateTime? LastSyncAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public SyncConnection SyncConnection { get; set; } = null!;
    public Account? Account { get; set; }
}
