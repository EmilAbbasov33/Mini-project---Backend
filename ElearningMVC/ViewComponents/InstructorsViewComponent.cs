using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.ViewComponents;

/// <summary>Instructor cards, shared by the home, About and Team pages.</summary>
public class InstructorsViewComponent(IInstructorService instructorService) : ViewComponent
{
    /// <param name="homePageOnly">Only instructors marked "show on home page".</param>
    /// <param name="showBio">Show the short biography under each card.</param>
    public async Task<IViewComponentResult> InvokeAsync(bool homePageOnly = false, bool showBio = false)
    {
        var ct = HttpContext.RequestAborted;
        var instructors = homePageOnly
            ? await instructorService.GetHomePageInstructorsAsync(ct)
            : await instructorService.GetAllInstructorsAsync(ct);

        ViewData["ShowBio"] = showBio;
        return View(instructors);
    }
}
