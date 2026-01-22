using UrlShortener.Api.Models.DTOs;

namespace UrlShortener.Api.Services;

/// <summary>
/// Інтерфейс сервісу для сторінки About.
/// </summary>
public interface IAboutService
{
    /// <summary>
    /// Отримує інформацію About
    /// </summary>
    Task<AboutInfoResponse?> GetAsync();
    
    /// <summary>
    /// Оновлює інформацію About (тільки для адміна)
    /// </summary>
    Task<AboutInfoResponse?> UpdateAsync(UpdateAboutInfoRequest request);
}
