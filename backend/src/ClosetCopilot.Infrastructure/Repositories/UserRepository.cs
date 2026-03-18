using ClosetCopilot.Core.Interfaces;
using ClosetCopilot.Core.Models;
using Dapper;

namespace ClosetCopilot.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public UserRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<User>(
            "SELECT * FROM Users WHERE Email = @Email AND IsActive = 1",
            new { Email = email });
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<User>(
            "SELECT * FROM Users WHERE Id = @Id AND IsActive = 1",
            new { Id = id });
    }

    public async Task<int> CreateAsync(User user)
    {
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleAsync<int>("""
            INSERT INTO Users (Email, PasswordHash, FirstName, LastName, IsActive, CreatedUtc, UpdatedUtc)
            VALUES (@Email, @PasswordHash, @FirstName, @LastName, 1, @CreatedUtc, @UpdatedUtc);
            SELECT last_insert_rowid();
            """,
            new
            {
                user.Email,
                user.PasswordHash,
                user.FirstName,
                user.LastName,
                CreatedUtc = DateTime.UtcNow.ToString("o"),
                UpdatedUtc = DateTime.UtcNow.ToString("o")
            });
    }
}
