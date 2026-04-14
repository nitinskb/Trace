using System.Net.Http.Json;
using Trace.Shared.Models;

namespace Trace.Web.Client.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;

    public ApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Course>> GetCoursesAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Course>>("api/courses") ?? new();
    }

    public async Task<List<StudyMaterial>> GetMaterialsAsync(int courseId)
    {
        return await _httpClient.GetFromJsonAsync<List<StudyMaterial>>($"api/courses/{courseId}/materials") ?? new();
    }

    public async Task UpdateProgressAsync(int userId, int materialId, bool success)
    {
        var update = new { UserId = userId, MaterialId = materialId, Success = success };
        await _httpClient.PostAsJsonAsync("api/progress/update", update);
    }

    public async Task<List<UserProgress>> GetDueReviewsAsync(int userId)
    {
        return await _httpClient.GetFromJsonAsync<List<UserProgress>>($"api/progress/user/{userId}/due") ?? new();
    }
}
