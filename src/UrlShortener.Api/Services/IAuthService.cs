using UrlShortener.Api.Models.DTOs;

namespace UrlShortener.Api.Services;

/// <summary>
/// Інтерфейс сервісу аутентифікації.
/// Відповідає за логін, реєстрацію та генерацію JWT токенів.
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Авторизує користувача та повертає JWT токен
    /// </summary>
    Task<AuthResponse?> LoginAsync(LoginRequest request);
    
    /// <summary>
    /// Реєструє нового користувача
    /// </summary>
    Task<AuthResponse?> RegisterAsync(RegisterRequest request);
    
    /// <summary>
    /// Перевіряє чи існує користувач з таким username
    /// </summary>
    Task<bool> UserExistsAsync(string username);
}
