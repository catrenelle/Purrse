namespace Purrse.Plugins.Abstractions.Models;

public class SyncLoanData
{
    public string ExternalAccountId { get; set; } = string.Empty;
    public decimal? InterestRate { get; set; }
    public decimal? OriginalBalance { get; set; }
    public DateTime? OriginationDate { get; set; }
    public DateTime? MaturityDate { get; set; }
    public int? TermMonths { get; set; }
    public decimal? MonthlyPayment { get; set; }
    public decimal? EscrowBalance { get; set; }
    public string? LoanType { get; set; }
}
