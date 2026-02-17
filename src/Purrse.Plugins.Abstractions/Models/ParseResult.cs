namespace Purrse.Plugins.Abstractions.Models;

public class ParseResult
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public List<ParsedTransaction> Transactions { get; set; } = new();
    public string? AccountIdentifier { get; set; }
    public string? InstitutionName { get; set; }
    public DateTime? StatementStartDate { get; set; }
    public DateTime? StatementEndDate { get; set; }
    public decimal? LedgerBalance { get; set; }
    public decimal? AvailableBalance { get; set; }
}
