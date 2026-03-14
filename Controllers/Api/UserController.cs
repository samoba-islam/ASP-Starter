using HybridAspNetApp.Data;
using HybridAspNetApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace HybridAspNetApp.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly AppDbContext _db;

    public UserController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    public IActionResult CreateUser([FromBody] User user)
    {
        _db.Users.Add(user);
        _db.SaveChanges();

        return Ok(user);
    }
}
