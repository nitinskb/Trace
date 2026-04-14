using System.ComponentModel.DataAnnotations;

namespace Trace.Shared.Models;

public class StudyMaterial
{
    public int Id { get; set; }
    
    [Required]
    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;

    [Required]
    public string MaterialType { get; set; } = "Flashcard"; // Flashcard, Quiz, Mock Test
    
    [Required]
    public string Content { get; set; } = string.Empty; // Store content as JSON (question, answer, choices)
    
    public bool IsAiGenerated { get; set; }

    public ICollection<UserProgress> ProgressItems { get; set; } = new List<UserProgress>();
}
