using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.ViewComponents;

/// <summary>"Courses Categories" image grid from the template, shared by the home and courses pages.</summary>
public class CategoriesViewComponent(ICategoryService categoryService) : ViewComponent
{
    /// <summary>The template's grid has four slots.</summary>
    private const int SlotCount = 4;

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var categories = await categoryService.GetShowcaseCategoriesAsync(SlotCount, HttpContext.RequestAborted);
        return View(categories);
    }
}
