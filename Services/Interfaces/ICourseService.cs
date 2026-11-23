using ElearningMvc.Common;
using ElearningMvc.Models.Entities;
using ElearningMvc.Models.InputModels;

namespace ElearningMvc.Services.Interfaces;

public interface ICourseService
{
    Task<PagedResult<Course>> GetCoursesPageAsync(int? categoryId = null, string? search = null, int page = 1, int pageSize = PagingExtensions.DefaultPageSize, bool publishedOnly = false, CancellationToken ct = default);
    Task<IEnumerable<Course>> GetPopularCoursesAsync(int count = 6, CancellationToken ct = default);
    Task<Course?> GetCourseByIdAsync(int id, CancellationToken ct = default);
    Task<Course?> GetPublishedCourseByIdAsync(int id, CancellationToken ct = default);
    Task<OperationResult> CreateCourseAsync(CourseInputModel model, CancellationToken ct = default);
    Task<OperationResult> UpdateCourseAsync(CourseInputModel model, CancellationToken ct = default);
    Task<OperationResult> DeleteCourseAsync(int id, CancellationToken ct = default);
    Task<IEnumerable<Course>> GetRelatedCoursesAsync(int courseId, int categoryId, int count = 3, CancellationToken ct = default);
}
