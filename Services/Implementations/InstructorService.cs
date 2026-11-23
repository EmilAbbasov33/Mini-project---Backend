using ElearningMvc.Common;
using ElearningMvc.Data;
using ElearningMvc.Models.Entities;
using ElearningMvc.Models.InputModels;
using ElearningMvc.Models.Mapping;
using ElearningMvc.Models.ViewModels;
using ElearningMvc.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ElearningMvc.Services.Implementations;

public class InstructorService(AppDbContext context, IFileService fileService) : IInstructorService
{
    private const string ImageFolder = "instructors";

    public async Task<IReadOnlyList<Instructor>> GetAllInstructorsAsync(CancellationToken ct = default) =>
        await context.Instructors.AsNoTracking().OrderBy(i => i.FullName).ToListAsync(ct);

    public async Task<IReadOnlyList<Instructor>> GetHomePageInstructorsAsync(CancellationToken ct = default) =>
        await context.Instructors
                     .AsNoTracking()
                     .Where(i => i.ShowOnHomePage)
                     .OrderBy(i => i.FullName)
                     .ToListAsync(ct);

    public async Task<IReadOnlyList<InstructorListItem>> GetInstructorListAsync(CancellationToken ct = default) =>
        await context.Instructors
            .OrderBy(i => i.FullName)
            .Select(i => new InstructorListItem(
                i.Id, i.FullName, i.Designation, i.ImageUrl, i.FacebookUrl, i.TwitterUrl, i.InstagramUrl, i.Courses.Count, i.ShowOnHomePage))
            .ToListAsync(ct);

    public async Task<Instructor?> GetInstructorByIdAsync(int id, CancellationToken ct = default) =>
        await context.Instructors.AsNoTracking().FirstOrDefaultAsync(i => i.Id == id, ct);

    public async Task<OperationResult> CreateInstructorAsync(InstructorInputModel model, CancellationToken ct = default)
    {
        using var image = await ImageReplacement.BeginAsync(fileService, model.ImageFile, currentUrl: null, ImageFolder, ct);
        var instructor = new Instructor { ImageUrl = image.Url };
        model.ApplyTo(instructor);

        context.Instructors.Add(instructor);
        await context.SaveChangesAsync(ct);
        image.Commit();
        return OperationResult.Success();
    }

    public async Task<OperationResult> UpdateInstructorAsync(InstructorInputModel model, CancellationToken ct = default)
    {
        var instructor = await context.Instructors.FirstOrDefaultAsync(i => i.Id == model.Id, ct);
        if (instructor == null) return OperationResult.NotFound("Təlimçi tapılmadı.");

        using var image = await ImageReplacement.BeginAsync(fileService, model.ImageFile, instructor.ImageUrl, ImageFolder, ct);
        instructor.ImageUrl = image.Url;
        model.ApplyTo(instructor);

        await context.SaveChangesAsync(ct);
        image.Commit();
        return OperationResult.Success();
    }

    public async Task<OperationResult> DeleteInstructorAsync(int id, CancellationToken ct = default)
    {
        var instructor = await context.Instructors.FirstOrDefaultAsync(i => i.Id == id, ct);
        if (instructor == null || await context.Courses.AnyAsync(c => c.InstructorId == id, ct))
        {
            return OperationResult.Failure("Təlimçi silinə bilməz (təyin olunmuş kurslar mövcuddur və ya tapılmadı).");
        }

        context.Instructors.Remove(instructor);
        await context.SaveChangesAsync(ct);
        fileService.DeleteFile(instructor.ImageUrl);
        return OperationResult.Success();
    }
}
