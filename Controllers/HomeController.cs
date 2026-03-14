using Microsoft.AspNetCore.Mvc;

namespace HybridAspNetApp.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}