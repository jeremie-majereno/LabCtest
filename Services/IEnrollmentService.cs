using CourseManagement.ViewModels;

namespace CourseManagement.Services;

public interface IEnrollmentService
{
    Task<EnrollmentListViewModel> GetAllAsync(string? search, string? statusFilter, int page, int pageSize);
    Task<EnrollmentViewModel?> GetByIdAsync(int id);
    Task<int> CreateAsync(EnrollmentViewModel vm);
    Task<bool> UpdateAsync(EnrollmentViewModel vm);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<bool> DuplicateExistsAsync(int studentId, int courseId, int? excludeId = null);
    Task PopulateDropdownsAsync(EnrollmentViewModel vm);
}
