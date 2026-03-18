using ClosetCopilot.Core.Interfaces;
using ClosetCopilot.Core.Models;
using Dapper;

namespace ClosetCopilot.Infrastructure.Repositories;

public class WardrobeRepository : IWardrobeRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public WardrobeRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<WardrobeItem>> GetByUserIdAsync(int userId)
    {
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<WardrobeItem>(
            "SELECT * FROM WardrobeItems WHERE UserId = @UserId AND IsActive = 1 ORDER BY Category, Name",
            new { UserId = userId });
    }

    public async Task<WardrobeItem?> GetByIdAsync(int id, int userId)
    {
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<WardrobeItem>(
            "SELECT * FROM WardrobeItems WHERE Id = @Id AND UserId = @UserId AND IsActive = 1",
            new { Id = id, UserId = userId });
    }

    public async Task<int> CreateAsync(WardrobeItem item)
    {
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleAsync<int>("""
            INSERT INTO WardrobeItems
                (UserId, Name, Category, Subcategory, Color, SecondaryColor, Pattern,
                 Season, FormalityLevel, Brand, Notes, FitNotes, IsActive, IsOwned, CreatedUtc, UpdatedUtc)
            VALUES
                (@UserId, @Name, @Category, @Subcategory, @Color, @SecondaryColor, @Pattern,
                 @Season, @FormalityLevel, @Brand, @Notes, @FitNotes, 1, 1, @CreatedUtc, @UpdatedUtc);
            SELECT last_insert_rowid();
            """,
            new
            {
                item.UserId,
                item.Name,
                item.Category,
                item.Subcategory,
                item.Color,
                item.SecondaryColor,
                item.Pattern,
                item.Season,
                item.FormalityLevel,
                item.Brand,
                item.Notes,
                item.FitNotes,
                CreatedUtc = DateTime.UtcNow.ToString("o"),
                UpdatedUtc = DateTime.UtcNow.ToString("o")
            });
    }

    public async Task UpdateAsync(WardrobeItem item)
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.ExecuteAsync("""
            UPDATE WardrobeItems SET
                Name           = @Name,
                Category       = @Category,
                Subcategory    = @Subcategory,
                Color          = @Color,
                SecondaryColor = @SecondaryColor,
                Pattern        = @Pattern,
                Season         = @Season,
                FormalityLevel = @FormalityLevel,
                Brand          = @Brand,
                Notes          = @Notes,
                FitNotes       = @FitNotes,
                IsOwned        = @IsOwned,
                UpdatedUtc     = @UpdatedUtc
            WHERE Id = @Id AND UserId = @UserId
            """,
            new
            {
                item.Id,
                item.UserId,
                item.Name,
                item.Category,
                item.Subcategory,
                item.Color,
                item.SecondaryColor,
                item.Pattern,
                item.Season,
                item.FormalityLevel,
                item.Brand,
                item.Notes,
                item.FitNotes,
                item.IsOwned,
                UpdatedUtc = DateTime.UtcNow.ToString("o")
            });
    }

    public async Task DeleteAsync(int id, int userId)
    {
        // Soft delete
        using var connection = _connectionFactory.CreateConnection();
        await connection.ExecuteAsync(
            "UPDATE WardrobeItems SET IsActive = 0, UpdatedUtc = @UpdatedUtc WHERE Id = @Id AND UserId = @UserId",
            new { Id = id, UserId = userId, UpdatedUtc = DateTime.UtcNow.ToString("o") });
    }
}
