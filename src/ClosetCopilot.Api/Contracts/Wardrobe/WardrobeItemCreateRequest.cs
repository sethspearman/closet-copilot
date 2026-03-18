namespace ClosetCopilot.Api.Contracts.Wardrobe;

public sealed record WardrobeItemCreateRequest(
    string Name,
    string Category,
    string Subcategory,
    string Color,
    string Season,
    string FormalityLevel);
