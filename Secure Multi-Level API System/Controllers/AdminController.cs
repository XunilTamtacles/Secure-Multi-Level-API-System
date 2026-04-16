using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Secure_Multi_Level_API_System.Utils;

namespace Secure_Multi_Level_API_System.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
[EnableRateLimiting("AdminPolicy")]
public class AdminController : ControllerBase
{
    [HttpGet("users")]
    public IActionResult GetUsers()
    {
        return Ok(SampleData.MockData.Users.Select(u => new { u.Id, u.Username, u.Role }));
    }

    [HttpDelete("users/{id:int}")]
    public IActionResult DeleteUser(int id)
    {
        var user = SampleData.MockData.Users.FirstOrDefault(u => u.Id == id);
        if (user is null)
        {
            return NotFound(new { message = "User not found." });
        }

        SampleData.MockData.Users.Remove(user);
        return Ok(new { message = "User deleted successfully." });
    }
}