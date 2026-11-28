using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.ViewComponents;

/// <summary>Site footer: contacts, social links, copyright and newsletter text from the site settings.</summary>
public class FooterViewComponent(ISiteSettingsService siteSettingsService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var settings = await siteSettingsService.GetAsync(HttpContext.RequestAborted);
        return View(settings);
    }
}
