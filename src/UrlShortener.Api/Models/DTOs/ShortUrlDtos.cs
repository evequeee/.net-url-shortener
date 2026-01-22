using System.ComponentModel.DataAnnotations;

namespace UrlShortener.Api.Models.DTOs;

/// <summary>
/// DTO для створення нового короткого URL
/// </summary>
public class CreateShortUrlRequest
{
    [Required(ErrorMessage = "URL is required")]
    [Url(ErrorMessage = "Please provide a valid URL")]
    public required string OriginalUrl { get; set; }
}

/// <summary>
/// DTO для відображення короткого URL
/// </summary>
public class ShortUrlResponse
{
    public int Id { get; set; }
    public required string OriginalUrl { get; set; }
    public required string Code { get; set; }
    public required string ShortUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public required string CreatedBy { get; set; }
    public int CreatedById { get; set; }
}

/// <summary>
/// DTO для детальної інформації про URL
/// </summary>
public class ShortUrlDetailsResponse
{
    public int Id { get; set; }
    public required string OriginalUrl { get; set; }
    public required string Code { get; set; }
    public required string ShortUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public required string CreatedBy { get; set; }
}
