namespace Purrse.Core.Models;

public class LoanDetail
{
    public Guid Id { get; set; }
    public Guid AccountId { get; set; }
    public decimal OriginalBalance { get; set; }
    public decimal InterestRate { get; set; }
    public int TermMonths { get; set; }
    public decimal MonthlyPayment { get; set; }
    public DateTime OriginationDate { get; set; }
    public DateTime MaturityDate { get; set; }
    public decimal? EscrowAmount { get; set; }
    public decimal? ExtraPayment { get; set; }

    public Account Account { get; set; } = null!;
    public ICollection<AmortizationEntry> AmortizationEntries { get; set; } = new List<AmortizationEntry>();
}
