using Microsoft.AspNetCore.Mvc;
using Trace.Api.Services;
using Trace.Shared.Models;

namespace Trace.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly IStudyService _studyService;
    private readonly IAiStudyService _aiService;
    private readonly ILogger<CoursesController> _logger;

    public CoursesController(IStudyService studyService, IAiStudyService aiService, ILogger<CoursesController> logger)
    {
        _studyService = studyService;
        _aiService = aiService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Course>>> GetCourses()
    {
        _logger.LogInformation("Fetching all courses");
        var courses = await _studyService.GetCoursesAsync();
        return Ok(courses);
    }

    [HttpGet("{id}/materials")]
    public async Task<ActionResult<IEnumerable<StudyMaterial>>> GetMaterials(int id)
    {
        _logger.LogInformation("Fetching materials for course {CourseId}", id);
        var materials = await _studyService.GetMaterialsByCourseAsync(id);
        return Ok(materials);
    }

    [HttpPost("{id}/generate")]
    public async Task<ActionResult<IEnumerable<StudyMaterial>>> GenerateMaterials(int id, [FromBody] string prompt)
    {
        _logger.LogInformation("Generating materials for course {CourseId} with prompt: {Prompt}", id, prompt);
        try
        {
            var materials = await _aiService.GenerateStudyMaterialsAsync(id, prompt);
            return Ok(materials);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating AI materials");
            return StatusCode(500, "AI Service error");
        }
    }
}
