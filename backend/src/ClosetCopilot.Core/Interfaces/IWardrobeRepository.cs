using ClosetCopilot.Core.Models;

namespace ClosetCopilot.Core.Interfaces;

public interface IWardrobeRepository
{
    Task<IEnumerable<WardrobeItem>> GetByUserIdAsync(int userId);
    Task<WardrobeItem?> GetByIdAsync(int id, int userId);
    Task<int> CreateAsync(WardrobeItem item);
    Task UpdateAsync(WardrobeItem item);
    Task DeleteAsync(int id, int userId);
}
