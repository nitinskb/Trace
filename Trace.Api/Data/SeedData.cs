using Trace.Shared.Models;

namespace Trace.Api.Data;

public static class SeedData
{
    public static async Task Initialize(TraceDbContext context)
    {
        if (context.Courses.Any()) return;

        var courses = new List<Course>
        {
            new Course { Name = "SAT", Description = "Scholastic Assessment Test Prep" },
            new Course { Name = "ACT", Description = "American College Testing Prep" },
            new Course { Name = "GED", Description = "General Educational Development Prep" },
            new Course { Name = "AP Biology", Description = "Advanced Placement Biology Prep" }
        };

        context.Courses.AddRange(courses);
        await context.SaveChangesAsync();

        var sat = courses.First(c => c.Name == "SAT");
        var materials = new List<StudyMaterial>
        {
            new StudyMaterial 
            { 
                CourseId = sat.Id, 
                MaterialType = "Flashcard", 
                Content = "{\"Question\": \"What is the capital of France?\", \"Answer\": \"Paris\"}" 
            },
            new StudyMaterial 
            { 
                CourseId = sat.Id, 
                MaterialType = "Flashcard", 
                Content = "{\"Question\": \"Solve for x: 2x + 5 = 15\", \"Answer\": \"x = 5\"}" 
            }
        };

        context.StudyMaterials.AddRange(materials);
        await context.SaveChangesAsync();
    }
}
