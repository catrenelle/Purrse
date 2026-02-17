namespace Purrse.Core.DTOs;

public record CreateBudgetRequest(int Year, int Month, string? Notes, List<BudgetItemRequest> Items);
public record UpdateBudgetRequest(string? Notes, List<BudgetItemRequest> Items);
public record BudgetItemRequest(Guid CategoryId, decimal BudgetedAmount);

public record BudgetResponse(
    Guid Id,
    int Year,
    int Month,
    string? Notes,
    List<BudgetItemResponse> Items,
    DateTime CreatedAt
);

public record BudgetItemResponse(
    Guid Id,
    Guid CategoryId,
    string CategoryName,
    decimal BudgetedAmount,
    decimal ActualAmount
);
