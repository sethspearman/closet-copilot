using ClosetCopilot.Core.Models;

namespace ClosetCopilot.Core.Interfaces;

public interface IOutfitRepository
{
    Task<IEnumerable<Outfit>> GetSavedByUserIdAsync(int userId);
    Task<Outfit?> GetByIdAsync(int id, int userId);
    Task<int> SaveOutfitAsync(Outfit outfit);
    Task SetFavoriteAsync(int id, int userId, bool isFavorite);
}
