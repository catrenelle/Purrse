using Purrse.Core.Enums;

namespace Purrse.Core.Models;

public class Transaction
{
    public Guid Id { get; set; }
    public Guid AccountId { get; set; }
    public DateTime Date { get; set; }
    public decimal Amount { get; set; }
    public Guid? PayeeId { get; set; }
    public string? PayeeName { get; set; }
    public Guid? CategoryId { get; set; }
    public string? Memo { get; set; }
    public string? ReferenceNumber { get; set; }
    public string? CheckNumber { get; set; }
    public TransactionType Type { get; set; }
    public TransactionStatus Status { get; set; } = TransactionStatus.Uncleared;
    public string? FitId { get; set; }
    public string? Fingerprint { get; set; }
    public Guid? TransferTransactionId { get; set; }
    public Guid? ImportBatchId { get; set; }
    public Guid? ReconciliationId { get; set; }
    public bool IsVoid { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Account Account { get; set; } = null!;
    public Payee? Payee { get; set; }
    public Category? Category { get; set; }
    public Transaction? TransferTransaction { get; set; }
    public ImportBatch? ImportBatch { get; set; }
    public Reconciliation? Reconciliation { get; set; }
    public ICollection<TransactionSplit> Splits { get; set; } = new List<TransactionSplit>();
}
