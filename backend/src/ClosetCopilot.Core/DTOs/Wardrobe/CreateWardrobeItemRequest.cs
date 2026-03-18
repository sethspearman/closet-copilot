using System.ComponentModel.DataAnnotations;

namespace ClosetCopilot.Core.DTOs.Wardrobe;

public class CreateWardrobeItemRequest
{
    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Category { get; set; } = string.Empty;

    public string? Subcategory { get; set; }

    [Required]
    public string Color { get; set; } = string.Empty;

    public string? SecondaryColor { get; set; }
    public string? Pattern { get; set; }

    [Required]
    public string Season { get; set; } = string.Empty;

    [Range(1, 5)]
    public int FormalityLevel { get; set; }

    public string? Brand { get; set; }
    public string? Notes { get; set; }
    public string? FitNotes { get; set; }
}
