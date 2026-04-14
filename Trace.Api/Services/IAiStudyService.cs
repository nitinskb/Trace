using Trace.Shared.Models;

namespace Trace.Api.Services;

public interface IAiStudyService
{
    Task<List<StudyMaterial>> GenerateStudyMaterialsAsync(int courseId, string prompt, string type = "Flashcard");
}
