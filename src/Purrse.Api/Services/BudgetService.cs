using Microsoft.EntityFrameworkCore;
using Purrse.Core.DTOs;
using Purrse.Core.Enums;
using Purrse.Core.Interfaces.Services;
using Purrse.Core.Models;
using Purrse.Data;

namespace Purrse.Api.Services;

public class BudgetService : IBudgetService
{
    private readonly PurrseDbContext _db;

    public BudgetService(PurrseDbContext db) => _db = db;

    public async Task<BudgetResponse?> GetByMonthAsync(Guid userId, int year, int month)
    {
        var budget = await _db.Budgets
            .Include(b => b.Items).ThenInclude(i => i.Category)
            .FirstOrDefaultAsync(b => b.UserId == userId && b.Year == year && b.Month == month);

        if (budget == null) return null;

        var startDate = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
        var endDate = startDate.AddMonths(1).AddDays(-1);
        var actuals = await GetActualSpending(userId, startDate, endDate);

        return MapToResponse(budget, actuals);
    }

    public async Task<BudgetResponse> CreateAsync(Guid userId, CreateBudgetRequest request)
    {
        var budget = new Budget
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Year = request.Year,
            Month = request.Month,
            Notes = request.Notes
        };

        foreach (var item in request.Items)
        {
            budget.Items.Add(new BudgetItem
            {
                Id = Guid.NewGuid(),
                CategoryId = item.CategoryId,
                BudgetedAmount = item.BudgetedAmount
            });
        }

        _db.Budgets.Add(budget);
        await _db.SaveChangesAsync();

        return MapToResponse(budget, new Dictionary<Guid, decimal>());
    }

    public async Task<BudgetResponse> UpdateAsync(Guid userId, Guid budgetId, UpdateBudgetRequest request)
    {
        var budget = await _db.Budgets.Include(b => b.Items).ThenInclude(i => i.Category)
            .FirstOrDefaultAsync(b => b.Id == budgetId && b.UserId == userId)
            ?? throw new KeyNotFoundException("Budget not found");

        budget.Notes = request.Notes;
        _db.BudgetItems.RemoveRange(budget.Items);

        foreach (var item in request.Items)
        {
            budget.Items.Add(new BudgetItem
            {
                Id = Guid.NewGuid(),
                BudgetId = budgetId,
                CategoryId = item.CategoryId,
                BudgetedAmount = item.BudgetedAmount
            });
        }

        await _db.SaveChangesAsync();

        var startDate = new DateTime(budget.Year, budget.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var endDate = startDate.AddMonths(1).AddDays(-1);
        var actuals = await GetActualSpending(userId, startDate, endDate);

        return MapToResponse(budget, actuals);
    }

    public async Task DeleteAsync(Guid userId, Guid budgetId)
    {
        var budget = await _db.Budgets.FirstOrDefaultAsync(b => b.Id == budgetId && b.UserId == userId)
            ?? throw new KeyNotFoundException("Budget not found");
        _db.Budgets.Remove(budget);
        await _db.SaveChangesAsync();
    }

    public async Task<List<BudgetItemResponse>> GetActualsAsync(Guid userId, Guid budgetId)
    {
        var budget = await _db.Budgets.Include(b => b.Items).ThenInclude(i => i.Category)
            .FirstOrDefaultAsync(b => b.Id == budgetId && b.UserId == userId)
            ?? throw new KeyNotFoundException("Budget not found");

        var startDate = new DateTime(budget.Year, budget.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var endDate = startDate.AddMonths(1).AddDays(-1);
        var actuals = await GetActualSpending(userId, startDate, endDate);

        return budget.Items.Select(i => new BudgetItemResponse(
            i.Id, i.CategoryId, i.Category?.Name ?? "", i.BudgetedAmount,
            actuals.GetValueOrDefault(i.CategoryId)
        )).ToList();
    }

    private async Task<Dictionary<Guid, decimal>> GetActualSpending(Guid userId, DateTime startDate, DateTime endDate)
    {
        return await _db.Transactions
            .Where(t => t.Account.UserId == userId && t.Date >= startDate && t.Date <= endDate
                && t.CategoryId.HasValue && !t.IsVoid && t.Type == TransactionType.Debit)
            .GroupBy(t => t.CategoryId!.Value)
            .ToDictionaryAsync(g => g.Key, g => Math.Abs(g.Sum(t => t.Amount)));
    }

    private static BudgetResponse MapToResponse(Budget b, Dictionary<Guid, decimal> actuals) => new(
        b.Id, b.Year, b.Month, b.Notes,
        b.Items.Select(i => new BudgetItemResponse(
            i.Id, i.CategoryId, i.Category?.Name ?? "", i.BudgetedAmount,
            actuals.GetValueOrDefault(i.CategoryId)
        )).ToList(),
        b.CreatedAt
    );
}
