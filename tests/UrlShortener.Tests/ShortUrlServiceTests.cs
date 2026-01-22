using Microsoft.EntityFrameworkCore;
using UrlShortener.Api.Data;
using UrlShortener.Api.Models.DTOs;
using UrlShortener.Api.Models.Entities;
using UrlShortener.Api.Services;
using Xunit;

namespace UrlShortener.Tests;

/// <summary>
/// Unit тести для ShortUrlService.
/// Використовуємо InMemory базу даних для ізоляції тестів.
/// </summary>
public class ShortUrlServiceTests
{
    /// <summary>
    /// Створює новий DbContext з унікальною InMemory базою для кожного тесту
    /// </summary>
    private static AppDbContext CreateContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        
        return new AppDbContext(options);
    }

    /// <summary>
    /// Додає тестового користувача в базу
    /// </summary>
    private static async Task<User> SeedTestUser(AppDbContext context)
    {
        var user = new User
        {
            Id = 1,
            Username = "testuser",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("password"),
            Role = "User",
            CreatedAt = DateTime.UtcNow
        };
        context.Users.Add(user);
        await context.SaveChangesAsync();
        return user;
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllUrls()
    {
        // Arrange
        using var context = CreateContext(nameof(GetAllAsync_ReturnsAllUrls));
        var user = await SeedTestUser(context);
        
        context.ShortUrls.AddRange(
            new ShortUrl { Id = 1, OriginalUrl = "https://google.com", Code = "abc123", CreatedById = user.Id },
            new ShortUrl { Id = 2, OriginalUrl = "https://github.com", Code = "def456", CreatedById = user.Id }
        );
        await context.SaveChangesAsync();
        
        var service = new ShortUrlService(context);

        // Act
        var result = await service.GetAllAsync("https://short.url");

        // Assert
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetByIdAsync_ExistingId_ReturnsUrl()
    {
        // Arrange
        using var context = CreateContext(nameof(GetByIdAsync_ExistingId_ReturnsUrl));
        var user = await SeedTestUser(context);
        
        context.ShortUrls.Add(
            new ShortUrl { Id = 1, OriginalUrl = "https://example.com", Code = "test12", CreatedById = user.Id }
        );
        await context.SaveChangesAsync();
        
        var service = new ShortUrlService(context);

        // Act
        var result = await service.GetByIdAsync(1, "https://short.url");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("https://example.com", result.OriginalUrl);
        Assert.Equal("test12", result.Code);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingId_ReturnsNull()
    {
        // Arrange
        using var context = CreateContext(nameof(GetByIdAsync_NonExistingId_ReturnsNull));
        var service = new ShortUrlService(context);

        // Act
        var result = await service.GetByIdAsync(999, "https://short.url");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_ValidUrl_CreatesAndReturnsShortUrl()
    {
        // Arrange
        using var context = CreateContext(nameof(CreateAsync_ValidUrl_CreatesAndReturnsShortUrl));
        var user = await SeedTestUser(context);
        var service = new ShortUrlService(context);

        var request = new CreateShortUrlRequest { OriginalUrl = "https://newurl.com" };

        // Act
        var result = await service.CreateAsync(request, user.Id, "https://short.url");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("https://newurl.com", result.OriginalUrl);
        Assert.NotNull(result.Code);
        Assert.Equal(6, result.Code.Length); // Код повинен бути 6 символів
        
        // Перевіряємо що URL збережено в базі
        var savedUrl = await context.ShortUrls.FirstOrDefaultAsync(s => s.OriginalUrl == "https://newurl.com");
        Assert.NotNull(savedUrl);
    }

    [Fact]
    public async Task CreateAsync_DuplicateUrl_ReturnsNull()
    {
        // Arrange
        using var context = CreateContext(nameof(CreateAsync_DuplicateUrl_ReturnsNull));
        var user = await SeedTestUser(context);
        
        context.ShortUrls.Add(
            new ShortUrl { Id = 1, OriginalUrl = "https://existing.com", Code = "exist1", CreatedById = user.Id }
        );
        await context.SaveChangesAsync();
        
        var service = new ShortUrlService(context);
        var request = new CreateShortUrlRequest { OriginalUrl = "https://existing.com" };

        // Act
        var result = await service.CreateAsync(request, user.Id, "https://short.url");

        // Assert
        Assert.Null(result); // Повинен повернути null для дублікату
    }

    [Fact]
    public async Task DeleteAsync_OwnerDeletes_ReturnsTrue()
    {
        // Arrange
        using var context = CreateContext(nameof(DeleteAsync_OwnerDeletes_ReturnsTrue));
        var user = await SeedTestUser(context);
        
        context.ShortUrls.Add(
            new ShortUrl { Id = 1, OriginalUrl = "https://todelete.com", Code = "del123", CreatedById = user.Id }
        );
        await context.SaveChangesAsync();
        
        var service = new ShortUrlService(context);

        // Act
        var result = await service.DeleteAsync(1, user.Id, isAdmin: false);

        // Assert
        Assert.True(result);
        Assert.Null(await context.ShortUrls.FindAsync(1)); // URL видалено
    }

    [Fact]
    public async Task DeleteAsync_NonOwnerDeletes_ReturnsFalse()
    {
        // Arrange
        using var context = CreateContext(nameof(DeleteAsync_NonOwnerDeletes_ReturnsFalse));
        var owner = await SeedTestUser(context);
        
        context.ShortUrls.Add(
            new ShortUrl { Id = 1, OriginalUrl = "https://owned.com", Code = "own123", CreatedById = owner.Id }
        );
        await context.SaveChangesAsync();
        
        var service = new ShortUrlService(context);

        // Act - інший користувач (id=999) намагається видалити
        var result = await service.DeleteAsync(1, userId: 999, isAdmin: false);

        // Assert
        Assert.False(result);
        Assert.NotNull(await context.ShortUrls.FindAsync(1)); // URL не видалено
    }

    [Fact]
    public async Task DeleteAsync_AdminDeletesAnyUrl_ReturnsTrue()
    {
        // Arrange
        using var context = CreateContext(nameof(DeleteAsync_AdminDeletesAnyUrl_ReturnsTrue));
        var owner = await SeedTestUser(context);
        
        context.ShortUrls.Add(
            new ShortUrl { Id = 1, OriginalUrl = "https://anyurl.com", Code = "any123", CreatedById = owner.Id }
        );
        await context.SaveChangesAsync();
        
        var service = new ShortUrlService(context);

        // Act - адмін (id=999, але isAdmin=true) видаляє чужий URL
        var result = await service.DeleteAsync(1, userId: 999, isAdmin: true);

        // Assert
        Assert.True(result);
        Assert.Null(await context.ShortUrls.FindAsync(1)); // URL видалено
    }

    [Fact]
    public async Task GetOriginalUrlByCodeAsync_ExistingCode_ReturnsUrl()
    {
        // Arrange
        using var context = CreateContext(nameof(GetOriginalUrlByCodeAsync_ExistingCode_ReturnsUrl));
        var user = await SeedTestUser(context);
        
        context.ShortUrls.Add(
            new ShortUrl { Id = 1, OriginalUrl = "https://redirect.com", Code = "redir1", CreatedById = user.Id }
        );
        await context.SaveChangesAsync();
        
        var service = new ShortUrlService(context);

        // Act
        var result = await service.GetOriginalUrlByCodeAsync("redir1");

        // Assert
        Assert.Equal("https://redirect.com", result);
    }

    [Fact]
    public async Task GetOriginalUrlByCodeAsync_NonExistingCode_ReturnsNull()
    {
        // Arrange
        using var context = CreateContext(nameof(GetOriginalUrlByCodeAsync_NonExistingCode_ReturnsNull));
        var service = new ShortUrlService(context);

        // Act
        var result = await service.GetOriginalUrlByCodeAsync("notfound");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task OriginalUrlExistsAsync_ExistingUrl_ReturnsTrue()
    {
        // Arrange
        using var context = CreateContext(nameof(OriginalUrlExistsAsync_ExistingUrl_ReturnsTrue));
        var user = await SeedTestUser(context);
        
        context.ShortUrls.Add(
            new ShortUrl { Id = 1, OriginalUrl = "https://check.com", Code = "check1", CreatedById = user.Id }
        );
        await context.SaveChangesAsync();
        
        var service = new ShortUrlService(context);

        // Act
        var result = await service.OriginalUrlExistsAsync("https://check.com");

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task OriginalUrlExistsAsync_NonExistingUrl_ReturnsFalse()
    {
        // Arrange
        using var context = CreateContext(nameof(OriginalUrlExistsAsync_NonExistingUrl_ReturnsFalse));
        var service = new ShortUrlService(context);

        // Act
        var result = await service.OriginalUrlExistsAsync("https://notexisting.com");

        // Assert
        Assert.False(result);
    }
}
