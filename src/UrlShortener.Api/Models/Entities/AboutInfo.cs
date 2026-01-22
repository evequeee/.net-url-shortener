namespace UrlShortener.Api.Models.Entities;

/// <summary>
/// Сутність для зберігання інформації на сторінці "About".
/// Редагується тільки адміністратором.
/// </summary>
public class AboutInfo
{
    public int Id { get; set; }
    
    /// <summary>
    /// Заголовок сторінки About
    /// </summary>
    public required string Title { get; set; }
    
    /// <summary>
    /// Опис алгоритму скорочення URL
    /// </summary>
    public required string Content { get; set; }
    
    /// <summary>
    /// Дата останнього оновлення
    /// </summary>
    public DateTime LastUpdatedAt { get; set; } = DateTime.UtcNow;
}
