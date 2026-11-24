using ElearningMvc.Common;
using ElearningMvc.Models.Entities;

namespace ElearningMvc.Services.Interfaces;

public interface ITestimonialService
{
    Task<IReadOnlyList<Testimonial>> GetAllTestimonialsAsync(bool activeOnly = false, CancellationToken ct = default);
    Task<Testimonial?> GetTestimonialByIdAsync(int id, CancellationToken ct = default);
    Task<OperationResult> CreateTestimonialAsync(TestimonialVM model, CancellationToken ct = default);
    Task<OperationResult> UpdateTestimonialAsync(TestimonialVM model, CancellationToken ct = default);
    Task<OperationResult> DeleteTestimonialAsync(int id, CancellationToken ct = default);
}
