namespace Purrse.Core.Models;

public class TransactionSplit
{
    public Guid Id { get; set; }
    public Guid TransactionId { get; set; }
    public Guid? CategoryId { get; set; }
    public decimal Amount { get; set; }
    public string? Memo { get; set; }

    public Transaction Transaction { get; set; } = null!;
    public Category? Category { get; set; }
}
