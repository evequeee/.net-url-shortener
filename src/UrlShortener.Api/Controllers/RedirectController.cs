using Microsoft.AspNetCore.Mvc;
using UrlShortener.Api.Services;

namespace UrlShortener.Api.Controllers;

/// <summary>
/// Контролер для редиректу.
/// Перенаправляє з короткого URL на оригінальний.
/// </summary>
[ApiController]
public class RedirectController : ControllerBase
{
    private readonly IShortUrlService _shortUrlService;

    public RedirectController(IShortUrlService shortUrlService)
    {
        _shortUrlService = shortUrlService;
    }

    /// <summary>
    /// GET /{code}
    /// Редиректить на оригінальний URL за коротким кодом.
    /// </summary>
    [HttpGet("/{code}")]
    public async Task<IActionResult> RedirectToOriginal(string code)
    {
        // Ігноруємо запити до API та статичних файлів
        if (code.StartsWith("api") || code.Contains("."))
            return NotFound();

        var originalUrl = await _shortUrlService.GetOriginalUrlByCodeAsync(code);

        if (originalUrl == null)
            return NotFound(new { message = "Short URL not found" });

        // Перенаправляємо на оригінальний URL
        return Redirect(originalUrl);
    }
}
