using Purrse.Core.Enums;

namespace Purrse.Core.DTOs;

public record CreateScheduledTransactionRequest(
    Guid AccountId,
    decimal Amount,
    string? PayeeName,
    Guid? PayeeId,
    Guid? CategoryId,
    string? Memo,
    TransactionType Type,
    Frequency Frequency,
    DateTime NextDueDate,
    DateTime? EndDate,
    bool AutoPost,
    int ReminderDaysBefore
);

public record UpdateScheduledTransactionRequest(
    decimal Amount,
    string? PayeeName,
    Guid? PayeeId,
    Guid? CategoryId,
    string? Memo,
    TransactionType Type,
    Frequency Frequency,
    DateTime NextDueDate,
    DateTime? EndDate,
    bool AutoPost,
    int ReminderDaysBefore,
    bool IsActive
);

public record ScheduledTransactionResponse(
    Guid Id,
    Guid AccountId,
    string AccountName,
    decimal Amount,
    string? PayeeName,
    Guid? CategoryId,
    string? CategoryName,
    string? Memo,
    TransactionType Type,
    Frequency Frequency,
    DateTime NextDueDate,
    DateTime? EndDate,
    bool AutoPost,
    int ReminderDaysBefore,
    bool IsActive
);
