using System.Data;

namespace ClosetCopilot.Core.Interfaces;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}
