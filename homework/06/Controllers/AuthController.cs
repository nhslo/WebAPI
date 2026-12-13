using Microsoft.AspNetCore.Mvc;
using WebApiHome6.Models;
using WebApiHome6.Services;
namespace WebApiHome6.Controllers;
[ApiController]
[Route("api/auth")]
public sealed class AuthController(JwtTokenFactory tokenFactory, IWebHostEnvironment environment) : ControllerBase
{
    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        if (request.Username != "student" || request.Password != "12345") return Unauthorized(new { message = "Неверный логин или пароль." });
        var result = tokenFactory.Create(request.Username);
        return Ok(new { accessToken = result.Token, tokenType = "Bearer", expiresAtUtc = result.ExpiresAtUtc });
    }
    [HttpPost("test-expired-token")]
    public IActionResult CreateExpiredToken()
    {
        if (!environment.IsDevelopment()) return NotFound();
        var result = tokenFactory.Create("student", TimeSpan.FromSeconds(-30));
        return Ok(new { accessToken = result.Token, tokenType = "Bearer", expiresAtUtc = result.ExpiresAtUtc, note = "Только для проверки в Development." });
    }
}
