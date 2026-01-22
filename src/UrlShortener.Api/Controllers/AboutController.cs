using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UrlShortener.Api.Models.DTOs;
using UrlShortener.Api.Services;

namespace UrlShortener.Api.Controllers;

/// <summary>
/// Контролер для сторінки About.
/// GET доступний всім, PUT — тільки адміністраторам.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AboutController : ControllerBase
{
    private readonly IAboutService _aboutService;

    public AboutController(IAboutService aboutService)
    {
        _aboutService = aboutService;
    }

    /// <summary>
    /// GET /api/about
    /// Отримує інформацію About. Доступно всім.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var about = await _aboutService.GetAsync();

        if (about == null)
            return NotFound(new { message = "About information not found" });

        return Ok(about);
    }

    /// <summary>
    /// PUT /api/about
    /// Оновлює інформацію About. Тільки для адміністраторів.
    /// </summary>
    [HttpPut]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update([FromBody] UpdateAboutInfoRequest request)
    {
        var result = await _aboutService.UpdateAsync(request);

        if (result == null)
            return BadRequest(new { message = "Failed to update About information" });

        return Ok(result);
    }
}
