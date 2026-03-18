using ClosetCopilot.Core.Models;

namespace ClosetCopilot.Core.Interfaces;

public interface IOccasionRepository
{
    Task<IEnumerable<Occasion>> GetAllActiveAsync();
    Task<Occasion?> GetByNameAsync(string name);
}
