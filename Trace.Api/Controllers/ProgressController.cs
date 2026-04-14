using Microsoft.AspNetCore.Mvc;
using Trace.Api.Services;
using Trace.Shared.Models;

namespace Trace.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProgressController : ControllerBase
{
    private readonly IStudyService _studyService;
    private readonly ILogger<ProgressController> _logger;

    public ProgressController(IStudyService studyService, ILogger<ProgressController> logger)
    {
        _studyService = studyService;
        _logger = logger;
    }

    [HttpGet("user/{userId}/material/{materialId}")]
    public async Task<ActionResult<UserProgress>> GetProgress(int userId, int materialId)
    {
        var progress = await _studyService.GetUserProgressAsync(userId, materialId);
        if (progress == null) return NotFound();
        return Ok(progress);
    }

    [HttpPost("update")]
    public async Task<IActionResult> UpdateProgress([FromBody] ProgressUpdateDto update)
    {
        await _studyService.UpdateProgressAsync(update.UserId, update.MaterialId, update.Success);
        return Ok();
    }

    [HttpGet("user/{userId}/due")]
    public async Task<ActionResult<IEnumerable<UserProgress>>> GetDueReviews(int userId)
    {
        var due = await _studyService.GetDueReviewsAsync(userId);
        return Ok(due);
    }
}

public class ProgressUpdateDto
{
    public int UserId { get; set; }
    public int MaterialId { get; set; }
    public bool Success { get; set; }
}
