using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.ViewComponents;

/// <summary>Active testimonials carousel items, shared by the home and Testimonial pages.</summary>
public class TestimonialsViewComponent(ITestimonialService testimonialService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var testimonials = await testimonialService.GetAllTestimonialsAsync(activeOnly: true, HttpContext.RequestAborted);
        return View(testimonials);
    }
}
