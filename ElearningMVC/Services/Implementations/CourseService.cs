using ElearningMvc.Data;
using ElearningMvc.Models.Entities;
using ElearningMvc.Models.Mapping;
using ElearningMvc.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ElearningMvc.Services.Implementations;

public class CourseService(AppDbContext context, IFileService fileService) : ICourseService
{
    private const string ImageFolder = "courses";

    /// <summary>Read-only courses with category and instructors; <paramref name="publishedOnly"/> = visible on the site.</summary>
    private IQueryable<Course> Courses(bool publishedOnly)
    {
        var query = context.Courses.Include(c => c.Category).Include(c => c.Instructors).AsNoTracking();
        return publishedOnly ? query.Where(c => c.IsPublished && c.Category!.IsActive) : query;
    }

    public async Task<PagedResult<Course>> GetCoursesPageAsync(
        int? categoryId = null, string? search = null, int page = 1, int pageSize = PagingExtensions.DefaultPageSize, bool publishedOnly = false, CancellationToken ct = default)
    {
        var query = Courses(publishedOnly);

        if (categoryId.HasValue && categoryId.Value > 0)
        {
            query = query.Where(c => c.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            query = query.Where(c => c.Title.Contains(s) || c.Description.Contains(s));
        }

        return await query
            .OrderByDescending(c => c.CreatedAt)
            .ThenByDescending(c => c.Id)
            .ToPagedResultAsync(page, pageSize, ct);
    }

    public async Task<IEnumerable<Course>> GetPopularCoursesAsync(int count = 6, CancellationToken ct = default) =>
        await Courses(publishedOnly: true).Where(c => c.IsPopular).OrderByDescending(c => c.Rating).Take(count).ToListAsync(ct);

    public Task<Course?> GetCourseByIdAsync(int id, CancellationToken ct = default) =>
        Courses(publishedOnly: false).FirstOrDefaultAsync(c => c.Id == id, ct);

    public Task<Course?> GetPublishedCourseByIdAsync(int id, CancellationToken ct = default) =>
        Courses(publishedOnly: true).FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<OperationResult> CreateCourseAsync(CourseVM model, CancellationToken ct = default)
    {
        var (referenceError, instructors) = await ResolveReferencesAsync(model, ct);
        if (referenceError != null) return OperationResult.Failure(referenceError);

        var course = new Course();
        model.ApplyTo(course);
        foreach (var instructor in instructors)
        {
            course.Instructors.Add(instructor);
        }

        context.Courses.Add(course);

        await ImageReplacement.SaveWithImageAsync(
            fileService, model.ImageFile, currentUrl: null, ImageFolder,
            url => course.ImageUrl = url, () => context.SaveChangesAsync(ct), ct);
        return OperationResult.Success();
    }

    public async Task<OperationResult> UpdateCourseAsync(CourseVM model, CancellationToken ct = default)
    {
        var course = await context.Courses.Include(c => c.Instructors).FirstOrDefaultAsync(c => c.Id == model.Id, ct);
        if (course == null) return OperationResult.NotFound("Kurs tapılmadı.");

        var (referenceError, instructors) = await ResolveReferencesAsync(model, ct);
        if (referenceError != null) return OperationResult.Failure(referenceError);

        model.ApplyTo(course);
        SyncInstructors(course, instructors);
        await ImageReplacement.SaveWithImageAsync(
            fileService, model.ImageFile, course.ImageUrl, ImageFolder,
            url => course.ImageUrl = url, () => context.SaveChangesAsync(ct), ct);
        return OperationResult.Success();
    }

    public async Task<OperationResult> DeleteCourseAsync(int id, CancellationToken ct = default)
    {
        var course = await context.Courses.FindAsync([id], ct);
        if (course == null) return OperationResult.NotFound("Kurs tapılmadı.");

        context.Courses.Remove(course);
        await context.SaveChangesAsync(ct);
        fileService.DeleteFile(course.ImageUrl);
        return OperationResult.Success();
    }

    public async Task<IEnumerable<Course>> GetRelatedCoursesAsync(int courseId, int categoryId, int count = 3, CancellationToken ct = default) =>
        await Courses(publishedOnly: true)
            .Where(c => c.Id != courseId && c.CategoryId == categoryId)
            .OrderByDescending(c => c.Rating)
            .Take(count)
            .ToListAsync(ct);

    public async Task<AdminCourseListVM> GetAdminListAsync(
        string? visibility, string? search, int? categoryId, int page, CancellationToken ct = default)
    {
        var normalizedVis = visibility is "published" or "hidden" ? visibility : "all";
        var query = Courses(publishedOnly: false);
        query = normalizedVis switch
        {
            "published" => query.Where(c => c.IsPublished),
            "hidden" => query.Where(c => !c.IsPublished),
            _ => query
        };

        if (categoryId is > 0)
            query = query.Where(c => c.CategoryId == categoryId.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            query = query.Where(c =>
                c.Title.Contains(s) ||
                c.Description.Contains(s) ||
                c.Instructors.Any(i => i.FullName.Contains(s)));
        }

        var allCount = await context.Courses.CountAsync(ct);
        var publishedCount = await context.Courses.CountAsync(c => c.IsPublished, ct);

        // The course with the most students also gives the scale of the student bars.
        var top = await context.Courses
            .OrderByDescending(c => c.StudentCount)
            .ThenBy(c => c.Id)
            .Select(c => new { c.Title, c.StudentCount })
            .FirstOrDefaultAsync(ct);

        return new AdminCourseListVM
        {
            Courses = await query
                .OrderByDescending(c => c.CreatedAt)
                .ThenByDescending(c => c.Id)
                .ToPagedResultAsync(page, pageSize: 20, ct),
            Visibility = normalizedVis,
            Search = search,
            CategoryId = categoryId,
            AllCount = allCount,
            PublishedCount = publishedCount,
            HiddenCount = allCount - publishedCount,
            MaxStudents = Math.Max(top?.StudentCount ?? 0, 1),
            TopCourse = top is null ? null : (top.Title, top.StudentCount)
        };
    }

    public async Task<(int Enrollments, int Students)> GetEnrollmentStatsAsync(int courseId, CancellationToken ct = default) =>
        (await context.Enrollments.CountAsync(e => e.CourseId == courseId, ct),
         await context.Courses.Where(c => c.Id == courseId).Select(c => c.StudentCount).FirstOrDefaultAsync(ct));

    public async Task<IReadOnlyList<CourseOptionVM>> GetOptionsAsync(CancellationToken ct = default) =>
        await context.Courses.OrderBy(c => c.Title).Select(c => new CourseOptionVM(c.Id, c.Title)).ToListAsync(ct);

    /// <summary>Checks the category and loads the chosen instructors (all of them must exist).</summary>
    private async Task<(string? Error, List<Instructor> Instructors)> ResolveReferencesAsync(CourseVM model, CancellationToken ct)
    {
        if (!await context.Categories.AnyAsync(c => c.Id == model.CategoryId, ct))
            return ("Seçilmiş kateqoriya mövcud deyil.", []);

        var ids = model.InstructorIds.Distinct().ToList();
        var instructors = await context.Instructors.Where(i => ids.Contains(i.Id)).ToListAsync(ct);
        if (ids.Count == 0 || instructors.Count != ids.Count)
            return ("Seçilmiş təlimçi mövcud deyil.", []);

        return (null, instructors);
    }

    /// <summary>Makes the course's instructors equal to <paramref name="selected"/>, touching only what changed.</summary>
    private static void SyncInstructors(Course course, List<Instructor> selected)
    {
        var selectedIds = selected.Select(i => i.Id).ToHashSet();

        foreach (var removed in course.Instructors.Where(i => !selectedIds.Contains(i.Id)).ToList())
        {
            course.Instructors.Remove(removed);
        }

        var currentIds = course.Instructors.Select(i => i.Id).ToHashSet();
        foreach (var added in selected.Where(i => !currentIds.Contains(i.Id)))
        {
            course.Instructors.Add(added);
        }
    }
}