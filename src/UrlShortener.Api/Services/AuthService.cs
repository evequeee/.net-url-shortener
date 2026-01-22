using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using UrlShortener.Api.Data;
using UrlShortener.Api.Models.DTOs;
using UrlShortener.Api.Models.Entities;

namespace UrlShortener.Api.Services;

/// <summary>
/// Реалізація сервісу аутентифікації.
/// Використовує JWT токени для авторизації та BCrypt для хешування паролів.
/// </summary>
public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(AppDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    /// <summary>
    /// Авторизує користувача.
    /// Перевіряє пароль через BCrypt та генерує JWT токен.
    /// </summary>
    public async Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        // Шукаємо користувача за username
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Username == request.Username);

        if (user == null)
            return null;

        // Перевіряємо пароль через BCrypt
        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return null;

        // Генеруємо JWT токен
        return GenerateAuthResponse(user);
    }

    /// <summary>
    /// Реєструє нового користувача.
    /// Хешує пароль та присвоює роль "User".
    /// </summary>
    public async Task<AuthResponse?> RegisterAsync(RegisterRequest request)
    {
        // Перевіряємо чи username вже зайнятий
        if (await UserExistsAsync(request.Username))
            return null;

        // Хешуємо пароль через BCrypt
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

        var user = new User
        {
            Username = request.Username,
            PasswordHash = passwordHash,
            Role = "User", // Нові користувачі завжди отримують роль "User"
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return GenerateAuthResponse(user);
    }

    /// <summary>
    /// Перевіряє чи існує користувач з таким username
    /// </summary>
    public async Task<bool> UserExistsAsync(string username)
    {
        return await _context.Users.AnyAsync(u => u.Username == username);
    }

    /// <summary>
    /// Генерує JWT токен та формує відповідь авторизації
    /// </summary>
    private AuthResponse GenerateAuthResponse(User user)
    {
        var jwtKey = _configuration["Jwt:Key"] 
            ?? throw new InvalidOperationException("JWT Key not configured");
        var jwtIssuer = _configuration["Jwt:Issuer"] 
            ?? throw new InvalidOperationException("JWT Issuer not configured");
        var jwtAudience = _configuration["Jwt:Audience"] 
            ?? throw new InvalidOperationException("JWT Audience not configured");

        // Claims — це інформація, яка буде закодована в токені
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiresAt = DateTime.UtcNow.AddHours(24); // Токен дійсний 24 години

        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials
        );

        return new AuthResponse
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            Username = user.Username,
            Role = user.Role,
            ExpiresAt = expiresAt
        };
    }
}
