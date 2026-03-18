using ClosetCopilot.Core.Interfaces;
using Dapper;

namespace ClosetCopilot.Infrastructure.Data;

public class DatabaseInitializer
{
    private readonly IDbConnectionFactory _connectionFactory;

    public DatabaseInitializer(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task InitializeAsync()
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();

        await CreateSchemaAsync(connection);
        await SeedOccasionsAsync(connection);
    }

    private static async Task CreateSchemaAsync(System.Data.IDbConnection connection)
    {
        const string sql = """
            PRAGMA foreign_keys = ON;

            CREATE TABLE IF NOT EXISTS Users (
                Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                Email           TEXT    NOT NULL UNIQUE,
                PasswordHash    TEXT    NOT NULL,
                FirstName       TEXT    NOT NULL,
                LastName        TEXT    NOT NULL,
                IsActive        INTEGER NOT NULL DEFAULT 1,
                CreatedUtc      TEXT    NOT NULL,
                UpdatedUtc      TEXT    NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Occasions (
                Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                Name            TEXT    NOT NULL UNIQUE,
                Description     TEXT,
                FormalityLevel  INTEGER NOT NULL DEFAULT 2,
                IsActive        INTEGER NOT NULL DEFAULT 1
            );

            CREATE TABLE IF NOT EXISTS WardrobeItems (
                Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                UserId          INTEGER NOT NULL,
                Name            TEXT    NOT NULL,
                Category        TEXT    NOT NULL,
                Subcategory     TEXT,
                Color           TEXT    NOT NULL,
                SecondaryColor  TEXT,
                Pattern         TEXT,
                Season          TEXT    NOT NULL,
                FormalityLevel  INTEGER NOT NULL DEFAULT 2,
                Brand           TEXT,
                Notes           TEXT,
                FitNotes        TEXT,
                IsActive        INTEGER NOT NULL DEFAULT 1,
                IsOwned         INTEGER NOT NULL DEFAULT 1,
                CreatedUtc      TEXT    NOT NULL,
                UpdatedUtc      TEXT    NOT NULL,
                FOREIGN KEY (UserId) REFERENCES Users(Id)
            );

            CREATE INDEX IF NOT EXISTS idx_wardrobe_user ON WardrobeItems(UserId);

            CREATE TABLE IF NOT EXISTS CompatibilityRules (
                Id                  INTEGER PRIMARY KEY AUTOINCREMENT,
                UserId              INTEGER NOT NULL,
                CreatedByUserId     INTEGER NOT NULL,
                SourceItemId        INTEGER,
                SourceCategory      TEXT,
                TargetItemId        INTEGER,
                TargetCategory      TEXT,
                RuleType            TEXT    NOT NULL,
                OccasionId          INTEGER,
                Season              TEXT,
                Priority            TEXT    NOT NULL DEFAULT 'medium',
                Notes               TEXT,
                IsActive            INTEGER NOT NULL DEFAULT 1,
                CreatedUtc          TEXT    NOT NULL,
                UpdatedUtc          TEXT    NOT NULL,
                FOREIGN KEY (UserId)        REFERENCES Users(Id),
                FOREIGN KEY (SourceItemId)  REFERENCES WardrobeItems(Id),
                FOREIGN KEY (TargetItemId)  REFERENCES WardrobeItems(Id),
                FOREIGN KEY (OccasionId)    REFERENCES Occasions(Id)
            );

            CREATE INDEX IF NOT EXISTS idx_rules_user     ON CompatibilityRules(UserId);
            CREATE INDEX IF NOT EXISTS idx_rules_source   ON CompatibilityRules(SourceItemId);
            CREATE INDEX IF NOT EXISTS idx_rules_target   ON CompatibilityRules(TargetItemId);

            CREATE TABLE IF NOT EXISTS Outfits (
                Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                UserId          INTEGER NOT NULL,
                OccasionId      INTEGER,
                Name            TEXT,
                Score           REAL    NOT NULL DEFAULT 0,
                Notes           TEXT,
                IsSaved         INTEGER NOT NULL DEFAULT 0,
                IsFavorite      INTEGER NOT NULL DEFAULT 0,
                SourceType      TEXT    NOT NULL DEFAULT 'generated',
                CreatedUtc      TEXT    NOT NULL,
                UpdatedUtc      TEXT    NOT NULL,
                FOREIGN KEY (UserId)     REFERENCES Users(Id),
                FOREIGN KEY (OccasionId) REFERENCES Occasions(Id)
            );

            CREATE TABLE IF NOT EXISTS OutfitItems (
                Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                OutfitId        INTEGER NOT NULL,
                WardrobeItemId  INTEGER NOT NULL,
                Role            TEXT    NOT NULL,
                SortOrder       INTEGER NOT NULL DEFAULT 0,
                FOREIGN KEY (OutfitId)       REFERENCES Outfits(Id),
                FOREIGN KEY (WardrobeItemId) REFERENCES WardrobeItems(Id)
            );
            """;

        await connection.ExecuteAsync(sql);
    }

    private static async Task SeedOccasionsAsync(System.Data.IDbConnection connection)
    {
        var existing = await connection.QuerySingleAsync<int>("SELECT COUNT(*) FROM Occasions");
        if (existing > 0) return;

        var occasions = new[]
        {
            new { Name = "casual",          Description = "Everyday relaxed wear",                  FormalityLevel = 1 },
            new { Name = "weekend",         Description = "Weekend activities and errands",          FormalityLevel = 1 },
            new { Name = "travel",          Description = "Comfortable and practical for travel",    FormalityLevel = 2 },
            new { Name = "smart_casual",    Description = "Relaxed but put-together",                FormalityLevel = 2 },
            new { Name = "date_night",      Description = "Evening out, polished and confident",     FormalityLevel = 3 },
            new { Name = "dinner_out",      Description = "Nice restaurant or social dinner",        FormalityLevel = 3 },
            new { Name = "business_casual", Description = "Office or professional setting",          FormalityLevel = 4 },
        };

        await connection.ExecuteAsync(
            "INSERT INTO Occasions (Name, Description, FormalityLevel, IsActive) VALUES (@Name, @Description, @FormalityLevel, 1)",
            occasions);
    }
}
