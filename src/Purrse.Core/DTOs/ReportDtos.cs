namespace Purrse.Core.DTOs;

public record SpendingByCategoryReport(
    DateTime StartDate,
    DateTime EndDate,
    decimal TotalSpending,
    List<CategorySpending> Categories
);

public record CategorySpending(string CategoryName, decimal Amount, decimal Percentage, string? ParentCategoryName);

public record IncomeVsExpenseReport(
    DateTime StartDate,
    DateTime EndDate,
    List<MonthlyIncomeExpense> Months
);

public record MonthlyIncomeExpense(int Year, int Month, decimal Income, decimal Expenses, decimal Net);

public record NetWorthReport(List<NetWorthEntry> Entries);
public record NetWorthEntry(DateTime Date, decimal Assets, decimal Liabilities, decimal NetWorth);

public record CashFlowReport(
    DateTime StartDate,
    DateTime EndDate,
    decimal TotalInflow,
    decimal TotalOutflow,
    decimal NetCashFlow,
    List<CashFlowEntry> Entries
);

public record CashFlowEntry(DateTime Date, decimal Inflow, decimal Outflow, decimal Net);
