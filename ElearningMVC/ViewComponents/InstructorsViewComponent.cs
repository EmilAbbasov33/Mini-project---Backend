using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.ViewComponents;

/// <summary>Instructor cards, shared by the home, About and Team pages.</summary>
public class InstructorsViewComponent(IInstructorService instructorService) : ViewComponent
{
    /// <param name="homePageOnly">Only instructors marked "show on home page".</param>
    /// <param name="showBio">Show the short biography under each card.</param>
    /// <param name="subtitle">Small section eyebrow label.</param>
    /// <param name="sectionTitle">Section heading displayed when instructors exist or empty state is shown.</param>
    /// <param name="showEmptyState">Render an empty-state placeholder instead of hiding the section when empty.</param>
    public async Task<IViewComponentResult> InvokeAsync(
        bool homePageOnly = false,
        bool showBio = false,
        string subtitle = "Müəllimlərimiz",
        string sectionTitle = "Təcrübəli Təlimçilər",
        bool showEmptyState = false)
    {
        var ct = HttpContext.RequestAborted;
        var instructors = homePageOnly
            ? await instructorService.GetHomePageInstructorsAsync(ct)
            : await instructorService.GetAllInstructorsAsync(ct);

        ViewData["ShowBio"] = showBio;
        ViewData["SectionSubtitle"] = subtitle;
        ViewData["SectionTitle"] = sectionTitle;
        ViewData["ShowEmptyState"] = showEmptyState;
        return View(instructors);
    }
}
