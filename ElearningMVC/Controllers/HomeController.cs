using System.Security.Claims;
using System.Diagnostics;
using ElearningMvc.Models;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Controllers;

public class HomeController(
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

        await contactService.SendMessageAsync(model, User.FindFirstValue(ClaimTypes.NameIdentifier), ct);
        this.FlashSuccess("Mesajınız uğurla göndərildi! Ən qısa zamanda sizinlə əlaqə saxlayacağıq.");
        return RedirectToAction(nameof(Contact));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View(CreateErrorModel());

    /// <summary>Re-executed by the status code middleware for empty 4xx/5xx responses (the original status is kept).</summary>
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Status(int code) => code switch
    {
        404 => View("NotFound"),
        403 => View("~/Views/Account/AccessDenied.cshtml"),
        _ => View("Error", CreateErrorModel())
    };

    private ErrorVM CreateErrorModel() =>
        new() { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier };
}
