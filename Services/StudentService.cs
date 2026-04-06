using Microsoft.EntityFrameworkCore;
using CourseManagement.Data;
using CourseManagement.Models;
using CourseManagement.ViewModels;

namespace CourseManagement.Services;

public class StudentService : IStudentService
{
    private readonly ApplicationDbContext _context;

    public StudentService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<StudentListViewModel> GetAllAsync(
        string? search, string? sortBy, int page = 1, int pageSize = 10)
    {
        var query = _context.Students.AsQueryable();

        // Search
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.ToLower();
            query = query.Where(st =>
                st.FirstName.ToLower().Contains(s) ||
                st.LastName.ToLower().Contains(s) ||
                st.Email.ToLower().Contains(s));
        }

        // Sort
        query = sortBy switch
        {
            "name_asc"  => query.OrderBy(st => st.LastName).ThenBy(st => st.FirstName),
            "name_desc" => query.OrderByDescending(st => st.LastName),
            "email"     => query.OrderBy(st => st.Email),
            "date_desc" => query.OrderByDescending(st => st.EnrolledAt),
            "date_asc"  => query.OrderBy(st => st.EnrolledAt),
            _           => query.OrderBy(st => st.LastName)
        };

        var totalCount = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        var students = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(st => new StudentViewModel
            {
                Id         = st.Id,
                FirstName  = st.FirstName,
                LastName   = st.LastName,
                Email      = st.Email,
                Phone      = st.Phone,
                DateOfBirth = st.DateOfBirth,
                EnrolledAt = st.EnrolledAt
            })
            .ToListAsync();

        return new StudentListViewModel
        {
            Students    = students,
            Search      = search,
            SortBy      = sortBy,
            CurrentPage = page,
            TotalPages  = totalPages,
            TotalCount  = totalCount
        };
    }

    public async Task<StudentDetailsViewModel?> GetDetailsAsync(int id)
    {
        var student = await _context.Students
            .Include(s => s.Enrollments)
                .ThenInclude(e => e.Course)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (student == null) return null;

        return new StudentDetailsViewModel
        {
            Id          = student.Id,
            FirstName   = student.FirstName,
            LastName    = student.LastName,
            Email       = student.Email,
            Phone       = student.Phone,
            DateOfBirth = student.DateOfBirth,
            EnrolledAt  = student.EnrolledAt,
            Enrollments = student.Enrollments.Select(e => new StudentEnrollmentRow
            {
                EnrollmentId  = e.Id,
                CourseId      = e.CourseId,
                CourseCode    = e.Course.Code,
                CourseTitle   = e.Course.Title,
                Instructor    = e.Course.Instructor,
                Grade         = e.Grade,
                Status        = e.Status,
                EnrolledAt    = e.EnrolledAt
            }).ToList()
        };
    }

    public async Task<StudentViewModel?> GetByIdAsync(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student == null) return null;

        return new StudentViewModel
        {
            Id          = student.Id,
            FirstName   = student.FirstName,
            LastName    = student.LastName,
            Email       = student.Email,
            Phone       = student.Phone,
            DateOfBirth = student.DateOfBirth,
            EnrolledAt  = student.EnrolledAt
        };
    }

    public async Task<int> CreateAsync(StudentViewModel vm)
    {
        var student = new Student
        {
            FirstName   = vm.FirstName,
            LastName    = vm.LastName,
            Email       = vm.Email,
            Phone       = vm.Phone,
            DateOfBirth = vm.DateOfBirth,
            EnrolledAt  = vm.EnrolledAt
        };

        _context.Students.Add(student);
        await _context.SaveChangesAsync();
        return student.Id;
    }

    public async Task<bool> UpdateAsync(StudentViewModel vm)
    {
        var student = await _context.Students.FindAsync(vm.Id);
        if (student == null) return false;

        student.FirstName   = vm.FirstName;
        student.LastName    = vm.LastName;
        student.Email       = vm.Email;
        student.Phone       = vm.Phone;
        student.DateOfBirth = vm.DateOfBirth;
        student.EnrolledAt  = vm.EnrolledAt;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student == null) return false;

        _context.Students.Remove(student);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(int id)
        => await _context.Students.AnyAsync(s => s.Id == id);

    public async Task<bool> EmailExistsAsync(string email, int? excludeId = null)
        => await _context.Students.AnyAsync(s =>
            s.Email == email && (excludeId == null || s.Id != excludeId));
}
