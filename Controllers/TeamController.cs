using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Controllers;

public class TeamController : Controller
{
    [HttpGet]
    public IActionResult Index() => View();
}
