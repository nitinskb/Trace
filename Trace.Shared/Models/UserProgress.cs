using System.ComponentModel.DataAnnotations;

namespace Trace.Shared.Models;

public class UserProgress
{
    public int Id { get; set; }
    
    [Required]
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    
    [Required]
    public int StudyMaterialId { get; set; }
    public StudyMaterial StudyMaterial { get; set; } = null!;
    
    public double MasteryLevel { get; set; } // 0.0 to 1.0 (Mastery)
    
    public DateTime? NextReviewDate { get; set; } // For Spaced Repetition Logic
    
    public double SuccessRate { get; set; } // Successful reviews / total attempts
    
    public int TotalAttempts { get; set; }
}
