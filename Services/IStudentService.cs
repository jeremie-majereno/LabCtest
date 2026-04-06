using CourseManagement.ViewModels;

namespace CourseManagement.Services;

public interface IStudentService
{
    Task<StudentListViewModel> GetAllAsync(string? search, string? sortBy, int page, int pageSize);
    Task<StudentDetailsViewModel?> GetDetailsAsync(int id);
    Task<StudentViewModel?> GetByIdAsync(int id);
    Task<int> CreateAsync(StudentViewModel vm);
    Task<bool> UpdateAsync(StudentViewModel vm);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<bool> EmailExistsAsync(string email, int? excludeId = null);
}
