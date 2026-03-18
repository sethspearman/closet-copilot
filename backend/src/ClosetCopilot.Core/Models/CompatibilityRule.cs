namespace ClosetCopilot.Core.Models;

public class CompatibilityRule
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int CreatedByUserId { get; set; }

    // Source: either a specific item or a category (not necessarily both)
    public int? SourceItemId { get; set; }
    public string? SourceCategory { get; set; }

    // Target: either a specific item or a category
    public int? TargetItemId { get; set; }
    public string? TargetCategory { get; set; }

    // works_with | avoid_with | best_with
    public string RuleType { get; set; } = string.Empty;

    // Optional context
    public int? OccasionId { get; set; }
    public string? Season { get; set; }

    // low | medium | high | stylist
    public string Priority { get; set; } = "medium";

    public string? Notes { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedUtc { get; set; }
    public DateTime UpdatedUtc { get; set; }
}
