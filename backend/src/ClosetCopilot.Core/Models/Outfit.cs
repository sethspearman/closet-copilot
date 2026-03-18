namespace ClosetCopilot.Core.Models;

public class Outfit
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int? OccasionId { get; set; }
    public string? Name { get; set; }
    public double Score { get; set; }
    public string? Notes { get; set; }
    public bool IsSaved { get; set; } = false;
    public bool IsFavorite { get; set; } = false;

    // generated | saved_by_user | created_by_stylist
    public string SourceType { get; set; } = "generated";

    public DateTime CreatedUtc { get; set; }
    public DateTime UpdatedUtc { get; set; }

    // Populated when loading a full outfit
    public List<OutfitItem> Items { get; set; } = new();
}
