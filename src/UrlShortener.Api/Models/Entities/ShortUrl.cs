namespace UrlShortener.Api.Models.Entities;

/// <summary>
/// Сутність скороченого URL.
/// Зберігає оригінальний URL та його короткий еквівалент.
/// </summary>
public class ShortUrl
{
    public int Id { get; set; }
    
    /// <summary>
    /// Оригінальний повний URL
    /// </summary>
    public required string OriginalUrl { get; set; }
    
    /// <summary>
    /// Короткий код (наприклад, "abc123")
    /// </summary>
    public required string Code { get; set; }
    
    /// <summary>
    /// Дата створення
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// ID користувача, який створив цей URL
    /// </summary>
    public int CreatedById { get; set; }
    
    /// <summary>
    /// Навігаційна властивість до користувача-автора
    /// </summary>
    public User CreatedBy { get; set; } = null!;
}
