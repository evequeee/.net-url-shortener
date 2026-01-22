using Microsoft.EntityFrameworkCore;
using UrlShortener.Api.Data;
using UrlShortener.Api.Models.DTOs;
using UrlShortener.Api.Models.Entities;

namespace UrlShortener.Api.Services;

/// <summary>
/// Реалізація сервісу для роботи з короткими URL.
/// Містить алгоритм скорочення URL на основі Base62.
/// </summary>
public class ShortUrlService : IShortUrlService
{
    private readonly AppDbContext _context;
    
    // Символи для Base62 кодування
    private const string Base62Chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    private const int CodeLength = 6;

    public ShortUrlService(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Отримує всі скорочені URL з інформацією про автора
    /// </summary>
    public async Task<IEnumerable<ShortUrlResponse>> GetAllAsync(string baseUrl)
    {
        var urls = await _context.ShortUrls
            .Include(s => s.CreatedBy)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();

        return urls.Select(s => MapToResponse(s, baseUrl));
    }

    /// <summary>
    /// Отримує детальну інформацію про URL за ID
    /// </summary>
    public async Task<ShortUrlDetailsResponse?> GetByIdAsync(int id, string baseUrl)
    {
        var url = await _context.ShortUrls
            .Include(s => s.CreatedBy)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (url == null)
            return null;

        return new ShortUrlDetailsResponse
        {
            Id = url.Id,
            OriginalUrl = url.OriginalUrl,
            Code = url.Code,
            ShortUrl = $"{baseUrl}/{url.Code}",
            CreatedAt = url.CreatedAt,
            CreatedBy = url.CreatedBy.Username
        };
    }

    /// <summary>
    /// Отримує оригінальний URL за коротким кодом (для редиректу)
    /// </summary>
    public async Task<string?> GetOriginalUrlByCodeAsync(string code)
    {
        var url = await _context.ShortUrls
            .FirstOrDefaultAsync(s => s.Code == code);

        return url?.OriginalUrl;
    }

    /// <summary>
    /// Створює новий короткий URL.
    /// Алгоритм:
    /// 1. Перевіряємо чи URL вже існує
    /// 2. Генеруємо унікальний Base62 код
    /// 3. Зберігаємо в базу
    /// </summary>
    public async Task<ShortUrlResponse?> CreateAsync(CreateShortUrlRequest request, int userId, string baseUrl)
    {
        // Перевіряємо чи такий URL вже існує
        if (await OriginalUrlExistsAsync(request.OriginalUrl))
            return null;

        // Генеруємо унікальний код
        string code;
        do
        {
            code = GenerateShortCode();
        } while (await _context.ShortUrls.AnyAsync(s => s.Code == code));

        var shortUrl = new ShortUrl
        {
            OriginalUrl = request.OriginalUrl,
            Code = code,
            CreatedAt = DateTime.UtcNow,
            CreatedById = userId
        };

        _context.ShortUrls.Add(shortUrl);
        await _context.SaveChangesAsync();

        // Завантажуємо пов'язаного користувача для відповіді
        await _context.Entry(shortUrl)
            .Reference(s => s.CreatedBy)
            .LoadAsync();

        return MapToResponse(shortUrl, baseUrl);
    }

    /// <summary>
    /// Видаляє URL.
    /// Звичайний користувач може видалити тільки свої URL.
    /// Адмін може видалити будь-який URL.
    /// </summary>
    public async Task<bool> DeleteAsync(int id, int userId, bool isAdmin)
    {
        var url = await _context.ShortUrls.FindAsync(id);

        if (url == null)
            return false;

        // Перевіряємо права: адмін може видаляти все, користувач — тільки своє
        if (!isAdmin && url.CreatedById != userId)
            return false;

        _context.ShortUrls.Remove(url);
        await _context.SaveChangesAsync();
        
        return true;
    }

    /// <summary>
    /// Перевіряє чи існує URL з таким оригінальним посиланням
    /// </summary>
    public async Task<bool> OriginalUrlExistsAsync(string originalUrl)
    {
        return await _context.ShortUrls.AnyAsync(s => s.OriginalUrl == originalUrl);
    }

    /// <summary>
    /// Генерує короткий код на основі Base62.
    /// 
    /// Алгоритм:
    /// 1. Беремо поточний timestamp в тіках
    /// 2. Додаємо випадкові символи для унікальності
    /// 3. Результат: 6-символьний код з [a-zA-Z0-9]
    /// </summary>
    private static string GenerateShortCode()
    {
        var random = new Random();
        var code = new char[CodeLength];

        for (int i = 0; i < CodeLength; i++)
        {
            code[i] = Base62Chars[random.Next(Base62Chars.Length)];
        }

        return new string(code);
    }

    /// <summary>
    /// Маппінг сутності в DTO
    /// </summary>
    private static ShortUrlResponse MapToResponse(ShortUrl url, string baseUrl)
    {
        return new ShortUrlResponse
        {
            Id = url.Id,
            OriginalUrl = url.OriginalUrl,
            Code = url.Code,
            ShortUrl = $"{baseUrl}/{url.Code}",
            CreatedAt = url.CreatedAt,
            CreatedBy = url.CreatedBy.Username,
            CreatedById = url.CreatedById
        };
    }
}
