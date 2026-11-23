using ElearningMvc.Common;
using ElearningMvc.Data;
using ElearningMvc.Models.Entities;
using ElearningMvc.Models.InputModels;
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

    public async Task<OperationResult> CreateTestimonialAsync(TestimonialInputModel model, CancellationToken ct = default)
    {
        using var image = await ImageReplacement.BeginAsync(fileService, model.ImageFile, currentUrl: null, ImageFolder, ct);
        var testimonial = new Testimonial { ImageUrl = image.Url };
        model.ApplyTo(testimonial);

        context.Testimonials.Add(testimonial);
        await context.SaveChangesAsync(ct);
        image.Commit();
        return OperationResult.Success();
    }

    public async Task<OperationResult> UpdateTestimonialAsync(TestimonialInputModel model, CancellationToken ct = default)
    {
        var testimonial = await context.Testimonials.FirstOrDefaultAsync(t => t.Id == model.Id, ct);
        if (testimonial == null) return OperationResult.NotFound("Rəy tapılmadı.");

        using var image = await ImageReplacement.BeginAsync(fileService, model.ImageFile, testimonial.ImageUrl, ImageFolder, ct);
        testimonial.ImageUrl = image.Url;
        model.ApplyTo(testimonial);

        await context.SaveChangesAsync(ct);
        image.Commit();
        return OperationResult.Success();
    }

    public async Task<OperationResult> DeleteTestimonialAsync(int id, CancellationToken ct = default)
    {
        var testimonial = await context.Testimonials.FirstOrDefaultAsync(t => t.Id == id, ct);
        if (testimonial == null) return OperationResult.NotFound("Rəy tapılmadı.");

        context.Testimonials.Remove(testimonial);
        await context.SaveChangesAsync(ct);
        fileService.DeleteFile(testimonial.ImageUrl);
        return OperationResult.Success();
    }
}
