using ElearningMvc.Common;
using ElearningMvc.Data;
using ElearningMvc.Models.Entities;
using ElearningMvc.Models.InputModels;
using ElearningMvc.Models.Mapping;
using ElearningMvc.Services;
using ElearningMvc.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ElearningMvc.Services.Implementations;

public class CourseService(AppDbContext context, IFileService fileService) : ICourseService
{
    private const string ImageFolder = "courses";

    private static IQueryable<Course> Published(IQueryable<Course> q) =>
        q.Where(c => c.IsPublished && c.Category!.IsActive);

    public async Task<PagedResult<Course>> GetCoursesPageAsync(
        int? categoryId = null, string? search = null, int page = 1, int pageSize = PagingExtensions.DefaultPageSize, bool publishedOnly = false, CancellationToken ct = default)
    {
        var query = context.Courses
                           .Include(c => c.Category)
                           .Include(c => c.Instructor)
                           .AsNoTracking();

        if (publishedOnly)
        {
            query = Published(query);
        }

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

    public async Task<IEnumerable<Course>> GetPopularCoursesAsync(int count = 6, CancellationToken ct = default)
    {
        return await Published(context.Courses)
                            .Include(c => c.Category)
                            .Include(c => c.Instructor)
                            .AsNoTracking()
                            .Where(c => c.IsPopular)
                            .OrderByDescending(c => c.Rating)
                            .Take(count)
                            .ToListAsync(ct);
    }

    public async Task<Course?> GetCourseByIdAsync(int id, CancellationToken ct = default)
    {
        return await context.Courses
                            .Include(c => c.Category)
                            .Include(c => c.Instructor)
                            .AsNoTracking()
                            .FirstOrDefaultAsync(c => c.Id == id, ct);
    }

    public async Task<Course?> GetPublishedCourseByIdAsync(int id, CancellationToken ct = default)
    {
        return await Published(context.Courses)
                            .Include(c => c.Category)
                            .Include(c => c.Instructor)
                            .AsNoTracking()
                            .FirstOrDefaultAsync(c => c.Id == id, ct);
    }

    public async Task<OperationResult> CreateCourseAsync(CourseInputModel model, CancellationToken ct = default)
    {
        var referenceError = await ValidateReferencesAsync(model, ct);
        if (referenceError != null) return OperationResult.Failure(referenceError);

        using var image = await ImageReplacement.BeginAsync(fileService, model.ImageFile, currentUrl: null, ImageFolder, ct);

        var course = new Course { ImageUrl = image.Url };
        model.ApplyTo(course);

        context.Courses.Add(course);
        await context.SaveChangesAsync(ct);
        image.Commit();
        return OperationResult.Success();
    }

    public async Task<OperationResult> UpdateCourseAsync(CourseInputModel model, CancellationToken ct = default)
    {
        var course = await context.Courses.FirstOrDefaultAsync(c => c.Id == model.Id, ct);
        if (course == null) return OperationResult.NotFound("Kurs tapılmadı.");

        var referenceError = await ValidateReferencesAsync(model, ct);
        if (referenceError != null) return OperationResult.Failure(referenceError);

        using var image = await ImageReplacement.BeginAsync(fileService, model.ImageFile, course.ImageUrl, ImageFolder, ct);
        course.ImageUrl = image.Url;

        model.ApplyTo(course);

        await context.SaveChangesAsync(ct);
        image.Commit();
        return OperationResult.Success();
    }

    public async Task<OperationResult> DeleteCourseAsync(int id, CancellationToken ct = default)
    {
        var course = await context.Courses.FirstOrDefaultAsync(c => c.Id == id, ct);
        if (course == null) return OperationResult.NotFound("Kurs tapılmadı.");

        context.Courses.Remove(course);
        await context.SaveChangesAsync(ct);
        fileService.DeleteFile(course.ImageUrl);
        return OperationResult.Success();
    }

    public async Task<IEnumerable<Course>> GetRelatedCoursesAsync(int courseId, int categoryId, int count = 3, CancellationToken ct = default)
    {
        return await Published(context.Courses)
                            .Include(c => c.Category)
                            .Include(c => c.Instructor)
                            .AsNoTracking()
                            .Where(c => c.Id != courseId && c.CategoryId == categoryId)
                            .OrderByDescending(c => c.Rating)
                            .Take(count)
                            .ToListAsync(ct);
    }

    private async Task<string?> ValidateReferencesAsync(CourseInputModel model, CancellationToken ct)
    {
        if (!await context.Categories.AnyAsync(c => c.Id == model.CategoryId, ct))
            return "Seçilmiş kateqoriya mövcud deyil.";

        if (!await context.Instructors.AnyAsync(i => i.Id == model.InstructorId, ct))
            return "Seçilmiş müəllim mövcud deyil.";

        return null;
    }
}
