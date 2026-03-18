namespace ClosetCopilot.Core.DTOs.Recommendations;

public class RecommendationResponse
{
    public List<OutfitResult> Outfits { get; set; } = new();
    public string? Message { get; set; }  // populated when no results found
}

public class OutfitResult
{
    public double Score { get; set; }
    public List<OutfitItemResult> Items { get; set; } = new();
    public List<string> Notes { get; set; } = new();
}

public class OutfitItemResult
{
    public string Role { get; set; } = string.Empty;
    public int ItemId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
}
