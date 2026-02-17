namespace Purrse.Plugins.Abstractions.Models;

public class ParsedTransaction
{
    public DateTime Date { get; set; }
    public decimal Amount { get; set; }
    public string? PayeeName { get; set; }
    public string? Memo { get; set; }
    public string? ReferenceNumber { get; set; }
    public string? CheckNumber { get; set; }
    public string? FitId { get; set; }
    public string? TransactionType { get; set; }
}
