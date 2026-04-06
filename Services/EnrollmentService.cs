using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CourseManagement.Data;
using CourseManagement.Models;
using CourseManagement.ViewModels;

namespace CourseManagement.Services;

public class EnrollmentService : IEnrollmentService
{
    private readonly ApplicationDbContext _context;

    public EnrollmentService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<EnrollmentListViewModel> GetAllAsync(
        string? search, string? statusFilter, int page = 1, int pageSize = 10)
    {
        var query = _context.Enrollments
            .Include(e => e.Student)
            .Include(e => e.Course)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.ToLower();
            query = query.Where(e =>
                e.Student.FirstName.ToLower().Contains(s) ||
                e.Student.LastName.ToLower().Contains(s) ||
                e.Course.Title.ToLower().Contains(s) ||
                e.Course.Code.ToLower().Contains(s));
        }

        if (!string.IsNullOrWhiteSpace(statusFilter) &&
            Enum.TryParse<EnrollmentStatus>(statusFilter, out var status))
        {
            query = query.Where(e => e.Status == status);
        }

        query = query.OrderByDescending(e => e.EnrolledAt);

        var totalCount = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        var enrollments = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(e => new EnrollmentListRow
            {
                Id              = e.Id,
                StudentFullName = $"{e.Student.FirstName} {e.Student.LastName}",
                StudentEmail    = e.Student.Email,
                CourseTitle     = e.Course.Title,
                CourseCode      = e.Course.Code,
                Grade           = e.Grade,
                Status          = e.Status,
                EnrolledAt      = e.EnrolledAt
            })
            .ToListAsync();

        return new EnrollmentListViewModel
        {
            Enrollments   = enrollments,
            Search        = search,
            StatusFilter  = statusFilter,
            CurrentPage   = page,
            TotalPages    = totalPages,
            TotalCount    = totalCount
        };
    }

    public async Task<EnrollmentViewModel?> GetByIdAsync(int id)
    {
        var e = await _context.Enrollments.FindAsync(id);
        if (e == null) return null;

        return new EnrollmentViewModel
        {
            Id         = e.Id,
            StudentId  = e.StudentId,
            CourseId   = e.CourseId,
            Grade      = e.Grade,
            Notes      = e.Notes,
            Status     = e.Status,
            EnrolledAt = e.EnrolledAt
        };
    }

    public async Task<int> CreateAsync(EnrollmentViewModel vm)
    {
        var enrollment = new Enrollment
        {
            StudentId  = vm.StudentId,
            CourseId   = vm.CourseId,
            Grade      = vm.Grade,
            Notes      = vm.Notes,
            Status     = vm.Status,
            EnrolledAt = vm.EnrolledAt
        };

        _context.Enrollments.Add(enrollment);
        await _context.SaveChangesAsync();
        return enrollment.Id;
    }

    public async Task<bool> UpdateAsync(EnrollmentViewModel vm)
    {
        var enrollment = await _context.Enrollments.FindAsync(vm.Id);
        if (enrollment == null) return false;

        enrollment.StudentId  = vm.StudentId;
        enrollment.CourseId   = vm.CourseId;
        enrollment.Grade      = vm.Grade;
        enrollment.Notes      = vm.Notes;
        enrollment.Status     = vm.Status;
        enrollment.EnrolledAt = vm.EnrolledAt;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var enrollment = await _context.Enrollments.FindAsync(id);
        if (enrollment == null) return false;

        _context.Enrollments.Remove(enrollment);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(int id)
        => await _context.Enrollments.AnyAsync(e => e.Id == id);

    public async Task<bool> DuplicateExistsAsync(int studentId, int courseId, int? excludeId = null)
        => await _context.Enrollments.AnyAsync(e =>
            e.StudentId == studentId &&
            e.CourseId == courseId &&
            (excludeId == null || e.Id != excludeId));

    public async Task PopulateDropdownsAsync(EnrollmentViewModel vm)
    {
        var students = await _context.Students
            .OrderBy(s => s.LastName)
            .Select(s => new { s.Id, Name = $"{s.LastName}, {s.FirstName}" })
            .ToListAsync();

        var courses = await _context.Courses
            .Where(c => c.IsActive)
            .OrderBy(c => c.Title)
            .Select(c => new { c.Id, Name = $"{c.Code} — {c.Title}" })
            .ToListAsync();

        vm.StudentOptions = new SelectList(students, "Id", "Name", vm.StudentId);
        vm.CourseOptions  = new SelectList(courses,  "Id", "Name", vm.CourseId);
    }
}
