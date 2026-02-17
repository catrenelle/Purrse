namespace Purrse.Core.Models;

public class BudgetItem
{
    public Guid Id { get; set; }
    public Guid BudgetId { get; set; }
    public Guid CategoryId { get; set; }
    public decimal BudgetedAmount { get; set; }

    public Budget Budget { get; set; } = null!;
    public Category Category { get; set; } = null!;
}
