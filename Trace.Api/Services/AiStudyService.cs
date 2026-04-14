using Trace.Shared.Models;

namespace Trace.Api.Services;

public class AiStudyService : IAiStudyService
{
    private readonly ILogger<AiStudyService> _logger;

    public AiStudyService(ILogger<AiStudyService> logger)
    {
        _logger = logger;
    }

    public async Task<List<StudyMaterial>> GenerateStudyMaterialsAsync(int courseId, string prompt, string type = "Flashcard")
    {
        _logger.LogInformation("Generating {Type} for course {CourseId} with prompt: {Prompt}", type, courseId, prompt);

        // Simulated AI processing time
        await Task.Delay(2000);

        var materials = new List<StudyMaterial>();
        
        // Mocked response content based on type
        for (int i = 1; i <= 3; i++)
        {
            materials.Add(new StudyMaterial
            {
                CourseId = courseId,
                MaterialType = type,
                IsAiGenerated = true,
                Content = $"{{\"Question\": \"AI {type} Question {i} for prompt: {prompt}\", \"Answer\": \"AI {type} Answer {i}\"}}"
            });
        }

        _logger.LogInformation("Generated {Count} materials successfully", materials.Count);
        return materials;
    }
}
