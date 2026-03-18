using ClosetCopilot.Core.DTOs.Recommendations;

namespace ClosetCopilot.Core.Interfaces;

public interface IRecommendationService
{
    Task<RecommendationResponse> GenerateAsync(int userId, RecommendationRequest request);
}
