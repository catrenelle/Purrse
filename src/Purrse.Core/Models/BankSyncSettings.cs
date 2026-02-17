namespace Purrse.Core.Models;

public class BankSyncSettings
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string? EncryptedPlaidClientId { get; set; }
    public string? EncryptedPlaidSecret { get; set; }
    public string PlaidEnvironment { get; set; } = "sandbox";
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
}
