using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Helpers.Extensions;

public static class AdminAsideExtensions
{
    public const string ViewDataKey = "AdminAsideCard";

    public static void SetAside(this Controller controller, AsideCardVM aside) =>
        controller.ViewData[ViewDataKey] = aside;
}
