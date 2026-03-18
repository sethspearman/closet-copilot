namespace ClosetCopilot.Core.DTOs.Wardrobe;

public class WardrobeItemDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? Subcategory { get; set; }
    public string Color { get; set; } = string.Empty;
    public string? SecondaryColor { get; set; }
    public string? Pattern { get; set; }
    public string Season { get; set; } = string.Empty;
    public int FormalityLevel { get; set; }
    public string? Brand { get; set; }
    public string? Notes { get; set; }
    public string? FitNotes { get; set; }
    public bool IsActive { get; set; }
    public bool IsOwned { get; set; }
}
