using ElearningMvc.Data;
using ElearningMvc.Models.Entities;
using ElearningMvc.Models.Mapping;
using ElearningMvc.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ElearningMvc.Services.Implementations;

public class TestimonialService(AppDbContext context, IFileService fileService) : ITestimonialService
{
    private const string ImageFolder = "testimonials";

    public async Task<IReadOnlyList<Testimonial>> GetAllTestimonialsAsync(bool activeOnly = false, CancellationToken ct = default)
    {
        var query = context.Testimonials.AsNoTracking();
        if (activeOnly)
        {
            query = query.Where(t => t.IsActive);
        }

        return await query.OrderByDescending(t => t.CreatedAt).ToListAsync(ct);
    }

    public async Task<Testimonial?> GetTestimonialByIdAsync(int id, CancellationToken ct = default) =>
        await context.Testimonials.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, ct);

    public async Task<OperationResult> CreateTestimonialAsync(TestimonialVM model, CancellationToken ct = default)
    {
        var testimonial = new Testimonial();
        model.ApplyTo(testimonial);

        // Picked from a course review: name, text and photo come from that review, not from the posted fields.
        var source = model.SourceReviewId is int reviewId
            ? await context.CourseReviews
                .AsNoTracking()
                .Where(r => r.Id == reviewId && r.IsApproved)
                .Select(r => new { r.AppUser!.FullName, r.Comment, r.AppUser.ProfilePictureUrl, r.AppUser.Occupation, r.AppUser.JobTitle })
                .FirstOrDefaultAsync(ct)
            : null;

        if (source != null)
        {
            testimonial.ClientName = source.FullName;
            testimonial.Comment = source.Comment;
            testimonial.Profession = OccupationLabels.Describe(source.Occupation, source.JobTitle) ?? OccupationLabels.Unspecified;
            model.ImageFile = null;

            // A student's own upload is copied, so deleting the testimonial never removes the student's photo.
            testimonial.ImageUrl = source.ProfilePictureUrl != null && source.ProfilePictureUrl.StartsWith("uploads/", StringComparison.OrdinalIgnoreCase)
                ? fileService.CopyFile(source.ProfilePictureUrl, ImageFolder)
                : source.ProfilePictureUrl;
        }

        context.Testimonials.Add(testimonial);

        await ImageReplacement.SaveWithImageAsync(
            fileService, model.ImageFile, currentUrl: testimonial.ImageUrl, ImageFolder,
            url => testimonial.ImageUrl = url, () => context.SaveChangesAsync(ct), ct);
        return OperationResult.Success();
    }

    public async Task<OperationResult> UpdateTestimonialAsync(TestimonialVM model, CancellationToken ct = default)
    {
        var testimonial = await context.Testimonials.FindAsync([model.Id], ct);
        if (testimonial == null) return OperationResult.NotFound("Rəy tapılmadı.");

        model.ApplyTo(testimonial);
        await ImageReplacement.SaveWithImageAsync(
            fileService, model.ImageFile, testimonial.ImageUrl, ImageFolder,
            url => testimonial.ImageUrl = url, () => context.SaveChangesAsync(ct), ct);
        return OperationResult.Success();
    }

    public async Task<OperationResult> DeleteTestimonialAsync(int id, CancellationToken ct = default)
    {
        var testimonial = await context.Testimonials.FindAsync([id], ct);
        if (testimonial == null) return OperationResult.NotFound("Rəy tapılmadı.");

        context.Testimonials.Remove(testimonial);
        await context.SaveChangesAsync(ct);
        fileService.DeleteFile(testimonial.ImageUrl);
        return OperationResult.Success();
    }
}
