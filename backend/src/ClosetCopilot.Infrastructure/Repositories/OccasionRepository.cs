using ClosetCopilot.Core.Interfaces;
using ClosetCopilot.Core.Models;
using Dapper;

namespace ClosetCopilot.Infrastructure.Repositories;

public class OccasionRepository : IOccasionRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public OccasionRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<Occasion>> GetAllActiveAsync()
    {
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<Occasion>(
            "SELECT * FROM Occasions WHERE IsActive = 1 ORDER BY FormalityLevel, Name");
    }

    public async Task<Occasion?> GetByNameAsync(string name)
    {
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<Occasion>(
            "SELECT * FROM Occasions WHERE Name = @Name AND IsActive = 1",
            new { Name = name });
    }
}
