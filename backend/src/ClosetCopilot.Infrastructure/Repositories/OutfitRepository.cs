using ClosetCopilot.Core.Interfaces;
using ClosetCopilot.Core.Models;
using Dapper;

namespace ClosetCopilot.Infrastructure.Repositories;

public class OutfitRepository : IOutfitRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public OutfitRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<Outfit>> GetSavedByUserIdAsync(int userId)
    {
        using var connection = _connectionFactory.CreateConnection();
        var outfits = (await connection.QueryAsync<Outfit>(
            "SELECT * FROM Outfits WHERE UserId = @UserId AND IsSaved = 1 ORDER BY CreatedUtc DESC",
            new { UserId = userId })).ToList();

        foreach (var outfit in outfits)
        {
            outfit.Items = (await connection.QueryAsync<OutfitItem, WardrobeItem, OutfitItem>("""
                SELECT oi.*, wi.*
                FROM OutfitItems oi
                JOIN WardrobeItems wi ON wi.Id = oi.WardrobeItemId
                WHERE oi.OutfitId = @OutfitId
                ORDER BY oi.SortOrder
                """,
                (oi, wi) => { oi.Item = wi; return oi; },
                new { OutfitId = outfit.Id },
                splitOn: "Id")).ToList();
        }

        return outfits;
    }

    public async Task<Outfit?> GetByIdAsync(int id, int userId)
    {
        using var connection = _connectionFactory.CreateConnection();
        var outfit = await connection.QuerySingleOrDefaultAsync<Outfit>(
            "SELECT * FROM Outfits WHERE Id = @Id AND UserId = @UserId",
            new { Id = id, UserId = userId });

        if (outfit is null) return null;

        outfit.Items = (await connection.QueryAsync<OutfitItem, WardrobeItem, OutfitItem>("""
            SELECT oi.*, wi.*
            FROM OutfitItems oi
            JOIN WardrobeItems wi ON wi.Id = oi.WardrobeItemId
            WHERE oi.OutfitId = @OutfitId
            ORDER BY oi.SortOrder
            """,
            (oi, wi) => { oi.Item = wi; return oi; },
            new { OutfitId = outfit.Id },
            splitOn: "Id")).ToList();

        return outfit;
    }

    public async Task<int> SaveOutfitAsync(Outfit outfit)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();

        var outfitId = await connection.QuerySingleAsync<int>("""
            INSERT INTO Outfits (UserId, OccasionId, Name, Score, Notes, IsSaved, IsFavorite, SourceType, CreatedUtc, UpdatedUtc)
            VALUES (@UserId, @OccasionId, @Name, @Score, @Notes, 1, 0, @SourceType, @CreatedUtc, @UpdatedUtc);
            SELECT last_insert_rowid();
            """,
            new
            {
                outfit.UserId,
                outfit.OccasionId,
                outfit.Name,
                outfit.Score,
                outfit.Notes,
                SourceType = "saved_by_user",
                CreatedUtc = DateTime.UtcNow.ToString("o"),
                UpdatedUtc = DateTime.UtcNow.ToString("o")
            }, transaction);

        for (var i = 0; i < outfit.Items.Count; i++)
        {
            var item = outfit.Items[i];
            await connection.ExecuteAsync(
                "INSERT INTO OutfitItems (OutfitId, WardrobeItemId, Role, SortOrder) VALUES (@OutfitId, @WardrobeItemId, @Role, @SortOrder)",
                new { OutfitId = outfitId, item.WardrobeItemId, item.Role, SortOrder = i },
                transaction);
        }

        transaction.Commit();
        return outfitId;
    }

    public async Task SetFavoriteAsync(int id, int userId, bool isFavorite)
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.ExecuteAsync(
            "UPDATE Outfits SET IsFavorite = @IsFavorite, UpdatedUtc = @UpdatedUtc WHERE Id = @Id AND UserId = @UserId",
            new { Id = id, UserId = userId, IsFavorite = isFavorite ? 1 : 0, UpdatedUtc = DateTime.UtcNow.ToString("o") });
    }
}
