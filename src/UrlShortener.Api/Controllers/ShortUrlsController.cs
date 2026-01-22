using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UrlShortener.Api.Models.DTOs;
using UrlShortener.Api.Services;

namespace UrlShortener.Api.Controllers;

/// <summary>
/// Контролер для роботи з короткими URL.
/// GET доступний всім, POST та DELETE — тільки авторизованим.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ShortUrlsController : ControllerBase
{
    private readonly IShortUrlService _shortUrlService;

    public ShortUrlsController(IShortUrlService shortUrlService)
    {
        _shortUrlService = shortUrlService;
    }

    /// <summary>
    /// GET /api/shorturls
    /// Отримує всі скорочені URL. Доступно всім (включаючи анонімних).
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var baseUrl = GetBaseUrl();
        var urls = await _shortUrlService.GetAllAsync(baseUrl);
        return Ok(urls);
    }

    /// <summary>
    /// GET /api/shorturls/{id}
    /// Отримує детальну інформацію про URL. Тільки для авторизованих.
    /// </summary>
    [HttpGet("{id}")]
    [Authorize]
    public async Task<IActionResult> GetById(int id)
    {
        var baseUrl = GetBaseUrl();
        var url = await _shortUrlService.GetByIdAsync(id, baseUrl);

        if (url == null)
            return NotFound(new { message = "URL not found" });

        return Ok(url);
    }

    /// <summary>
    /// POST /api/shorturls
    /// Створює новий короткий URL. Тільки для авторизованих.
    /// </summary>
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] CreateShortUrlRequest request)
    {
        // Перевіряємо чи такий URL вже існує
        if (await _shortUrlService.OriginalUrlExistsAsync(request.OriginalUrl))
            return BadRequest(new { message = "This URL has already been shortened" });

        var userId = GetCurrentUserId();
        var baseUrl = GetBaseUrl();
        
        var result = await _shortUrlService.CreateAsync(request, userId, baseUrl);

        if (result == null)
            return BadRequest(new { message = "Failed to create short URL" });

        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// DELETE /api/shorturls/{id}
    /// Видаляє URL. Користувач може видалити тільки свої, адмін — будь-які.
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetCurrentUserId();
        var isAdmin = User.IsInRole("Admin");

        var result = await _shortUrlService.DeleteAsync(id, userId, isAdmin);

        if (!result)
            return NotFound(new { message = "URL not found or you don't have permission to delete it" });

        return NoContent();
    }

    /// <summary>
    /// Отримує ID поточного авторизованого користувача з JWT токена
    /// </summary>
    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.Parse(userIdClaim ?? "0");
    }

    /// <summary>
    /// Формує базову URL адресу для коротких посилань
    /// </summary>
    private string GetBaseUrl()
    {
        return $"{Request.Scheme}://{Request.Host}";
    }
}
