using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Controllers;

public class TestimonialController : Controller
{
    [HttpGet]
    public IActionResult Index() => View();
}
