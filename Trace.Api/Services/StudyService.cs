using Microsoft.EntityFrameworkCore;
using Trace.Api.Data;
using Trace.Shared.Models;

namespace Trace.Api.Services;

public class StudyService : IStudyService
{
    private readonly TraceDbContext _context;
    private readonly ILogger<StudyService> _logger;

    public StudyService(TraceDbContext context, ILogger<StudyService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<Course>> GetCoursesAsync()
    {
        return await _context.Courses.ToListAsync();
    }

    public async Task<List<StudyMaterial>> GetMaterialsByCourseAsync(int courseId)
    {
        return await _context.StudyMaterials
            .Where(sm => sm.CourseId == courseId)
            .ToListAsync();
    }

    public async Task<UserProgress?> GetUserProgressAsync(int userId, int materialId)
    {
        return await _context.UserProgress
            .FirstOrDefaultAsync(up => up.UserId == userId && up.StudyMaterialId == materialId);
    }

    public async Task UpdateProgressAsync(int userId, int materialId, bool success)
    {
        _logger.LogInformation("Updating progress for user {UserId} on material {MaterialId} (Success: {Success})", userId, materialId, success);

        var progress = await _context.UserProgress
            .FirstOrDefaultAsync(up => up.UserId == userId && up.StudyMaterialId == materialId);

        if (progress == null)
        {
            progress = new UserProgress
            {
                UserId = userId,
                StudyMaterialId = materialId,
                MasteryLevel = success ? 0.2 : 0,
                TotalAttempts = 1,
                SuccessRate = success ? 1 : 0,
                NextReviewDate = CalculateNextReview(0.2, success)
            };
            _context.UserProgress.Add(progress);
        }
        else
        {
            progress.TotalAttempts++;
            int successCount = (int)Math.Round(progress.SuccessRate * (progress.TotalAttempts - 1));
            if (success) successCount++;
            
            progress.SuccessRate = (double)successCount / progress.TotalAttempts;
            
            // Basic mastery logic
            if (success)
                progress.MasteryLevel = Math.Min(1.0, progress.MasteryLevel + 0.1);
            else
                progress.MasteryLevel = Math.Max(0, progress.MasteryLevel - 0.2);

            progress.NextReviewDate = CalculateNextReview(progress.MasteryLevel, success);
        }

        await _context.SaveChangesAsync();
    }

    public async Task<List<UserProgress>> GetDueReviewsAsync(int userId)
    {
        return await _context.UserProgress
            .Include(up => up.StudyMaterial)
            .Where(up => up.UserId == userId && up.NextReviewDate <= DateTime.UtcNow)
            .ToListAsync();
    }

    private DateTime CalculateNextReview(double mastery, bool lastSuccess)
    {
        // Simple Spaced Repetition Logic
        int daysToAdd = mastery switch
        {
            >= 0.9 => 14,
            >= 0.7 => 7,
            >= 0.5 => 3,
            >= 0.3 => 1,
            _ => 0
        };

        if (!lastSuccess) daysToAdd = 0; // Immediate review if failed

        return DateTime.UtcNow.AddDays(daysToAdd);
    }
}
