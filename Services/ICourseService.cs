using CourseManagement.ViewModels;

namespace CourseManagement.Services;

public interface ICourseService
{
    Task<CourseListViewModel> GetAllAsync(string? search, string? sortBy, bool? activeOnly, int page, int pageSize);
    Task<CourseDetailsViewModel?> GetDetailsAsync(int id);
    Task<CourseViewModel?> GetByIdAsync(int id);
    Task<int> CreateAsync(CourseViewModel vm);
    Task<bool> UpdateAsync(CourseViewModel vm);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<bool> CodeExistsAsync(string code, int? excludeId = null);
}
