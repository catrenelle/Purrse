using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Purrse.Core.DTOs;
using Purrse.Core.Interfaces.Services;
using System.Security.Claims;

namespace Purrse.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AccountsController : ControllerBase
{
    private readonly IAccountService _accountService;
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public AccountsController(IAccountService accountService) => _accountService = accountService;

    [HttpGet]
    public async Task<ActionResult<List<AccountResponse>>> GetAll()
        => Ok(await _accountService.GetAllAsync(UserId));

    [HttpGet("{id}")]
    public async Task<ActionResult<AccountResponse>> GetById(Guid id)
    {
        var account = await _accountService.GetByIdAsync(UserId, id);
        return account == null ? NotFound() : Ok(account);
    }

    [HttpPost]
    public async Task<ActionResult<AccountResponse>> Create(CreateAccountRequest request)
    {
        var account = await _accountService.CreateAsync(UserId, request);
        return CreatedAtAction(nameof(GetById), new { id = account.Id }, account);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<AccountResponse>> Update(Guid id, UpdateAccountRequest request)
        => Ok(await _accountService.UpdateAsync(UserId, id, request));

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await _accountService.DeleteAsync(UserId, id);
        return NoContent();
    }

    [HttpGet("{id}/balance-history")]
    public async Task<ActionResult<List<BalanceHistoryEntry>>> GetBalanceHistory(Guid id, [FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        => Ok(await _accountService.GetBalanceHistoryAsync(UserId, id, startDate, endDate));
}
