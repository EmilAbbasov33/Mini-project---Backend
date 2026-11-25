using System.Diagnostics;
using ElearningMvc.Models;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Controllers;

public class HomeController(
    ICategoryService categoryService,
    ICourseService courseService,
    IContactService contactService,
    ISiteSettingsService siteSettingsService,
    ISliderService sliderService,
    IFeatureCardService featureCardService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var model = new HomeVM
        {
            Sliders = await sliderService.GetActiveAsync(ct),
            FeatureCards = await featureCardService.GetActiveAsync(ct),
            Categories = await categoryService.GetAllCategoriesAsync(activeOnly: true, ct),
            PopularCourses = await courseService.GetPopularCoursesAsync(count: 6, ct),
            Settings = await siteSettingsService.GetAsync(ct)
        };

        return View(model);
    }

    [HttpGet]
    public IActionResult About() => View();

    [HttpGet]
    public IActionResult Contact()
    {
        return View(new ContactVM());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Contact(ContactVM model, CancellationToken ct)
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
        return View(new ErrorVM { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
