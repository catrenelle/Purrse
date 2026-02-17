namespace Purrse.Core.Models;

public class AmortizationEntry
{
    public Guid Id { get; set; }
    public Guid LoanDetailId { get; set; }
    public int PaymentNumber { get; set; }
    public DateTime PaymentDate { get; set; }
    public decimal PaymentAmount { get; set; }
    public decimal PrincipalAmount { get; set; }
    public decimal InterestAmount { get; set; }
    public decimal? EscrowAmount { get; set; }
    public decimal RemainingBalance { get; set; }

    public LoanDetail LoanDetail { get; set; } = null!;
}
