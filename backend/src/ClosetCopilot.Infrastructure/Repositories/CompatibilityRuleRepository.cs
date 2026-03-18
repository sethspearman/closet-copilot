using ClosetCopilot.Core.Interfaces;
using ClosetCopilot.Core.Models;
using Dapper;

namespace ClosetCopilot.Infrastructure.Repositories;

public class CompatibilityRuleRepository : ICompatibilityRuleRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public CompatibilityRuleRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<CompatibilityRule>> GetByUserIdAsync(int userId)
    {
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<CompatibilityRule>(
            "SELECT * FROM CompatibilityRules WHERE UserId = @UserId AND IsActive = 1 ORDER BY Priority DESC, CreatedUtc",
            new { UserId = userId });
    }

    public async Task<CompatibilityRule?> GetByIdAsync(int id, int userId)
    {
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<CompatibilityRule>(
            "SELECT * FROM CompatibilityRules WHERE Id = @Id AND UserId = @UserId AND IsActive = 1",
            new { Id = id, UserId = userId });
    }

    public async Task<IEnumerable<CompatibilityRule>> GetActiveRulesForUserAsync(int userId)
    {
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<CompatibilityRule>(
            "SELECT * FROM CompatibilityRules WHERE UserId = @UserId AND IsActive = 1",
            new { UserId = userId });
    }

    public async Task<int> CreateAsync(CompatibilityRule rule)
    {
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleAsync<int>("""
            INSERT INTO CompatibilityRules
                (UserId, CreatedByUserId, SourceItemId, SourceCategory, TargetItemId, TargetCategory,
                 RuleType, OccasionId, Season, Priority, Notes, IsActive, CreatedUtc, UpdatedUtc)
            VALUES
                (@UserId, @CreatedByUserId, @SourceItemId, @SourceCategory, @TargetItemId, @TargetCategory,
                 @RuleType, @OccasionId, @Season, @Priority, @Notes, 1, @CreatedUtc, @UpdatedUtc);
            SELECT last_insert_rowid();
            """,
            new
            {
                rule.UserId,
                rule.CreatedByUserId,
                rule.SourceItemId,
                rule.SourceCategory,
                rule.TargetItemId,
                rule.TargetCategory,
                rule.RuleType,
                rule.OccasionId,
                rule.Season,
                rule.Priority,
                rule.Notes,
                CreatedUtc = DateTime.UtcNow.ToString("o"),
                UpdatedUtc = DateTime.UtcNow.ToString("o")
            });
    }

    public async Task UpdateAsync(CompatibilityRule rule)
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.ExecuteAsync("""
            UPDATE CompatibilityRules SET
                SourceItemId    = @SourceItemId,
                SourceCategory  = @SourceCategory,
                TargetItemId    = @TargetItemId,
                TargetCategory  = @TargetCategory,
                RuleType        = @RuleType,
                OccasionId      = @OccasionId,
                Season          = @Season,
                Priority        = @Priority,
                Notes           = @Notes,
                UpdatedUtc      = @UpdatedUtc
            WHERE Id = @Id AND UserId = @UserId
            """,
            new
            {
                rule.Id,
                rule.UserId,
                rule.SourceItemId,
                rule.SourceCategory,
                rule.TargetItemId,
                rule.TargetCategory,
                rule.RuleType,
                rule.OccasionId,
                rule.Season,
                rule.Priority,
                rule.Notes,
                UpdatedUtc = DateTime.UtcNow.ToString("o")
            });
    }

    public async Task DeleteAsync(int id, int userId)
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.ExecuteAsync(
            "UPDATE CompatibilityRules SET IsActive = 0, UpdatedUtc = @UpdatedUtc WHERE Id = @Id AND UserId = @UserId",
            new { Id = id, UserId = userId, UpdatedUtc = DateTime.UtcNow.ToString("o") });
    }
}
