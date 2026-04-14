using System.ComponentModel.DataAnnotations;

namespace Trace.Shared.Models;

public class StudySession
{
    public int Id { get; set; }
    
    [Required]
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    
    public DateTime StartTime { get; set; } = DateTime.UtcNow;
    
    public DateTime? EndTime { get; set; }
    
    public int ItemsStudied { get; set; } // Flashcards/Quizzes reviewed in this session
}
