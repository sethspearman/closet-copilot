namespace ClosetCopilot.Api.Contracts.Wardrobe;

public sealed record WardrobeItemDto(
    long Id,
    string Name,
    string Category,
    string Subcategory,
    string Color,
    string Season,
    string FormalityLevel);
