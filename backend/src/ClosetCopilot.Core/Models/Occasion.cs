namespace ClosetCopilot.Core.Models;

public class Occasion
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;           // slug: date_night, casual, etc.
    public string? Description { get; set; }
    public int FormalityLevel { get; set; }                    // 1–5, used for scoring alignment
    public bool IsActive { get; set; } = true;
}
