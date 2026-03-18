namespace ClosetCopilot.Api.Contracts.Recommendations;

public sealed record RecommendationResponse(
    IReadOnlyList<RecommendationOutfitDto> Outfits);

public sealed record RecommendationOutfitDto(
    decimal Score,
    IReadOnlyList<RecommendationItemDto> Items,
    IReadOnlyList<string> Notes);

public sealed record RecommendationItemDto(
    string Role,
    long ItemId,
    string Name);
