namespace Purrse.Core.Models;

public class Security
{
    public Guid Id { get; set; }
    public string Symbol { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? SecurityType { get; set; }

    public ICollection<InvestmentHolding> Holdings { get; set; } = new List<InvestmentHolding>();
    public ICollection<SecurityPrice> Prices { get; set; } = new List<SecurityPrice>();
}
