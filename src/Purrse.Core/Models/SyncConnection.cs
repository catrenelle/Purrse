using Purrse.Core.Enums;

namespace Purrse.Core.Models;

public class SyncConnection
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public SyncProvider Provider { get; set; }
    public string InstitutionName { get; set; } = string.Empty;
    public string? InstitutionId { get; set; }
    public string EncryptedAccessToken { get; set; } = string.Empty;
    public string? PlaidItemId { get; set; }
    public bool IsActive { get; set; } = true;
    public int SyncIntervalMinutes { get; set; } = 360;
    public DateTime? LastSyncAt { get; set; }
    public string? LastSyncError { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public ICollection<LinkedAccount> LinkedAccounts { get; set; } = new List<LinkedAccount>();
    public ICollection<SyncLog> SyncLogs { get; set; } = new List<SyncLog>();
}
