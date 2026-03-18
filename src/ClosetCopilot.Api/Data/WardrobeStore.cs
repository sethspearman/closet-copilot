using ClosetCopilot.Api.Contracts.Wardrobe;

namespace ClosetCopilot.Api.Data;

public sealed class WardrobeStore
{
    private readonly SqliteDatabase _database;

    public WardrobeStore(SqliteDatabase database)
    {
        _database = database;
    }

    public async Task<IReadOnlyList<WardrobeItemDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = _database.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var command = connection.CreateCommand();
        command.CommandText =
            """
            SELECT id, name, category, subcategory, color, season, formality_level
            FROM wardrobe_items
            ORDER BY id;
            """;

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var items = new List<WardrobeItemDto>();

        while (await reader.ReadAsync(cancellationToken))
        {
            items.Add(MapWardrobeItem(reader));
        }

        return items;
    }

    public async Task<WardrobeItemDto> CreateAsync(
        WardrobeItemCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        await using var connection = _database.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var command = connection.CreateCommand();
        command.CommandText =
            """
            INSERT INTO wardrobe_items (name, category, subcategory, color, season, formality_level)
            VALUES ($name, $category, $subcategory, $color, $season, $formalityLevel)
            RETURNING id, name, category, subcategory, color, season, formality_level;
            """;

        command.Parameters.AddWithValue("$name", request.Name.Trim());
        command.Parameters.AddWithValue("$category", request.Category.Trim());
        command.Parameters.AddWithValue("$subcategory", request.Subcategory.Trim());
        command.Parameters.AddWithValue("$color", request.Color.Trim());
        command.Parameters.AddWithValue("$season", request.Season.Trim());
        command.Parameters.AddWithValue("$formalityLevel", request.FormalityLevel.Trim());

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        await reader.ReadAsync(cancellationToken);

        return MapWardrobeItem(reader);
    }

    public async Task<bool> DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        await using var connection = _database.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var command = connection.CreateCommand();
        command.CommandText =
            """
            DELETE FROM wardrobe_items
            WHERE id = $id;
            """;

        command.Parameters.AddWithValue("$id", id);

        var deletedCount = await command.ExecuteNonQueryAsync(cancellationToken);
        return deletedCount > 0;
    }

    private static WardrobeItemDto MapWardrobeItem(Microsoft.Data.Sqlite.SqliteDataReader reader)
    {
        return new WardrobeItemDto(
            reader.GetInt64(0),
            reader.GetString(1),
            reader.GetString(2),
            reader.GetString(3),
            reader.GetString(4),
            reader.GetString(5),
            reader.GetString(6));
    }
}
