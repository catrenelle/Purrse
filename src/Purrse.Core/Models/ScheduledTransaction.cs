using Purrse.Core.Enums;

namespace Purrse.Core.Models;

public class ScheduledTransaction
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid AccountId { get; set; }
    public decimal Amount { get; set; }
    public string? PayeeName { get; set; }
    public Guid? PayeeId { get; set; }
    public Guid? CategoryId { get; set; }
    public string? Memo { get; set; }
    public TransactionType Type { get; set; }
    public Frequency Frequency { get; set; }
    public DateTime NextDueDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool AutoPost { get; set; }
    public int ReminderDaysBefore { get; set; } = 3;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public Account Account { get; set; } = null!;
    public Payee? Payee { get; set; }
    public Category? Category { get; set; }
}
