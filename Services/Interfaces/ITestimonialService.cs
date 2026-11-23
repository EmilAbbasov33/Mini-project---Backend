using ElearningMvc.Common;
using ElearningMvc.Models.Entities;
using ElearningMvc.Models.InputModels;

namespace ElearningMvc.Services.Interfaces;

public interface ITestimonialService
{
    Task<IReadOnlyList<Testimonial>> GetAllTestimonialsAsync(bool activeOnly = false, CancellationToken ct = default);
    Task<Testimonial?> GetTestimonialByIdAsync(int id, CancellationToken ct = default);
    Task<OperationResult> CreateTestimonialAsync(TestimonialInputModel model, CancellationToken ct = default);
    Task<OperationResult> UpdateTestimonialAsync(TestimonialInputModel model, CancellationToken ct = default);
    Task<OperationResult> DeleteTestimonialAsync(int id, CancellationToken ct = default);
}
