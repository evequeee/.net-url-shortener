namespace UrlShortener.Api.Models.Entities;

/// <summary>
/// Сутність користувача системи.
/// Підтримує ролі: Admin та звичайний User.
/// </summary>
public class User
{
    public int Id { get; set; }
    
    /// <summary>
    /// Унікальний логін користувача
    /// </summary>
    public required string Username { get; set; }
    
    /// <summary>
    /// Хешований пароль (BCrypt)
    /// </summary>
    public required string PasswordHash { get; set; }
    
    /// <summary>
    /// Роль користувача: "Admin" або "User"
    /// </summary>
    public required string Role { get; set; }
    
    /// <summary>
    /// Дата створення акаунту
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// Навігаційна властивість - URLs, створені цим користувачем
    /// </summary>
    public ICollection<ShortUrl> ShortUrls { get; set; } = new List<ShortUrl>();
}
