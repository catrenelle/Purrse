using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Purrse.Core.DTOs;
using Purrse.Core.Interfaces.Services;
using System.Security.Claims;

namespace Purrse.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/scheduled-transactions")]
public class ScheduledTransactionsController : ControllerBase
{
    private readonly IScheduledTransactionService _service;
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public ScheduledTransactionsController(IScheduledTransactionService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<ScheduledTransactionResponse>>> GetAll()
        => Ok(await _service.GetAllAsync(UserId));

    [HttpGet("{id}")]
    public async Task<ActionResult<ScheduledTransactionResponse>> GetById(Guid id)
    {
        var s = await _service.GetByIdAsync(UserId, id);
        return s == null ? NotFound() : Ok(s);
    }

    [HttpPost]
    public async Task<ActionResult<ScheduledTransactionResponse>> Create(CreateScheduledTransactionRequest request)
        => Ok(await _service.CreateAsync(UserId, request));

    [HttpPut("{id}")]
    public async Task<ActionResult<ScheduledTransactionResponse>> Update(Guid id, UpdateScheduledTransactionRequest request)
        => Ok(await _service.UpdateAsync(UserId, id, request));

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await _service.DeleteAsync(UserId, id);
        return NoContent();
    }

    [HttpPost("{id}/skip")]
    public async Task<ActionResult> Skip(Guid id)
    {
        await _service.SkipAsync(UserId, id);
        return NoContent();
    }

    [HttpPost("{id}/post-now")]
    public async Task<ActionResult<TransactionResponse>> PostNow(Guid id)
        => Ok(await _service.PostNowAsync(UserId, id));
}
