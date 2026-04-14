using Microsoft.EntityFrameworkCore;
using Trace.Shared.Models;

namespace Trace.Api.Data;

public class TraceDbContext : DbContext
{
    public TraceDbContext(DbContextOptions<TraceDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<StudyMaterial> StudyMaterials { get; set; }
    public DbSet<UserProgress> UserProgress { get; set; }
    public DbSet<StudySession> StudySessions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure relationships
        modelBuilder.Entity<UserProgress>()
            .HasOne(up => up.User)
            .WithMany(u => u.ProgressItems)
            .HasForeignKey(up => up.UserId);

        modelBuilder.Entity<UserProgress>()
            .HasOne(up => up.StudyMaterial)
            .WithMany(sm => sm.ProgressItems)
            .HasForeignKey(up => up.StudyMaterialId);

        modelBuilder.Entity<StudyMaterial>()
            .HasOne(sm => sm.Course)
            .WithMany(c => c.Materials)
            .HasForeignKey(sm => sm.CourseId);

        modelBuilder.Entity<StudySession>()
            .HasOne(ss => ss.User)
            .WithMany(u => u.StudySessions)
            .HasForeignKey(ss => ss.UserId);
    }
}
