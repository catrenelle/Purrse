using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Purrse.Core.DTOs;
using Purrse.Core.Interfaces.Services;
using System.Security.Claims;

namespace Purrse.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PayeesController : ControllerBase
{
    private readonly IPayeeService _payeeService;
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public PayeesController(IPayeeService payeeService) => _payeeService = payeeService;

    [HttpGet]
    public async Task<ActionResult<List<PayeeResponse>>> GetAll()
        => Ok(await _payeeService.GetAllAsync(UserId));

    [HttpGet("{id}")]
    public async Task<ActionResult<PayeeResponse>> GetById(Guid id)
    {
        var payee = await _payeeService.GetByIdAsync(UserId, id);
        return payee == null ? NotFound() : Ok(payee);
    }

    [HttpPost]
    public async Task<ActionResult<PayeeResponse>> Create(CreatePayeeRequest request)
    {
        var payee = await _payeeService.CreateAsync(UserId, request);
        return CreatedAtAction(nameof(GetById), new { id = payee.Id }, payee);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<PayeeResponse>> Update(Guid id, UpdatePayeeRequest request)
        => Ok(await _payeeService.UpdateAsync(UserId, id, request));

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await _payeeService.DeleteAsync(UserId, id);
        return NoContent();
    }

    [HttpPost("{id}/aliases")]
    public async Task<ActionResult> AddAlias(Guid id, CreatePayeeAliasRequest request)
    {
        await _payeeService.AddAliasAsync(UserId, id, request.Alias);
        return NoContent();
    }

    [HttpDelete("{id}/aliases/{aliasId}")]
    public async Task<ActionResult> RemoveAlias(Guid id, Guid aliasId)
    {
        await _payeeService.RemoveAliasAsync(UserId, id, aliasId);
        return NoContent();
    }
}
