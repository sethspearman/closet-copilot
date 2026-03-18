using ClosetCopilot.Core.Models;

namespace ClosetCopilot.Core.Interfaces;

public interface ICompatibilityRuleRepository
{
    Task<IEnumerable<CompatibilityRule>> GetByUserIdAsync(int userId);
    Task<CompatibilityRule?> GetByIdAsync(int id, int userId);
    Task<int> CreateAsync(CompatibilityRule rule);
    Task UpdateAsync(CompatibilityRule rule);
    Task DeleteAsync(int id, int userId);

    // Used by recommendation engine
    Task<IEnumerable<CompatibilityRule>> GetActiveRulesForUserAsync(int userId);
}
