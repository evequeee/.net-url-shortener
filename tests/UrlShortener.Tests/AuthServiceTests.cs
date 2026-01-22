using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using UrlShortener.Api.Data;
using UrlShortener.Api.Models.DTOs;
using UrlShortener.Api.Models.Entities;
using UrlShortener.Api.Services;
using Xunit;

namespace UrlShortener.Tests;

/// <summary>
/// Unit тести для AuthService.
/// Тестуємо логін, реєстрацію та генерацію JWT токенів.
/// </summary>
public class AuthServiceTests
{
    /// <summary>
    /// Створює тестову конфігурацію з JWT налаштуваннями
    /// </summary>
    private static IConfiguration CreateConfiguration()
    {
        var config = new Dictionary<string, string?>
        {
            { "Jwt:Key", "YourSuperSecretKeyForJwtTokenGenerationMustBeAtLeast32Characters!" },
            { "Jwt:Issuer", "TestIssuer" },
            { "Jwt:Audience", "TestAudience" }
        };

        return new ConfigurationBuilder()
            .AddInMemoryCollection(config)
            .Build();
    }

    /// <summary>
    /// Створює новий DbContext з унікальною InMemory базою
    /// </summary>
    private static AppDbContext CreateContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        
        return new AppDbContext(options);
    }

    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsAuthResponse()
    {
        // Arrange
        using var context = CreateContext(nameof(LoginAsync_ValidCredentials_ReturnsAuthResponse));
        var config = CreateConfiguration();
        
        // Додаємо тестового користувача
        var passwordHash = BCrypt.Net.BCrypt.HashPassword("password123");
        context.Users.Add(new User
        {
            Id = 1,
            Username = "testuser",
            PasswordHash = passwordHash,
            Role = "User",
            CreatedAt = DateTime.UtcNow
        });
        await context.SaveChangesAsync();
        
        var service = new AuthService(context, config);
        var request = new LoginRequest { Username = "testuser", Password = "password123" };

        // Act
        var result = await service.LoginAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("testuser", result.Username);
        Assert.Equal("User", result.Role);
        Assert.NotNull(result.Token);
        Assert.True(result.Token.Length > 0);
    }

    [Fact]
    public async Task LoginAsync_InvalidPassword_ReturnsNull()
    {
        // Arrange
        using var context = CreateContext(nameof(LoginAsync_InvalidPassword_ReturnsNull));
        var config = CreateConfiguration();
        
        var passwordHash = BCrypt.Net.BCrypt.HashPassword("correctpassword");
        context.Users.Add(new User
        {
            Id = 1,
            Username = "testuser",
            PasswordHash = passwordHash,
            Role = "User",
            CreatedAt = DateTime.UtcNow
        });
        await context.SaveChangesAsync();
        
        var service = new AuthService(context, config);
        var request = new LoginRequest { Username = "testuser", Password = "wrongpassword" };

        // Act
        var result = await service.LoginAsync(request);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task LoginAsync_NonExistingUser_ReturnsNull()
    {
        // Arrange
        using var context = CreateContext(nameof(LoginAsync_NonExistingUser_ReturnsNull));
        var config = CreateConfiguration();
        var service = new AuthService(context, config);
        
        var request = new LoginRequest { Username = "nonexistent", Password = "password" };

        // Act
        var result = await service.LoginAsync(request);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task RegisterAsync_NewUser_CreatesUserAndReturnsToken()
    {
        // Arrange
        using var context = CreateContext(nameof(RegisterAsync_NewUser_CreatesUserAndReturnsToken));
        var config = CreateConfiguration();
        var service = new AuthService(context, config);
        
        var request = new RegisterRequest { Username = "newuser", Password = "newpassword123" };

        // Act
        var result = await service.RegisterAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("newuser", result.Username);
        Assert.Equal("User", result.Role); // Нові користувачі завжди отримують роль "User"
        Assert.NotNull(result.Token);
        
        // Перевіряємо що користувач збережено в базі
        var savedUser = await context.Users.FirstOrDefaultAsync(u => u.Username == "newuser");
        Assert.NotNull(savedUser);
        Assert.Equal("User", savedUser.Role);
    }

    [Fact]
    public async Task RegisterAsync_ExistingUsername_ReturnsNull()
    {
        // Arrange
        using var context = CreateContext(nameof(RegisterAsync_ExistingUsername_ReturnsNull));
        var config = CreateConfiguration();
        
        context.Users.Add(new User
        {
            Id = 1,
            Username = "existinguser",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("password"),
            Role = "User",
            CreatedAt = DateTime.UtcNow
        });
        await context.SaveChangesAsync();
        
        var service = new AuthService(context, config);
        var request = new RegisterRequest { Username = "existinguser", Password = "newpassword" };

        // Act
        var result = await service.RegisterAsync(request);

        // Assert
        Assert.Null(result); // Реєстрація не повинна пройти для існуючого username
    }

    [Fact]
    public async Task UserExistsAsync_ExistingUser_ReturnsTrue()
    {
        // Arrange
        using var context = CreateContext(nameof(UserExistsAsync_ExistingUser_ReturnsTrue));
        var config = CreateConfiguration();
        
        context.Users.Add(new User
        {
            Id = 1,
            Username = "existinguser",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("password"),
            Role = "User",
            CreatedAt = DateTime.UtcNow
        });
        await context.SaveChangesAsync();
        
        var service = new AuthService(context, config);

        // Act
        var result = await service.UserExistsAsync("existinguser");

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task UserExistsAsync_NonExistingUser_ReturnsFalse()
    {
        // Arrange
        using var context = CreateContext(nameof(UserExistsAsync_NonExistingUser_ReturnsFalse));
        var config = CreateConfiguration();
        var service = new AuthService(context, config);

        // Act
        var result = await service.UserExistsAsync("nonexistent");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task LoginAsync_AdminUser_ReturnsAdminRole()
    {
        // Arrange
        using var context = CreateContext(nameof(LoginAsync_AdminUser_ReturnsAdminRole));
        var config = CreateConfiguration();
        
        context.Users.Add(new User
        {
            Id = 1,
            Username = "admin",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
            Role = "Admin",
            CreatedAt = DateTime.UtcNow
        });
        await context.SaveChangesAsync();
        
        var service = new AuthService(context, config);
        var request = new LoginRequest { Username = "admin", Password = "admin123" };

        // Act
        var result = await service.LoginAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Admin", result.Role);
    }
}
