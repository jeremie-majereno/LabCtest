using System.ComponentModel.DataAnnotations;

namespace CourseManagement.Models;

// ─── RecordType ────────────────────────────────────────────────────────────────
public class RecordType
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required")]
    [StringLength(100)]
    [Display(Name = "Type Name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    [Display(Name = "Created At")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<RecordTypeField> Fields { get; set; } = new List<RecordTypeField>();
    public ICollection<Record> Records { get; set; } = new List<Record>();
}

// ─── RecordTypeField ───────────────────────────────────────────────────────────
public class RecordTypeField
{
    public int Id { get; set; }

    [Required]
    public int RecordTypeId { get; set; }

    [Required(ErrorMessage = "Field name is required")]
    [StringLength(100)]
    [Display(Name = "Field Name")]
    public string FieldName { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Data Type")]
    public string FieldDataType { get; set; } = "string"; // string | int | date | bool

    [Display(Name = "Required")]
    public bool IsRequired { get; set; } = false;

    [Display(Name = "Display Order")]
    public int DisplayOrder { get; set; } = 0;

    // Navigation
    public RecordType RecordType { get; set; } = null!;
    public ICollection<RecordFieldValue> Values { get; set; } = new List<RecordFieldValue>();
}

// ─── Record ────────────────────────────────────────────────────────────────────
public class Record
{
    public int Id { get; set; }

    [Required]
    public int RecordTypeId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // Navigation
    public RecordType RecordType { get; set; } = null!;
    public ICollection<RecordFieldValue> FieldValues { get; set; } = new List<RecordFieldValue>();
}

// ─── RecordFieldValue ──────────────────────────────────────────────────────────
public class RecordFieldValue
{
    public int Id { get; set; }

    [Required]
    public int RecordId { get; set; }

    [Required]
    public int RecordTypeFieldId { get; set; }

    public string? Value { get; set; }

    // Navigation
    public Record Record { get; set; } = null!;
    public RecordTypeField RecordTypeField { get; set; } = null!;
}
