using Microsoft.Data.Sqlite;

namespace ClosetCopilot.Api.Data;

public sealed class SqliteDatabase
{
    private readonly string _connectionString;

    public SqliteDatabase(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("ClosetCopilot")
            ?? "Data Source=closetcopilot.db";
    }

    public SqliteConnection CreateConnection()
    {
        return new SqliteConnection(_connectionString);
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var command = connection.CreateCommand();
        command.CommandText =
            """
            CREATE TABLE IF NOT EXISTS wardrobe_items (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                name TEXT NOT NULL,
                category TEXT NOT NULL,
                subcategory TEXT NOT NULL,
                color TEXT NOT NULL,
                season TEXT NOT NULL,
                formality_level TEXT NOT NULL
            );
            """;

        await command.ExecuteNonQueryAsync(cancellationToken);

        var countCommand = connection.CreateCommand();
        countCommand.CommandText = "SELECT COUNT(*) FROM wardrobe_items;";
        var count = (long)(await countCommand.ExecuteScalarAsync(cancellationToken) ?? 0L);

        if (count > 0)
        {
            return;
        }

        var seedCommand = connection.CreateCommand();
        seedCommand.CommandText =
            """
            INSERT INTO wardrobe_items (name, category, subcategory, color, season, formality_level)
            VALUES
                ('Navy Oxford Shirt', 'Top', 'ButtonDown', 'Navy', 'Fall', 'SmartCasual'),
                ('Dark Denim', 'Bottom', 'Jeans', 'Indigo', 'Fall', 'Casual'),
                ('Brown Chelsea Boots', 'Shoes', 'Boots', 'Brown', 'Fall', 'SmartCasual');
            """;

        await seedCommand.ExecuteNonQueryAsync(cancellationToken);
    }
}
