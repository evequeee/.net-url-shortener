using Microsoft.EntityFrameworkCore;
using UrlShortener.Api.Models.Entities;

namespace UrlShortener.Api.Data;

/// <summary>
/// Контекст бази даних для Entity Framework.
/// Використовує Code First підхід — база створюється на основі моделей.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// Таблиця користувачів
    /// </summary>
    public DbSet<User> Users => Set<User>();
    
    /// <summary>
    /// Таблиця скорочених URL
    /// </summary>
    public DbSet<ShortUrl> ShortUrls => Set<ShortUrl>();
    
    /// <summary>
    /// Таблиця з інформацією About
    /// </summary>
    public DbSet<AboutInfo> AboutInfos => Set<AboutInfo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Конфігурація таблиці Users
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            
            // Username повинен бути унікальним
            entity.HasIndex(u => u.Username).IsUnique();
            
            entity.Property(u => u.Username)
                .IsRequired()
                .HasMaxLength(50);
            
            entity.Property(u => u.PasswordHash)
                .IsRequired();
            
            entity.Property(u => u.Role)
                .IsRequired()
                .HasMaxLength(20);
        });

        // Конфігурація таблиці ShortUrls
        modelBuilder.Entity<ShortUrl>(entity =>
        {
            entity.HasKey(s => s.Id);
            
            // Код (короткий URL) повинен бути унікальним
            entity.HasIndex(s => s.Code).IsUnique();
            
            // Оригінальний URL повинен бути унікальним (щоб не дублювати)
            entity.HasIndex(s => s.OriginalUrl).IsUnique();
            
            entity.Property(s => s.OriginalUrl)
                .IsRequired()
                .HasMaxLength(2048);
            
            entity.Property(s => s.Code)
                .IsRequired()
                .HasMaxLength(10);
            
            // Зв'язок з користувачем (many-to-one)
            entity.HasOne(s => s.CreatedBy)
                .WithMany(u => u.ShortUrls)
                .HasForeignKey(s => s.CreatedById)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Конфігурація таблиці AboutInfos
        modelBuilder.Entity<AboutInfo>(entity =>
        {
            entity.HasKey(a => a.Id);
            
            entity.Property(a => a.Title)
                .IsRequired()
                .HasMaxLength(200);
            
            entity.Property(a => a.Content)
                .IsRequired();
        });

        // Seed початкових даних
        SeedData(modelBuilder);
    }

    /// <summary>
    /// Заповнюємо базу початковими даними
    /// </summary>
    private static void SeedData(ModelBuilder modelBuilder)
    {
        // Створюємо адміністратора (пароль: admin123)
        var adminPasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123");
        var userPasswordHash = BCrypt.Net.BCrypt.HashPassword("user123");
        
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Username = "admin",
                PasswordHash = adminPasswordHash,
                Role = "Admin",
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new User
            {
                Id = 2,
                Username = "user",
                PasswordHash = userPasswordHash,
                Role = "User",
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );

        // Початкова інформація About
        modelBuilder.Entity<AboutInfo>().HasData(
            new AboutInfo
            {
                Id = 1,
                Title = "URL Shortener Algorithm",
                Content = @"## How Our URL Shortener Works

Our URL shortening algorithm uses a **Base62 encoding** approach combined with unique identifiers:

### Algorithm Steps:
1. **Generate Unique ID**: We use a combination of timestamp and random characters to create a unique identifier.
2. **Base62 Encoding**: The ID is encoded using Base62 (a-z, A-Z, 0-9) to create a short, URL-safe string.
3. **Collision Detection**: Before saving, we verify the code doesn't already exist in our database.
4. **Storage**: The original URL and short code are stored with metadata (creation date, author).

### Why Base62?
- Uses only alphanumeric characters (URL-safe)
- Provides 62^6 ≈ 56 billion unique combinations with just 6 characters
- Human-readable and easy to share

### Security Features:
- All URLs are validated before shortening
- Users can only delete their own URLs (except admins)
- Rate limiting prevents abuse",
                LastUpdatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}
