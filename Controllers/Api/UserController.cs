using Microsoft.AspNetCore.Mvc;

namespace HybridAspNetApp.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    [HttpGet]
    public object Get()
    {
        return new { name = "Shawon", role = "Developer" };
    }
}