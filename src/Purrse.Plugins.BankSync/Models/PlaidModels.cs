namespace Purrse.Plugins.BankSync.Models;

public class PlaidConfig
{
    public string ClientId { get; set; } = string.Empty;
    public string Secret { get; set; } = string.Empty;
    public string Environment { get; set; } = "sandbox";
}

public class PlaidLinkTokenResult
{
    public string LinkToken { get; set; } = string.Empty;
    public string Expiration { get; set; } = string.Empty;
}

public class PlaidExchangeResult
{
    public string AccessToken { get; set; } = string.Empty;
    public string ItemId { get; set; } = string.Empty;
    public string? InstitutionId { get; set; }
    public string? InstitutionName { get; set; }
}
