namespace ClosetCopilot.Core.Models;

public class WardrobeItem
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;      // Top, Bottom, Shoes, Outerwear, Accessory
    public string? Subcategory { get; set; }                   // Tee, Hoodie, Sport Coat, Jeans, Chino, Boot, etc.
    public string Color { get; set; } = string.Empty;
    public string? SecondaryColor { get; set; }
    public string? Pattern { get; set; }
    public string Season { get; set; } = string.Empty;         // spring, summer, fall, winter, all
    public int FormalityLevel { get; set; }                    // 1 (very casual) – 5 (formal)
    public string? Brand { get; set; }
    public string? Notes { get; set; }
    public string? FitNotes { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsOwned { get; set; } = true;
    public DateTime CreatedUtc { get; set; }
    public DateTime UpdatedUtc { get; set; }
}
