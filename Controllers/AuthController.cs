using Microsoft.AspNetCore.Mvc;
using WellMonitoringPractice.Auth;

namespace WellMonitoringPractice.Controllers;

public record LoginRequest(string Login, string Password);

[ApiController]
[Route("api/auth")]
public class AuthController(LoginService service) : ControllerBase
{
    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        var token = service.GetToken(request.Login, request.Password);
        return token == null ? Unauthorized() : Ok(new { token });
    }
}
