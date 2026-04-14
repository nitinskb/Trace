using System.ComponentModel.DataAnnotations;

namespace Trace.Shared.Models;

public class Course
{
    public int Id { get; set; }
    
    [Required]
    public string Name { get; set; } = string.Empty; // SAT, ACT, GED, AP, School Tests
    
    public string Description { get; set; } = string.Empty;

    public ICollection<StudyMaterial> Materials { get; set; } = new List<StudyMaterial>();
}
