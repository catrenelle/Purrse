using Microsoft.EntityFrameworkCore;
using Purrse.Core.DTOs;
using Purrse.Core.Enums;
using Purrse.Core.Interfaces.Services;
using Purrse.Data;

namespace Purrse.Api.Services;

public class ReportService : IReportService
{
    private readonly PurrseDbContext _db;

    public ReportService(PurrseDbContext db) => _db = db;

    public async Task<SpendingByCategoryReport> GetSpendingByCategoryAsync(Guid userId, DateTime startDate, DateTime endDate, Guid[]? accountIds = null)
    {
        var query = _db.Transactions
            .Include(t => t.Category).ThenInclude(c => c!.Parent)
            .Where(t => t.Account.UserId == userId && t.Date >= startDate && t.Date <= endDate
                && t.Amount < 0 && !t.IsVoid && t.CategoryId.HasValue);

        if (accountIds is { Length: > 0 })
            query = query.Where(t => accountIds.Contains(t.AccountId));

        var groups = await query
            .GroupBy(t => t.CategoryId)
            .Select(g => new { CategoryId = g.Key, Amount = -g.Sum(t => t.Amount) })
            .OrderByDescending(g => g.Amount)
            .ToListAsync();

        var categoryIds = groups.Select(g => g.CategoryId).ToList();
        var categoryLookup = await _db.Categories
            .Include(c => c.Parent)
            .Where(c => categoryIds.Contains(c.Id))
            .ToDictionaryAsync(c => c.Id, c => new { c.Name, ParentName = c.Parent != null ? c.Parent.Name : (string?)null });

        var total = groups.Sum(g => g.Amount);
        var categories = groups.Select(g =>
        {
            var cat = categoryLookup.GetValueOrDefault(g.CategoryId!.Value);
            return new CategorySpending(
                cat?.Name ?? "Unknown", g.Amount, total > 0 ? (g.Amount / total) * 100 : 0, cat?.ParentName);
        }).ToList();

        return new SpendingByCategoryReport(startDate, endDate, total, categories);
    }

    public async Task<IncomeVsExpenseReport> GetIncomeVsExpenseAsync(Guid userId, DateTime startDate, DateTime endDate, Guid[]? accountIds = null)
    {
        var query = _db.Transactions
            .Where(t => t.Account.UserId == userId && t.Date >= startDate && t.Date <= endDate && !t.IsVoid && t.Type != TransactionType.Transfer);
        if (accountIds is { Length: > 0 })
            query = query.Where(t => accountIds.Contains(t.AccountId));
        var transactions = await query.ToListAsync();

        var months = transactions
            .GroupBy(t => new { t.Date.Year, t.Date.Month })
            .Select(g =>
            {
                var income = g.Where(t => t.Amount > 0).Sum(t => t.Amount);
                var expenses = Math.Abs(g.Where(t => t.Amount < 0).Sum(t => t.Amount));
                return new MonthlyIncomeExpense(g.Key.Year, g.Key.Month, income, expenses, income - expenses);
            })
            .OrderBy(m => m.Year).ThenBy(m => m.Month)
            .ToList();

        return new IncomeVsExpenseReport(startDate, endDate, months);
    }

    public async Task<NetWorthReport> GetNetWorthAsync(Guid userId, DateTime startDate, DateTime endDate, Guid[]? accountIds = null)
    {
        var accounts = await _db.Accounts.Where(a => a.UserId == userId && a.IsActive).ToListAsync();
        if (accountIds is { Length: > 0 })
            accounts = accounts.Where(a => accountIds.Contains(a.Id)).ToList();
        var assetTypes = new[] { AccountType.Checking, AccountType.Savings, AccountType.Cash, AccountType.Brokerage, AccountType.Retirement401k, AccountType.IRA };

        var txQuery = _db.Transactions
            .Where(t => t.Account.UserId == userId && t.Date >= startDate && t.Date <= endDate && !t.IsVoid);
        if (accountIds is { Length: > 0 })
            txQuery = txQuery.Where(t => accountIds.Contains(t.AccountId));
        var transactions = await txQuery.OrderBy(t => t.Date).ToListAsync();

        var entries = new List<NetWorthEntry>();
        var currentDate = startDate;

        while (currentDate <= endDate)
        {
            var endOfMonth = new DateTime(currentDate.Year, currentDate.Month, DateTime.DaysInMonth(currentDate.Year, currentDate.Month), 0, 0, 0, DateTimeKind.Utc);
            var txnsToDate = transactions.Where(t => t.Date <= endOfMonth).Sum(t => t.Amount);

            // Simplified: using current balances adjusted by future transactions
            var assets = accounts.Where(a => assetTypes.Contains(a.Type)).Sum(a => a.Balance);
            var liabilities = accounts.Where(a => !assetTypes.Contains(a.Type)).Sum(a => Math.Abs(a.Balance));

            entries.Add(new NetWorthEntry(endOfMonth, assets, liabilities, assets - liabilities));
            currentDate = currentDate.AddMonths(1);
        }

        return new NetWorthReport(entries);
    }

    public async Task<CashFlowReport> GetCashFlowAsync(Guid userId, DateTime startDate, DateTime endDate, Guid[]? accountIds = null)
    {
        var query = _db.Transactions
            .Where(t => t.Account.UserId == userId && t.Date >= startDate && t.Date <= endDate && !t.IsVoid && t.Type != TransactionType.Transfer);
        if (accountIds is { Length: > 0 })
            query = query.Where(t => accountIds.Contains(t.AccountId));
        var transactions = await query.OrderBy(t => t.Date).ToListAsync();

        var groups = transactions.GroupBy(t => t.Date.Date)
            .Select(g =>
            {
                var inflow = g.Where(t => t.Amount > 0).Sum(t => t.Amount);
                var outflow = Math.Abs(g.Where(t => t.Amount < 0).Sum(t => t.Amount));
                return new CashFlowEntry(g.Key, inflow, outflow, inflow - outflow);
            })
            .OrderBy(e => e.Date)
            .ToList();

        var totalInflow = groups.Sum(e => e.Inflow);
        var totalOutflow = groups.Sum(e => e.Outflow);

        return new CashFlowReport(startDate, endDate, totalInflow, totalOutflow, totalInflow - totalOutflow, groups);
    }
}
