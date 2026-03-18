namespace ClosetCopilot.Api.Contracts.Recommendations;

public sealed record RecommendationRequest(
    string Occasion,
    string? Season,
    long? AnchorItemId,
    string? DesiredDressiness);
