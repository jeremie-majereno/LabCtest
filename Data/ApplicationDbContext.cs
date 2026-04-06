using Microsoft.EntityFrameworkCore;
using CourseManagement.Models;

namespace CourseManagement.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    // Stage 1 — Fixed Entities
    public DbSet<Student> Students { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<Enrollment> Enrollments { get; set; }

    // Stage 3 — Dynamic EAV Tables
    public DbSet<RecordType> RecordTypes { get; set; }
    public DbSet<RecordTypeField> RecordTypeFields { get; set; }
    public DbSet<Record> Records { get; set; }
    public DbSet<RecordFieldValue> RecordFieldValues { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Enrollment: Many-to-Many bridge between Student and Course
        modelBuilder.Entity<Enrollment>()
            .HasOne(e => e.Student)
            .WithMany(s => s.Enrollments)
            .HasForeignKey(e => e.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Enrollment>()
            .HasOne(e => e.Course)
            .WithMany(c => c.Enrollments)
            .HasForeignKey(e => e.CourseId)
            .OnDelete(DeleteBehavior.Cascade);

        // RecordTypeField → RecordType
        modelBuilder.Entity<RecordTypeField>()
            .HasOne(f => f.RecordType)
            .WithMany(rt => rt.Fields)
            .HasForeignKey(f => f.RecordTypeId)
            .OnDelete(DeleteBehavior.Cascade);

        // Record → RecordType
        modelBuilder.Entity<Record>()
            .HasOne(r => r.RecordType)
            .WithMany(rt => rt.Records)
            .HasForeignKey(r => r.RecordTypeId)
            .OnDelete(DeleteBehavior.Cascade);

        // RecordFieldValue → Record
        modelBuilder.Entity<RecordFieldValue>()
            .HasOne(fv => fv.Record)
            .WithMany(r => r.FieldValues)
            .HasForeignKey(fv => fv.RecordId)
            .OnDelete(DeleteBehavior.Cascade);

        // RecordFieldValue → RecordTypeField
        modelBuilder.Entity<RecordFieldValue>()
            .HasOne(fv => fv.RecordTypeField)
            .WithMany(f => f.Values)
            .HasForeignKey(fv => fv.RecordTypeFieldId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
