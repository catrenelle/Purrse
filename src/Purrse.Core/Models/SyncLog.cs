using Purrse.Core.Enums;

namespace Purrse.Core.Models;

public class SyncLog
{
    public Guid Id { get; set; }
    public Guid SyncConnectionId { get; set; }
    public Guid? LinkedAccountId { get; set; }
    public SyncStatus Status { get; set; }
    public int TransactionsFetched { get; set; }
    public int TransactionsImported { get; set; }
    public int TransactionsSkipped { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public TimeSpan? Duration { get; set; }

    public SyncConnection SyncConnection { get; set; } = null!;
    public LinkedAccount? LinkedAccount { get; set; }
}
