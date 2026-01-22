using Microsoft.AspNetCore.Mvc;
using UrlShortener.Api.Models.DTOs;
using UrlShortener.Api.Services;

namespace UrlShortener.Api.Controllers;

/// <summary>
/// Контролер аутентифікації.
/// Обробляє логін та реєстрацію користувачів.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// POST /api/auth/login
    /// Авторизує користувача та повертає JWT токен.
    /// </summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _authService.LoginAsync(request);

        if (result == null)
            return Unauthorized(new { message = "Invalid username or password" });

        return Ok(result);
    }

    /// <summary>
    /// POST /api/auth/register
    /// Реєструє нового користувача.
    /// </summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        // Перевіряємо чи username вже зайнятий
        if (await _authService.UserExistsAsync(request.Username))
            return BadRequest(new { message = "Username already exists" });

        var result = await _authService.RegisterAsync(request);

        if (result == null)
            return BadRequest(new { message = "Registration failed" });

        return Ok(result);
    }
}
