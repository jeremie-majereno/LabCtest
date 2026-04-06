using System.ComponentModel.DataAnnotations;

namespace CourseManagement.Models;

public class Enrollment
{
    public int Id { get; set; }

    [Required]
    public int StudentId { get; set; }

    [Required]
    public int CourseId { get; set; }

    [Display(Name = "Enrolled On")]
    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;

    [Range(0, 100, ErrorMessage = "Grade must be between 0 and 100")]
    [Display(Name = "Grade (%)")]
    public double? Grade { get; set; }

    [StringLength(500)]
    [Display(Name = "Notes")]
    public string? Notes { get; set; }

    [Display(Name = "Status")]
    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Active;

    // Navigation properties
    public Student Student { get; set; } = null!;
    public Course Course { get; set; } = null!;
}

public enum EnrollmentStatus
{
    Active,
    Completed,
    Dropped,
    Pending
}
