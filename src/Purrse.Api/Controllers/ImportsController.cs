using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Purrse.Core.DTOs;
using Purrse.Core.Interfaces.Services;
using System.Security.Claims;

namespace Purrse.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ImportsController : ControllerBase
{
    private readonly IImportService _importService;
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public ImportsController(IImportService importService) => _importService = importService;

    [HttpPost("upload")]
    [RequestSizeLimit(10_000_000)] // 10 MB
    public async Task<ActionResult<ImportUploadResponse>> Upload([FromQuery] Guid accountId, IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest(new { error = "No file uploaded" });

        using var stream = file.OpenReadStream();
        var safeFileName = Path.GetFileName(file.FileName);
        var result = await _importService.UploadAsync(UserId, accountId, safeFileName, stream);
        return Ok(result);
    }

    [HttpPost("batches/{batchId}/confirm")]
    public async Task<ActionResult<ImportBatchResponse>> ConfirmBatch(Guid batchId)
        => Ok(await _importService.ConfirmBatchAsync(UserId, batchId));

    [HttpPost("batches/{batchId}/resolve-duplicates")]
    public async Task<ActionResult<ImportBatchResponse>> ResolveDuplicates(Guid batchId, ResolveDuplicatesRequest request)
    {
        var result = await _importService.ResolveDuplicatesAsync(UserId, batchId, request);
        return Ok(result);
    }

    [HttpGet("batches")]
    public async Task<ActionResult<List<ImportBatchResponse>>> GetBatches()
        => Ok(await _importService.GetBatchesAsync(UserId));
}
