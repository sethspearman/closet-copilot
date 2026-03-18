namespace ClosetCopilot.Core.Models;

public class OutfitItem
{
    public int Id { get; set; }
    public int OutfitId { get; set; }
    public int WardrobeItemId { get; set; }

    // top | bottom | shoes | outerwear | accessory
    public string Role { get; set; } = string.Empty;

    public int SortOrder { get; set; }

    // Populated when loading full outfit details
    public WardrobeItem? Item { get; set; }
}
