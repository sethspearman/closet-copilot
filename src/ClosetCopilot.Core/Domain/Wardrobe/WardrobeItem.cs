namespace ClosetCopilot.Core.Domain.Wardrobe;

public sealed class WardrobeItem
{
    public long Id { get; init; }

    public long UserId { get; init; }

    public required string Name { get; init; }

    public required string Category { get; init; }

    public required string Subcategory { get; init; }

    public required string Color { get; init; }

    public required string Season { get; init; }

    public required string FormalityLevel { get; init; }
}
