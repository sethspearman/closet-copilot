using System.ComponentModel.DataAnnotations;

namespace ClosetCopilot.Core.DTOs.Recommendations;

public class RecommendationRequest
{
    [Required]
    public string Occasion { get; set; } = string.Empty;

    public string? Season { get; set; }
    public int? AnchorItemId { get; set; }
    public string? DesiredDressiness { get; set; }
}
