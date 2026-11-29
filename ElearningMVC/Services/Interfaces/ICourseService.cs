using ElearningMvc.Models.Entities;

namespace ElearningMvc.Services.Interfaces;

public interface ICourseService
{
    Task<PagedResult<Course>> GetCoursesPageAsync(int? categoryId = null, string? search = null, int page = 1, int pageSize = PagingExtensions.DefaultPageSize, bool publishedOnly = false, CancellationToken ct = default);
    Task<IReadOnlyList<Course>> GetPopularCoursesAsync(int count = 6, CancellationToken ct = default);
    Task<Course?> GetCourseByIdAsync(int id, CancellationToken ct = default);
    Task<Course?> GetPublishedCourseByIdAsync(int id, CancellationToken ct = default);
    Task<OperationResult> CreateCourseAsync(CourseVM model, CancellationToken ct = default);
    Task<OperationResult> UpdateCourseAsync(CourseVM model, CancellationToken ct = default);
    Task<OperationResult> DeleteCourseAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Course>> GetRelatedCoursesAsync(int courseId, int categoryId, int count = 3, CancellationToken ct = default);

    /// <summary>The admin course table: filters, one page and the counters (categories are added by the caller).</summary>
    Task<AdminCourseListVM> GetAdminListAsync(string? visibility, string? search, int? categoryId, int page, CancellationToken ct = default);

    /// <summary>How many enrollment rows a course has and how many of them count as students.</summary>
    Task<(int Enrollments, int Students)> GetEnrollmentStatsAsync(int courseId, CancellationToken ct = default);

    /// <summary>Every course as an id/title pair, ordered by title, for the admin filter dropdowns.</summary>
    Task<IReadOnlyList<CourseOptionVM>> GetOptionsAsync(CancellationToken ct = default);
}
