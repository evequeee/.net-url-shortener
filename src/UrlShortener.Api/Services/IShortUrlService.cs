using UrlShortener.Api.Models.DTOs;

namespace UrlShortener.Api.Services;

/// <summary>
/// Інтерфейс сервісу для роботи з короткими URL.
/// </summary>
public interface IShortUrlService
{
    /// <summary>
    /// Отримує всі скорочені URL
    /// </summary>
    Task<IEnumerable<ShortUrlResponse>> GetAllAsync(string baseUrl);
    
    /// <summary>
    /// Отримує URL за ID
    /// </summary>
    Task<ShortUrlDetailsResponse?> GetByIdAsync(int id, string baseUrl);
    
    /// <summary>
    /// Отримує оригінальний URL за коротким кодом (для редиректу)
    /// </summary>
    Task<string?> GetOriginalUrlByCodeAsync(string code);
    
    /// <summary>
    /// Створює новий короткий URL
    /// </summary>
    Task<ShortUrlResponse?> CreateAsync(CreateShortUrlRequest request, int userId, string baseUrl);
    
    /// <summary>
    /// Видаляє URL (перевіряє права доступу)
    /// </summary>
    Task<bool> DeleteAsync(int id, int userId, bool isAdmin);
    
    /// <summary>
    /// Перевіряє чи існує URL з таким оригінальним посиланням
    /// </summary>
    Task<bool> OriginalUrlExistsAsync(string originalUrl);
}
