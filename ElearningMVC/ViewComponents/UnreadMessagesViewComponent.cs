using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.ViewComponents;

/// <summary>Badge with the number of unread contact messages, shown in the admin menu.</summary>
public class UnreadMessagesViewComponent(IContactService contactService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var count = await contactService.GetUnreadCountAsync(HttpContext.RequestAborted);
        return View(count);
    }
}
