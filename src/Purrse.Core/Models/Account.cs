using Purrse.Core.Enums;

namespace Purrse.Core.Models;

public class Account
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public AccountType Type { get; set; }
    public string? Institution { get; set; }
    public string? AccountNumber { get; set; }
    public decimal Balance { get; set; }
    public decimal? CreditLimit { get; set; }
    public decimal? InterestRate { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsClosed { get; set; }
    public string? Notes { get; set; }
    public int SortOrder { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public LoanDetail? LoanDetail { get; set; }
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    public ICollection<InvestmentHolding> InvestmentHoldings { get; set; } = new List<InvestmentHolding>();
    public ICollection<Reconciliation> Reconciliations { get; set; } = new List<Reconciliation>();
    public ICollection<LinkedAccount> LinkedAccounts { get; set; } = new List<LinkedAccount>();
}
