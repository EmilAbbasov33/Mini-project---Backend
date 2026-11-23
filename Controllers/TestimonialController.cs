using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Controllers;

public class TestimonialController(ITestimonialService testimonialService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var testimonials = await testimonialService.GetAllTestimonialsAsync(activeOnly: true, ct);
        return View(testimonials);
    }
}
