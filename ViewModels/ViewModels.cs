using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using CourseManagement.Models;

namespace CourseManagement.ViewModels;

// ─── Student ViewModels ────────────────────────────────────────────────────────

public class StudentViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "First name is required")]
    [Display(Name = "First Name")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required")]
    [Display(Name = "Last Name")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    [Display(Name = "Date of Birth")]
    public DateTime? DateOfBirth { get; set; }

    [Display(Name = "Enrolled On")]
    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;

    [Display(Name = "Phone")]
    public string? Phone { get; set; }
}

public class StudentDetailsViewModel : StudentViewModel
{
    public List<StudentEnrollmentRow> Enrollments { get; set; } = new();

    public string FullName => $"{FirstName} {LastName}";
}

public class StudentEnrollmentRow
{
    public int EnrollmentId { get; set; }
    public int CourseId { get; set; }
    public string CourseCode { get; set; } = string.Empty;
    public string CourseTitle { get; set; } = string.Empty;
    public string? Instructor { get; set; }
    public double? Grade { get; set; }
    public EnrollmentStatus Status { get; set; }
    public DateTime EnrolledAt { get; set; }
}

public class StudentListViewModel
{
    public List<StudentViewModel> Students { get; set; } = new();
    public string? Search { get; set; }
    public string? SortBy { get; set; }
    public int CurrentPage { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
    public int TotalCount { get; set; }
}

// ─── Course ViewModels ─────────────────────────────────────────────────────────

public class CourseViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [Display(Name = "Course Title")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Course code is required")]
    [Display(Name = "Code")]
    public string Code { get; set; } = string.Empty;

    [Display(Name = "Description")]
    public string? Description { get; set; }

    [Range(1, 10)]
    [Display(Name = "Credits")]
    public int Credits { get; set; } = 3;

    [Display(Name = "Instructor")]
    public string? Instructor { get; set; }

    [Display(Name = "Max Capacity")]
    public int? MaxCapacity { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Start Date")]
    public DateTime? StartDate { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "End Date")]
    public DateTime? EndDate { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;
}

public class CourseDetailsViewModel : CourseViewModel
{
    public List<CourseEnrollmentRow> EnrolledStudents { get; set; } = new();
    public int EnrollmentCount { get; set; }
}

public class CourseEnrollmentRow
{
    public int EnrollmentId { get; set; }
    public int StudentId { get; set; }
    public string StudentFullName { get; set; } = string.Empty;
    public string StudentEmail { get; set; } = string.Empty;
    public double? Grade { get; set; }
    public EnrollmentStatus Status { get; set; }
    public DateTime EnrolledAt { get; set; }
}

public class CourseListViewModel
{
    public List<CourseViewModel> Courses { get; set; } = new();
    public string? Search { get; set; }
    public string? SortBy { get; set; }
    public bool? ActiveOnly { get; set; }
    public int CurrentPage { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
    public int TotalCount { get; set; }
}

// ─── Enrollment ViewModels ─────────────────────────────────────────────────────

public class EnrollmentViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please select a student")]
    [Display(Name = "Student")]
    public int StudentId { get; set; }

    [Required(ErrorMessage = "Please select a course")]
    [Display(Name = "Course")]
    public int CourseId { get; set; }

    [Range(0, 100)]
    [Display(Name = "Grade (%)")]
    public double? Grade { get; set; }

    [Display(Name = "Notes")]
    public string? Notes { get; set; }

    [Display(Name = "Status")]
    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Active;

    [Display(Name = "Enrolled On")]
    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;

    // Dropdowns
    public SelectList? StudentOptions { get; set; }
    public SelectList? CourseOptions { get; set; }
}

public class EnrollmentListRow
{
    public int Id { get; set; }
    public string StudentFullName { get; set; } = string.Empty;
    public string StudentEmail { get; set; } = string.Empty;
    public string CourseTitle { get; set; } = string.Empty;
    public string CourseCode { get; set; } = string.Empty;
    public double? Grade { get; set; }
    public EnrollmentStatus Status { get; set; }
    public DateTime EnrolledAt { get; set; }
}

public class EnrollmentListViewModel
{
    public List<EnrollmentListRow> Enrollments { get; set; } = new();
    public string? Search { get; set; }
    public string? StatusFilter { get; set; }
    public int CurrentPage { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
    public int TotalCount { get; set; }
}

// ─── Dynamic Record ViewModels ─────────────────────────────────────────────────

public class FieldValueViewModel
{
    public int FieldId { get; set; }
    public string FieldName { get; set; } = string.Empty;
    public string FieldDataType { get; set; } = "string";
    public bool IsRequired { get; set; }
    public int DisplayOrder { get; set; }
    public string? Value { get; set; }
}

public class DynamicRecordViewModel
{
    public int RecordId { get; set; }
    public int RecordTypeId { get; set; }
    public string RecordTypeName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<FieldValueViewModel> FieldValues { get; set; } = new();
}

public class RecordTypeFieldViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Field name is required")]
    [Display(Name = "Field Name")]
    public string FieldName { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Data Type")]
    public string FieldDataType { get; set; } = "string";

    [Display(Name = "Required")]
    public bool IsRequired { get; set; }

    [Display(Name = "Display Order")]
    public int DisplayOrder { get; set; } = 0;

    public int RecordTypeId { get; set; }
}
