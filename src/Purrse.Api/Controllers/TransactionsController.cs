using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Purrse.Core.DTOs;
using Purrse.Core.Interfaces.Services;
using System.Security.Claims;

namespace Purrse.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly ITransactionService _transactionService;
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public TransactionsController(ITransactionService transactionService) => _transactionService = transactionService;

    [HttpGet("account/{accountId}")]
    public async Task<ActionResult<PagedResult<TransactionResponse>>> GetByAccount(Guid accountId, [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
        => Ok(await _transactionService.GetByAccountAsync(UserId, accountId, page, pageSize));

    [HttpGet("{id}")]
    public async Task<ActionResult<TransactionResponse>> GetById(Guid id)
    {
        var txn = await _transactionService.GetByIdAsync(UserId, id);
        return txn == null ? NotFound() : Ok(txn);
    }

    [HttpPost]
    public async Task<ActionResult<TransactionResponse>> Create(CreateTransactionRequest request)
    {
        var txn = await _transactionService.CreateAsync(UserId, request);
        return CreatedAtAction(nameof(GetById), new { id = txn.Id }, txn);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<TransactionResponse>> Update(Guid id, UpdateTransactionRequest request)
        => Ok(await _transactionService.UpdateAsync(UserId, id, request));

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await _transactionService.DeleteAsync(UserId, id);
        return NoContent();
    }

    [HttpPost("search")]
    public async Task<ActionResult<PagedResult<TransactionResponse>>> Search(TransactionSearchRequest request)
        => Ok(await _transactionService.SearchAsync(UserId, request));

    [HttpPost("transfer")]
    public async Task<ActionResult> CreateTransfer(CreateTransferRequest request)
    {
        var (from, to) = await _transactionService.CreateTransferAsync(UserId, request);
        return Ok(new { from, to });
    }

    [HttpPost("{id}/void")]
    public async Task<ActionResult> Void(Guid id)
    {
        await _transactionService.VoidAsync(UserId, id);
        return NoContent();
    }
}
