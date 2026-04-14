using System.ComponentModel.DataAnnotations;

namespace Trace.Shared.Models;

public class User
{
    public int Id { get; set; }
    
    [Required]
    public string Username { get; set; } = string.Empty;
    
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    public string PasswordHash { get; set; } = string.Empty;
    
    public string Role { get; set; } = "Student"; // Student, Admin

    public ICollection<UserProgress> ProgressItems { get; set; } = new List<UserProgress>();
    public ICollection<StudySession> StudySessions { get; set; } = new List<StudySession>();
}
