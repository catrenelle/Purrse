using System.Text.Json.Serialization;

namespace Purrse.Plugins.BankSync.Models;

public class SimpleFinAccountSet
{
    [JsonPropertyName("errors")]
    public List<string> Errors { get; set; } = new();

    [JsonPropertyName("accounts")]
    public List<SimpleFinAccount> Accounts { get; set; } = new();
}

public class SimpleFinAccount
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("currency")]
    public string Currency { get; set; } = "USD";

    [JsonPropertyName("balance")]
    public string Balance { get; set; } = "0";

    [JsonPropertyName("available-balance")]
    public string? AvailableBalance { get; set; }

    [JsonPropertyName("balance-date")]
    public long? BalanceDate { get; set; }

    [JsonPropertyName("transactions")]
    public List<SimpleFinTransaction> Transactions { get; set; } = new();

    [JsonPropertyName("org")]
    public SimpleFinOrg? Org { get; set; }
}

public class SimpleFinTransaction
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("posted")]
    public long Posted { get; set; }

    [JsonPropertyName("amount")]
    public string Amount { get; set; } = "0";

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("payee")]
    public string? Payee { get; set; }

    [JsonPropertyName("memo")]
    public string? Memo { get; set; }

    [JsonPropertyName("transacted_at")]
    public long? TransactedAt { get; set; }

    [JsonPropertyName("pending")]
    public bool Pending { get; set; }
}

public class SimpleFinOrg
{
    [JsonPropertyName("domain")]
    public string? Domain { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("sfin-url")]
    public string? SfinUrl { get; set; }
}
