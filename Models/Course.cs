using System.ComponentModel.DataAnnotations;

namespace CourseManagement.Models;

public class Course
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
    [Display(Name = "Course Title")]
    public string Title { get; set; } = string.Empty;

    [StringLength(20)]
    [Required(ErrorMessage = "Course code is required")]
    [Display(Name = "Course Code")]
    public string Code { get; set; } = string.Empty;

    [StringLength(2000)]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    [Range(1, 10, ErrorMessage = "Credits must be between 1 and 10")]
    [Display(Name = "Credits")]
    public int Credits { get; set; } = 3;

    [StringLength(200)]
    [Display(Name = "Instructor")]
    public string? Instructor { get; set; }

    [Display(Name = "Max Capacity")]
    [Range(1, 1000)]
    public int? MaxCapacity { get; set; }

    [Display(Name = "Start Date")]
    [DataType(DataType.Date)]
    public DateTime? StartDate { get; set; }

    [Display(Name = "End Date")]
    [DataType(DataType.Date)]
    public DateTime? EndDate { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    // Navigation property
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
