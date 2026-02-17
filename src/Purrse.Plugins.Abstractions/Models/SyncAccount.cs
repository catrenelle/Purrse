namespace Purrse.Plugins.Abstractions.Models;

public class SyncAccount
{
    public string ExternalId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Institution { get; set; }
    public string? AccountType { get; set; }
    public decimal? Balance { get; set; }
    public string? Currency { get; set; }
}
