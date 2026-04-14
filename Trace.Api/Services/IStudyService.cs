using Trace.Shared.Models;

namespace Trace.Api.Services;

public interface IStudyService
{
    Task<List<Course>> GetCoursesAsync();
    Task<List<StudyMaterial>> GetMaterialsByCourseAsync(int courseId);
    Task<UserProgress?> GetUserProgressAsync(int userId, int materialId);
    Task UpdateProgressAsync(int userId, int materialId, bool success);
    Task<List<UserProgress>> GetDueReviewsAsync(int userId);
}
