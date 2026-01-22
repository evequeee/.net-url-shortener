using Microsoft.EntityFrameworkCore;
using UrlShortener.Api.Data;
using UrlShortener.Api.Models.DTOs;
using UrlShortener.Api.Models.Entities;
using UrlShortener.Api.Services;
using Xunit;

namespace UrlShortener.Tests;

/// <summary>
/// Unit тести для AboutService.
/// </summary>
public class AboutServiceTests
{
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
    public async Task GetAsync_ExistingAbout_ReturnsAboutInfo()
    {
        // Arrange
        using var context = CreateContext(nameof(GetAsync_ExistingAbout_ReturnsAboutInfo));
        
        context.AboutInfos.Add(new AboutInfo
        {
            Id = 1,
            Title = "Test Title",
            Content = "Test Content",
            LastUpdatedAt = DateTime.UtcNow
        });
        await context.SaveChangesAsync();
        
        var service = new AboutService(context);

        // Act
        var result = await service.GetAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Test Title", result.Title);
        Assert.Equal("Test Content", result.Content);
    }

    [Fact]
    public async Task GetAsync_NoAboutInfo_ReturnsNull()
    {
        // Arrange
        using var context = CreateContext(nameof(GetAsync_NoAboutInfo_ReturnsNull));
        var service = new AboutService(context);

        // Act
        var result = await service.GetAsync();

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateAsync_ExistingAbout_UpdatesAndReturns()
    {
        // Arrange
        using var context = CreateContext(nameof(UpdateAsync_ExistingAbout_UpdatesAndReturns));
        
        context.AboutInfos.Add(new AboutInfo
        {
            Id = 1,
            Title = "Old Title",
            Content = "Old Content",
            LastUpdatedAt = DateTime.UtcNow.AddDays(-1)
        });
        await context.SaveChangesAsync();
        
        var service = new AboutService(context);
        var request = new UpdateAboutInfoRequest
        {
            Title = "New Title",
            Content = "New Content"
        };

        // Act
        var result = await service.UpdateAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("New Title", result.Title);
        Assert.Equal("New Content", result.Content);
        
        // Перевіряємо оновлення в базі
        var saved = await context.AboutInfos.FirstAsync();
        Assert.Equal("New Title", saved.Title);
        Assert.Equal("New Content", saved.Content);
    }

    [Fact]
    public async Task UpdateAsync_NoExistingAbout_CreatesNew()
    {
        // Arrange
        using var context = CreateContext(nameof(UpdateAsync_NoExistingAbout_CreatesNew));
        var service = new AboutService(context);
        
        var request = new UpdateAboutInfoRequest
        {
            Title = "Created Title",
            Content = "Created Content"
        };

        // Act
        var result = await service.UpdateAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Created Title", result.Title);
        Assert.Equal("Created Content", result.Content);
        
        // Перевіряємо створення в базі
        var count = await context.AboutInfos.CountAsync();
        Assert.Equal(1, count);
    }
}
