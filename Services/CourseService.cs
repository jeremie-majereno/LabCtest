using Microsoft.EntityFrameworkCore;
using CourseManagement.Data;
using CourseManagement.Models;
using CourseManagement.ViewModels;

namespace CourseManagement.Services;

public class CourseService : ICourseService
{
    private readonly ApplicationDbContext _context;

    public CourseService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CourseListViewModel> GetAllAsync(
        string? search, string? sortBy, bool? activeOnly, int page = 1, int pageSize = 10)
    {
        var query = _context.Courses.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.ToLower();
            query = query.Where(c =>
                c.Title.ToLower().Contains(s) ||
                c.Code.ToLower().Contains(s) ||
                (c.Instructor != null && c.Instructor.ToLower().Contains(s)));
        }

        if (activeOnly == true)
            query = query.Where(c => c.IsActive);

        query = sortBy switch
        {
            "title_asc"  => query.OrderBy(c => c.Title),
            "title_desc" => query.OrderByDescending(c => c.Title),
            "code"       => query.OrderBy(c => c.Code),
            "credits"    => query.OrderByDescending(c => c.Credits),
            _            => query.OrderBy(c => c.Title)
        };

        var totalCount = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        var courses = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new CourseViewModel
            {
                Id          = c.Id,
                Title       = c.Title,
                Code        = c.Code,
                Description = c.Description,
                Credits     = c.Credits,
                Instructor  = c.Instructor,
                MaxCapacity = c.MaxCapacity,
                StartDate   = c.StartDate,
                EndDate     = c.EndDate,
                IsActive    = c.IsActive
            })
            .ToListAsync();

        return new CourseListViewModel
        {
            Courses     = courses,
            Search      = search,
            SortBy      = sortBy,
            ActiveOnly  = activeOnly,
            CurrentPage = page,
            TotalPages  = totalPages,
            TotalCount  = totalCount
        };
    }

    public async Task<CourseDetailsViewModel?> GetDetailsAsync(int id)
    {
        var course = await _context.Courses
            .Include(c => c.Enrollments)
                .ThenInclude(e => e.Student)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course == null) return null;

        return new CourseDetailsViewModel
        {
            Id               = course.Id,
            Title            = course.Title,
            Code             = course.Code,
            Description      = course.Description,
            Credits          = course.Credits,
            Instructor       = course.Instructor,
            MaxCapacity      = course.MaxCapacity,
            StartDate        = course.StartDate,
            EndDate          = course.EndDate,
            IsActive         = course.IsActive,
            EnrollmentCount  = course.Enrollments.Count,
            EnrolledStudents = course.Enrollments.Select(e => new CourseEnrollmentRow
            {
                EnrollmentId    = e.Id,
                StudentId       = e.StudentId,
                StudentFullName = $"{e.Student.FirstName} {e.Student.LastName}",
                StudentEmail    = e.Student.Email,
                Grade           = e.Grade,
                Status          = e.Status,
                EnrolledAt      = e.EnrolledAt
            }).ToList()
        };
    }

    public async Task<CourseViewModel?> GetByIdAsync(int id)
    {
        var c = await _context.Courses.FindAsync(id);
        if (c == null) return null;

        return new CourseViewModel
        {
            Id          = c.Id,
            Title       = c.Title,
            Code        = c.Code,
            Description = c.Description,
            Credits     = c.Credits,
            Instructor  = c.Instructor,
            MaxCapacity = c.MaxCapacity,
            StartDate   = c.StartDate,
            EndDate     = c.EndDate,
            IsActive    = c.IsActive
        };
    }

    public async Task<int> CreateAsync(CourseViewModel vm)
    {
        var course = new Course
        {
            Title       = vm.Title,
            Code        = vm.Code.ToUpper(),
            Description = vm.Description,
            Credits     = vm.Credits,
            Instructor  = vm.Instructor,
            MaxCapacity = vm.MaxCapacity,
            StartDate   = vm.StartDate,
            EndDate     = vm.EndDate,
            IsActive    = vm.IsActive
        };

        _context.Courses.Add(course);
        await _context.SaveChangesAsync();
        return course.Id;
    }

    public async Task<bool> UpdateAsync(CourseViewModel vm)
    {
        var course = await _context.Courses.FindAsync(vm.Id);
        if (course == null) return false;

        course.Title       = vm.Title;
        course.Code        = vm.Code.ToUpper();
        course.Description = vm.Description;
        course.Credits     = vm.Credits;
        course.Instructor  = vm.Instructor;
        course.MaxCapacity = vm.MaxCapacity;
        course.StartDate   = vm.StartDate;
        course.EndDate     = vm.EndDate;
        course.IsActive    = vm.IsActive;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course == null) return false;

        _context.Courses.Remove(course);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(int id)
        => await _context.Courses.AnyAsync(c => c.Id == id);

    public async Task<bool> CodeExistsAsync(string code, int? excludeId = null)
        => await _context.Courses.AnyAsync(c =>
            c.Code == code.ToUpper() && (excludeId == null || c.Id != excludeId));
}
