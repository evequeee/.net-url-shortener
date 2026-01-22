using System.ComponentModel.DataAnnotations;

namespace UrlShortener.Api.Models.DTOs;

/// <summary>
/// DTO для авторизації користувача
/// </summary>
public class LoginRequest
{
    [Required(ErrorMessage = "Username is required")]
    public required string Username { get; set; }
    
    [Required(ErrorMessage = "Password is required")]
    public required string Password { get; set; }
}

/// <summary>
/// DTO для реєстрації нового користувача
/// </summary>
public class RegisterRequest
{
    [Required(ErrorMessage = "Username is required")]
    [MinLength(3, ErrorMessage = "Username must be at least 3 characters")]
    public required string Username { get; set; }
    
    [Required(ErrorMessage = "Password is required")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
    public required string Password { get; set; }
}

/// <summary>
/// DTO відповіді після успішної авторизації
/// </summary>
public class AuthResponse
{
    public required string Token { get; set; }
    public required string Username { get; set; }
    public required string Role { get; set; }
    public DateTime ExpiresAt { get; set; }
}
