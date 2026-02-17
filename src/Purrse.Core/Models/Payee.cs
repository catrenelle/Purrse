namespace Purrse.Core.Models;

public class Payee
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid? DefaultCategoryId { get; set; }
    public bool IsActive { get; set; } = true;

    public User User { get; set; } = null!;
    public Category? DefaultCategory { get; set; }
    public ICollection<PayeeAlias> Aliases { get; set; } = new List<PayeeAlias>();
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
