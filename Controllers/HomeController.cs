using ElearningMvc.Extensions;
using System.Diagnostics;
using ElearningMvc.Models;
using ElearningMvc.Models.InputModels;
using ElearningMvc.Models.ViewModels;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Controllers;

public class HomeController(
    ICategoryService categoryService,
    ICourseService courseService,
    IInstructorService instructorService,
    ITestimonialService testimonialService,
    IContactService contactService,
    ISiteSettingsService siteSettingsService,
    ISliderService sliderService,
    IFeatureCardService featureCardService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var model = new HomeIndexViewModel
        {
            Sliders = await sliderService.GetActiveAsync(ct),
            FeatureCards = await featureCardService.GetActiveAsync(ct),
            Categories = await categoryService.GetAllCategoriesAsync(activeOnly: true, ct),
            PopularCourses = await courseService.GetPopularCoursesAsync(count: 6, ct),
            Instructors = await instructorService.GetHomePageInstructorsAsync(ct),
            Testimonials = await testimonialService.GetAllTestimonialsAsync(activeOnly: true, ct),
            Settings = await siteSettingsService.GetAsync(ct)
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> About(CancellationToken ct)
    {
        var instructors = await instructorService.GetAllInstructorsAsync(ct);
        return View(instructors);
    }

    [HttpGet]
    public IActionResult Contact()
    {
        return View(new ContactMessageInputModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Contact(ContactMessageInputModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await contactService.SendMessageAsync(model, ct);
        this.FlashSuccess("Mesajınız uğurla göndərildi! Ən qısa zamanda sizinlə əlaqə saxlayacağıq.");
        return RedirectToAction(nameof(Contact));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
