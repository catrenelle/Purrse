using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Purrse.Core.DTOs;
using Purrse.Core.Models;
using Purrse.Data;
using System.Security.Claims;

namespace Purrse.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class InvestmentsController : ControllerBase
{
    private readonly PurrseDbContext _db;
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public InvestmentsController(PurrseDbContext db) => _db = db;

    private async Task<Account?> GetAccountIfOwned(Guid accountId) =>
        await _db.Accounts.FirstOrDefaultAsync(a => a.Id == accountId && a.UserId == UserId);

    [HttpGet("{accountId}/holdings")]
    public async Task<ActionResult<List<InvestmentHoldingResponse>>> GetHoldings(Guid accountId)
    {
        if (await GetAccountIfOwned(accountId) is null)
            return NotFound();

        var holdings = await _db.InvestmentHoldings
            .Include(h => h.Security).ThenInclude(s => s.Prices)
            .Where(h => h.AccountId == accountId)
            .ToListAsync();

        var responses = holdings.Select(h =>
        {
            var latestPrice = h.Security.Prices.OrderByDescending(p => p.Date).FirstOrDefault()?.Price ?? 0;
            var marketValue = h.Shares * latestPrice;
            var gainLoss = marketValue - h.CostBasis;
            var gainLossPct = h.CostBasis != 0 ? (gainLoss / h.CostBasis) * 100 : 0;

            return new InvestmentHoldingResponse(h.Id, h.Security.Symbol, h.Security.Name,
                h.Shares, h.CostBasis, latestPrice, marketValue, gainLoss, gainLossPct, h.AsOfDate);
        }).ToList();

        return Ok(responses);
    }

    [HttpGet("{accountId}/performance")]
    public async Task<ActionResult<InvestmentPerformanceResponse>> GetPerformance(Guid accountId)
    {
        var holdingsResult = await GetHoldings(accountId);
        var holdings = (holdingsResult.Result as OkObjectResult)?.Value as List<InvestmentHoldingResponse> ?? new();

        var totalMarket = holdings.Sum(h => h.MarketValue);
        var totalCost = holdings.Sum(h => h.CostBasis);
        var totalGL = totalMarket - totalCost;
        var totalPct = totalCost != 0 ? (totalGL / totalCost) * 100 : 0;

        return Ok(new InvestmentPerformanceResponse(totalMarket, totalCost, totalGL, totalPct, holdings));
    }

    [HttpPost("{accountId}/holdings")]
    public async Task<ActionResult<InvestmentHoldingResponse>> CreateHolding(Guid accountId, CreateInvestmentHoldingRequest request)
    {
        if (await GetAccountIfOwned(accountId) is null)
            return NotFound();

        var normalizedSymbol = request.Symbol.Trim().ToUpperInvariant();

        var security = await _db.Securities.FirstOrDefaultAsync(s => s.Symbol == normalizedSymbol);
        if (security is null)
        {
            security = new Security
            {
                Id = Guid.NewGuid(),
                Symbol = normalizedSymbol,
                Name = request.SecurityName.Trim(),
                SecurityType = request.SecurityType?.Trim()
            };
            _db.Securities.Add(security);
        }

        var holding = new InvestmentHolding
        {
            Id = Guid.NewGuid(),
            AccountId = accountId,
            SecurityId = security.Id,
            Shares = request.Shares,
            CostBasis = request.CostBasis,
            AsOfDate = DateTime.UtcNow
        };
        _db.InvestmentHoldings.Add(holding);

        if (request.CurrentPrice.HasValue)
            await UpsertSecurityPrice(security.Id, DateTime.UtcNow.Date, request.CurrentPrice.Value);

        await _db.SaveChangesAsync();

        var latestPrice = request.CurrentPrice ?? 0;
        var marketValue = holding.Shares * latestPrice;
        var gainLoss = marketValue - holding.CostBasis;
        var gainLossPct = holding.CostBasis != 0 ? (gainLoss / holding.CostBasis) * 100 : 0;

        return Ok(new InvestmentHoldingResponse(holding.Id, security.Symbol, security.Name,
            holding.Shares, holding.CostBasis, latestPrice, marketValue, gainLoss, gainLossPct, holding.AsOfDate));
    }

    [HttpPut("{accountId}/holdings/{holdingId}")]
    public async Task<ActionResult<InvestmentHoldingResponse>> UpdateHolding(Guid accountId, Guid holdingId, UpdateInvestmentHoldingRequest request)
    {
        if (await GetAccountIfOwned(accountId) is null)
            return NotFound();

        var holding = await _db.InvestmentHoldings
            .Include(h => h.Security).ThenInclude(s => s.Prices)
            .FirstOrDefaultAsync(h => h.Id == holdingId && h.AccountId == accountId);

        if (holding is null)
            return NotFound();

        holding.Shares = request.Shares;
        holding.CostBasis = request.CostBasis;
        holding.AsOfDate = DateTime.UtcNow;

        if (request.CurrentPrice.HasValue)
            await UpsertSecurityPrice(holding.SecurityId, DateTime.UtcNow.Date, request.CurrentPrice.Value);

        await _db.SaveChangesAsync();

        var latestPrice = request.CurrentPrice
            ?? holding.Security.Prices.OrderByDescending(p => p.Date).FirstOrDefault()?.Price ?? 0;
        var marketValue = holding.Shares * latestPrice;
        var gainLoss = marketValue - holding.CostBasis;
        var gainLossPct = holding.CostBasis != 0 ? (gainLoss / holding.CostBasis) * 100 : 0;

        return Ok(new InvestmentHoldingResponse(holding.Id, holding.Security.Symbol, holding.Security.Name,
            holding.Shares, holding.CostBasis, latestPrice, marketValue, gainLoss, gainLossPct, holding.AsOfDate));
    }

    [HttpDelete("{accountId}/holdings/{holdingId}")]
    public async Task<ActionResult> DeleteHolding(Guid accountId, Guid holdingId)
    {
        if (await GetAccountIfOwned(accountId) is null)
            return NotFound();

        var holding = await _db.InvestmentHoldings
            .FirstOrDefaultAsync(h => h.Id == holdingId && h.AccountId == accountId);

        if (holding is null)
            return NotFound();

        _db.InvestmentHoldings.Remove(holding);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    private async Task UpsertSecurityPrice(Guid securityId, DateTime date, decimal price)
    {
        var existing = await _db.SecurityPrices
            .FirstOrDefaultAsync(p => p.SecurityId == securityId && p.Date == date);

        if (existing is not null)
        {
            existing.Price = price;
        }
        else
        {
            _db.SecurityPrices.Add(new SecurityPrice
            {
                Id = Guid.NewGuid(),
                SecurityId = securityId,
                Date = date,
                Price = price
            });
        }
    }
}
