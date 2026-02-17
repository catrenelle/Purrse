using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Purrse.Core.DTOs;
using Purrse.Core.Interfaces.Services;
using System.Security.Claims;

namespace Purrse.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class BudgetsController : ControllerBase
{
    private readonly IBudgetService _budgetService;
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public BudgetsController(IBudgetService budgetService) => _budgetService = budgetService;

    [HttpGet("{year}/{month}")]
    public async Task<ActionResult<BudgetResponse>> GetByMonth(int year, int month)
    {
        var budget = await _budgetService.GetByMonthAsync(UserId, year, month);
        return budget == null ? NotFound() : Ok(budget);
    }

    [HttpPost]
    public async Task<ActionResult<BudgetResponse>> Create(CreateBudgetRequest request)
        => Ok(await _budgetService.CreateAsync(UserId, request));

    [HttpPut("{id}")]
    public async Task<ActionResult<BudgetResponse>> Update(Guid id, UpdateBudgetRequest request)
        => Ok(await _budgetService.UpdateAsync(UserId, id, request));

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await _budgetService.DeleteAsync(UserId, id);
        return NoContent();
    }

    [HttpGet("{id}/actual")]
    public async Task<ActionResult<List<BudgetItemResponse>>> GetActuals(Guid id)
        => Ok(await _budgetService.GetActualsAsync(UserId, id));
}
