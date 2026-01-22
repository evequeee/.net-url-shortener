using Microsoft.EntityFrameworkCore;
using UrlShortener.Api.Data;
using UrlShortener.Api.Models.DTOs;
using UrlShortener.Api.Models.Entities;

namespace UrlShortener.Api.Services;

/// <summary>
/// Реалізація сервісу для сторінки About.
/// </summary>
public class AboutService : IAboutService
{
    private readonly AppDbContext _context;

    public AboutService(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Отримує інформацію About (перший запис)
    /// </summary>
    public async Task<AboutInfoResponse?> GetAsync()
    {
        var about = await _context.AboutInfos.FirstOrDefaultAsync();

        if (about == null)
            return null;

        return new AboutInfoResponse
        {
            Id = about.Id,
            Title = about.Title,
            Content = about.Content,
            LastUpdatedAt = about.LastUpdatedAt
        };
    }

    /// <summary>
    /// Оновлює інформацію About.
    /// Якщо запису немає — створює новий.
    /// </summary>
    public async Task<AboutInfoResponse?> UpdateAsync(UpdateAboutInfoRequest request)
    {
        var about = await _context.AboutInfos.FirstOrDefaultAsync();

        if (about == null)
        {
            // Створюємо новий запис
            about = new AboutInfo
            {
                Title = request.Title,
                Content = request.Content,
                LastUpdatedAt = DateTime.UtcNow
            };
            _context.AboutInfos.Add(about);
        }
        else
        {
            // Оновлюємо існуючий
            about.Title = request.Title;
            about.Content = request.Content;
            about.LastUpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();

        return new AboutInfoResponse
        {
            Id = about.Id,
            Title = about.Title,
            Content = about.Content,
            LastUpdatedAt = about.LastUpdatedAt
        };
    }
}
