using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using static UserStore.UserStore;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    [HttpPost("login")]
    public IActionResult Login([FromBody] GetLoginRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Name))
            return BadRequest("Name is required");

        var user = FindByName(req.Name);
        if (user == null)
            return Unauthorized("User not found");

        CurrentUser = user;
        return Ok(user);
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        CurrentUser = null;
        return Ok();
    }
}
