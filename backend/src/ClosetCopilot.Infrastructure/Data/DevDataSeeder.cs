using ClosetCopilot.Core.Interfaces;
using Dapper;

namespace ClosetCopilot.Infrastructure.Data;

/// <summary>
/// Seeds a demo user with a realistic wardrobe and compatibility rules.
/// Only runs in Development. Fully idempotent — skips if the demo user already exists.
/// </summary>
public class DevDataSeeder
{
    private readonly IDbConnectionFactory _connectionFactory;

    public DevDataSeeder(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task SeedAsync()
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();

        // Idempotency guard
        var existing = await connection.QuerySingleOrDefaultAsync<int?>(
            "SELECT Id FROM Users WHERE Email = 'demo@closetcopilot.com' LIMIT 1");
        if (existing.HasValue) return;

        var userId = await SeedUserAsync(connection);
        var itemIds = await SeedWardrobeAsync(connection, userId);
        var occasionIds = await LoadOccasionIdsAsync(connection);
        await SeedRulesAsync(connection, userId, itemIds, occasionIds);
    }

    // ── User ─────────────────────────────────────────────────────────────────

    private static async Task<int> SeedUserAsync(System.Data.IDbConnection connection)
    {
        return await connection.QuerySingleAsync<int>("""
            INSERT INTO Users (Email, PasswordHash, FirstName, LastName, IsActive, CreatedUtc, UpdatedUtc)
            VALUES ('demo@closetcopilot.com', @Hash, 'Demo', 'User', 1, @Now, @Now);
            SELECT last_insert_rowid();
            """,
            new
            {
                Hash = BCrypt.Net.BCrypt.HashPassword("Demo1234!"),
                Now  = DateTime.UtcNow.ToString("o")
            });
    }

    // ── Wardrobe ──────────────────────────────────────────────────────────────

    private static async Task<ItemIds> SeedWardrobeAsync(System.Data.IDbConnection connection, int userId)
    {
        var now = DateTime.UtcNow.ToString("o");

        async Task<int> Insert(object item) =>
            await connection.QuerySingleAsync<int>("""
                INSERT INTO WardrobeItems
                    (UserId, Name, Category, Subcategory, Color, Season, FormalityLevel,
                     Brand, Notes, IsActive, IsOwned, CreatedUtc, UpdatedUtc)
                VALUES
                    (@UserId, @Name, @Category, @Subcategory, @Color, @Season, @FormalityLevel,
                     @Brand, @Notes, 1, 1, @CreatedUtc, @UpdatedUtc);
                SELECT last_insert_rowid();
                """, item);

        // Tops
        var navyPrint      = await Insert(new { UserId = userId, Name = "Navy Print Shirt",    Category = "Top",      Subcategory = "Button-Down", Color = "navy",     Season = "fall",   FormalityLevel = 3, Brand = (string?)null, Notes = (string?)null, CreatedUtc = now, UpdatedUtc = now });
        var whiteOxford    = await Insert(new { UserId = userId, Name = "White Oxford Shirt",  Category = "Top",      Subcategory = "Button-Down", Color = "white",    Season = "all",    FormalityLevel = 3, Brand = (string?)null, Notes = (string?)null, CreatedUtc = now, UpdatedUtc = now });
        var grayTee        = await Insert(new { UserId = userId, Name = "Gray Crew Tee",       Category = "Top",      Subcategory = "Tee",         Color = "gray",     Season = "spring", FormalityLevel = 1, Brand = (string?)null, Notes = (string?)null, CreatedUtc = now, UpdatedUtc = now });
        var blackHenley    = await Insert(new { UserId = userId, Name = "Black Henley",        Category = "Top",      Subcategory = "Henley",      Color = "black",    Season = "all",    FormalityLevel = 2, Brand = (string?)null, Notes = (string?)null, CreatedUtc = now, UpdatedUtc = now });
        var burgundySweater = await Insert(new { UserId = userId, Name = "Burgundy Sweater",   Category = "Top",      Subcategory = "Sweater",     Color = "burgundy", Season = "fall",   FormalityLevel = 2, Brand = (string?)null, Notes = (string?)null, CreatedUtc = now, UpdatedUtc = now });

        // Bottoms
        var darkJeans      = await Insert(new { UserId = userId, Name = "Dark Wash Jeans",     Category = "Bottom",   Subcategory = "Jeans",       Color = "navy",     Season = "all",    FormalityLevel = 2, Brand = (string?)null, Notes = (string?)null, CreatedUtc = now, UpdatedUtc = now });
        var grayChino      = await Insert(new { UserId = userId, Name = "Gray Slim Chino",     Category = "Bottom",   Subcategory = "Chino",       Color = "gray",     Season = "all",    FormalityLevel = 3, Brand = (string?)null, Notes = (string?)null, CreatedUtc = now, UpdatedUtc = now });
        var khakiChino     = await Insert(new { UserId = userId, Name = "Khaki Chino",         Category = "Bottom",   Subcategory = "Chino",       Color = "khaki",    Season = "spring", FormalityLevel = 2, Brand = (string?)null, Notes = (string?)null, CreatedUtc = now, UpdatedUtc = now });

        // Shoes
        var brownBoot      = await Insert(new { UserId = userId, Name = "Brown Chelsea Boot",  Category = "Shoes",    Subcategory = "Boot",        Color = "brown",    Season = "fall",   FormalityLevel = 3, Brand = (string?)null, Notes = (string?)null, CreatedUtc = now, UpdatedUtc = now });
        var whiteSneaker   = await Insert(new { UserId = userId, Name = "White Low Sneaker",   Category = "Shoes",    Subcategory = "Sneaker",     Color = "white",    Season = "spring", FormalityLevel = 1, Brand = (string?)null, Notes = (string?)null, CreatedUtc = now, UpdatedUtc = now });
        var navyLoafer     = await Insert(new { UserId = userId, Name = "Navy Suede Loafer",   Category = "Shoes",    Subcategory = "Loafer",      Color = "navy",     Season = "all",    FormalityLevel = 3, Brand = (string?)null, Notes = (string?)null, CreatedUtc = now, UpdatedUtc = now });

        // Outerwear
        var navyBlazer     = await Insert(new { UserId = userId, Name = "Navy Slim Blazer",    Category = "Outerwear", Subcategory = "Blazer",     Color = "navy",     Season = "all",    FormalityLevel = 4, Brand = (string?)null, Notes = (string?)null, CreatedUtc = now, UpdatedUtc = now });
        var oliveBomber    = await Insert(new { UserId = userId, Name = "Olive Bomber Jacket", Category = "Outerwear", Subcategory = "Bomber",     Color = "olive",    Season = "fall",   FormalityLevel = 2, Brand = (string?)null, Notes = (string?)null, CreatedUtc = now, UpdatedUtc = now });

        return new ItemIds
        {
            NavyPrint       = navyPrint,
            WhiteOxford     = whiteOxford,
            GrayTee         = grayTee,
            BlackHenley     = blackHenley,
            BurgundySweater = burgundySweater,
            DarkJeans       = darkJeans,
            GrayChino       = grayChino,
            KhakiChino      = khakiChino,
            BrownBoot       = brownBoot,
            WhiteSneaker    = whiteSneaker,
            NavyLoafer      = navyLoafer,
            NavyBlazer      = navyBlazer,
            OliveBomber     = oliveBomber,
        };
    }

    // ── Occasions ─────────────────────────────────────────────────────────────

    private static async Task<Dictionary<string, int>> LoadOccasionIdsAsync(System.Data.IDbConnection connection)
    {
        var rows = await connection.QueryAsync<(string Name, int Id)>(
            "SELECT Name, Id FROM Occasions WHERE IsActive = 1");
        return rows.ToDictionary(r => r.Name, r => r.Id);
    }

    // ── Rules ─────────────────────────────────────────────────────────────────

    private static async Task SeedRulesAsync(
        System.Data.IDbConnection connection,
        int userId,
        ItemIds items,
        Dictionary<string, int> occasionIds)
    {
        var now = DateTime.UtcNow.ToString("o");
        occasionIds.TryGetValue("date_night", out var dateNightId);

        async Task InsertRule(object rule) =>
            await connection.ExecuteAsync("""
                INSERT INTO CompatibilityRules
                    (UserId, CreatedByUserId, SourceItemId, SourceCategory, TargetItemId, TargetCategory,
                     RuleType, OccasionId, Season, Priority, Notes, IsActive, CreatedUtc, UpdatedUtc)
                VALUES
                    (@UserId, @UserId, @SourceItemId, @SourceCategory, @TargetItemId, @TargetCategory,
                     @RuleType, @OccasionId, @Season, @Priority, @Notes, 1, @Now, @Now)
                """, rule);

        // R1 — Navy print shirt best with dark jeans (stylist, all-occasion)
        await InsertRule(new { UserId = userId, SourceItemId = items.NavyPrint, SourceCategory = (string?)null, TargetItemId = items.DarkJeans, TargetCategory = (string?)null, RuleType = "best_with", OccasionId = (int?)null, Season = (string?)null, Priority = "stylist", Notes = "Navy shirt is a standout pairing with dark denim", Now = now });

        // R2 — Brown chelsea boot best with dark jeans in fall (stylist)
        await InsertRule(new { UserId = userId, SourceItemId = items.BrownBoot, SourceCategory = (string?)null, TargetItemId = items.DarkJeans, TargetCategory = (string?)null, RuleType = "best_with", OccasionId = (int?)null, Season = "fall", Priority = "stylist", Notes = "Brown Chelsea boots best with dark jeans in fall", Now = now });

        // R3 — Navy blazer works with any top (category rule)
        await InsertRule(new { UserId = userId, SourceItemId = items.NavyBlazer, SourceCategory = (string?)null, TargetItemId = (int?)null, TargetCategory = "Top", RuleType = "works_with", OccasionId = (int?)null, Season = (string?)null, Priority = "medium", Notes = "Navy blazer works over any top", Now = now });

        // R4 — General top-to-bottom compatibility baseline (category rule)
        await InsertRule(new { UserId = userId, SourceItemId = (int?)null, SourceCategory = "Top", TargetItemId = (int?)null, TargetCategory = "Bottom", RuleType = "works_with", OccasionId = (int?)null, Season = (string?)null, Priority = "low", Notes = (string?)null, Now = now });

        // R5 — Gray tee avoid gray chino (tone-on-tone clash)
        await InsertRule(new { UserId = userId, SourceItemId = items.GrayTee, SourceCategory = (string?)null, TargetItemId = items.GrayChino, TargetCategory = (string?)null, RuleType = "avoid_with", OccasionId = (int?)null, Season = (string?)null, Priority = "medium", Notes = "Tone-on-tone gray is a clash — avoid", Now = now });

        // R6 — Navy blazer avoid white sneaker on date night (stylist)
        if (dateNightId > 0)
            await InsertRule(new { UserId = userId, SourceItemId = items.NavyBlazer, SourceCategory = (string?)null, TargetItemId = items.WhiteSneaker, TargetCategory = (string?)null, RuleType = "avoid_with", OccasionId = (int?)dateNightId, Season = (string?)null, Priority = "stylist", Notes = "Blazer with white sneakers is too casual for date night", Now = now });
    }

    // ── Helper ────────────────────────────────────────────────────────────────

    private sealed class ItemIds
    {
        public int NavyPrint       { get; init; }
        public int WhiteOxford     { get; init; }
        public int GrayTee         { get; init; }
        public int BlackHenley     { get; init; }
        public int BurgundySweater { get; init; }
        public int DarkJeans       { get; init; }
        public int GrayChino       { get; init; }
        public int KhakiChino      { get; init; }
        public int BrownBoot       { get; init; }
        public int WhiteSneaker    { get; init; }
        public int NavyLoafer      { get; init; }
        public int NavyBlazer      { get; init; }
        public int OliveBomber     { get; init; }
    }
}
