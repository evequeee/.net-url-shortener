using System.ComponentModel.DataAnnotations;

namespace UrlShortener.Api.Models.DTOs;

/// <summary>
/// DTO для відображення інформації About
/// </summary>
public class AboutInfoResponse
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Content { get; set; }
    public DateTime LastUpdatedAt { get; set; }
}

/// <summary>
/// DTO для оновлення інформації About (тільки для адміна)
/// </summary>
public class UpdateAboutInfoRequest
{
    [Required(ErrorMessage = "Title is required")]
    public required string Title { get; set; }
    
    [Required(ErrorMessage = "Content is required")]
    public required string Content { get; set; }
}
