using ClosetCopilot.Api.Contracts.Recommendations;
using ClosetCopilot.Api.Contracts.Wardrobe;
using ClosetCopilot.Api.Data;
using Microsoft.AspNetCore.Mvc;

namespace ClosetCopilot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class RecommendationsController : ControllerBase
{
    private readonly WardrobeStore _wardrobeStore;

    public RecommendationsController(WardrobeStore wardrobeStore)
    {
        _wardrobeStore = wardrobeStore;
    }

    [HttpPost]
    [ProducesResponseType(typeof(RecommendationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<RecommendationResponse>> Post(
        [FromBody] RecommendationRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Occasion))
        {
            return BadRequest(new
            {
                error = "Occasion is required.",
            });
        }

        var occasion = request.Occasion.Trim().ToLowerInvariant();
        var season = request.Season?.Trim();
        var dressiness = request.DesiredDressiness?.Trim();
        var items = await _wardrobeStore.GetAllAsync(cancellationToken);

        var tops = FilterCategory(items, "Top", season, dressiness);
        var bottoms = FilterCategory(items, "Bottom", season, dressiness);
        var shoes = FilterCategory(items, "Shoes", season, dressiness);

        if (tops.Count == 0 || bottoms.Count == 0 || shoes.Count == 0)
        {
            return Ok(new RecommendationResponse(Array.Empty<RecommendationOutfitDto>()));
        }

        var outfits = BuildOutfits(tops, bottoms, shoes, occasion, season, dressiness);
        var response = new RecommendationResponse(outfits);

        return Ok(response);
    }

    private static List<WardrobeItemDto> FilterCategory(
        IReadOnlyList<WardrobeItemDto> items,
        string category,
        string? season,
        string? dressiness)
    {
        var filtered = items
            .Where(item => string.Equals(item.Category, category, StringComparison.OrdinalIgnoreCase))
            .Where(item => season is null || string.Equals(item.Season, season, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (filtered.Count == 0)
        {
            filtered = items
                .Where(item => string.Equals(item.Category, category, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        if (string.IsNullOrWhiteSpace(dressiness))
        {
            return filtered.OrderBy(item => item.Id).ToList();
        }

        return filtered
            .OrderByDescending(item => string.Equals(item.FormalityLevel, dressiness, StringComparison.OrdinalIgnoreCase))
            .ThenBy(item => item.Id)
            .ToList();
    }

    private static IReadOnlyList<RecommendationOutfitDto> BuildOutfits(
        IReadOnlyList<WardrobeItemDto> tops,
        IReadOnlyList<WardrobeItemDto> bottoms,
        IReadOnlyList<WardrobeItemDto> shoes,
        string occasion,
        string? season,
        string? dressiness)
    {
        var scoredOutfits =
            (from top in tops
             from bottom in bottoms
             from shoe in shoes
             let score = ScoreOutfit(top, bottom, shoe, season, dressiness)
             select new
             {
                 Top = top,
                 Bottom = bottom,
                 Shoe = shoe,
                 Score = score,
                 Notes = BuildNotes(top, bottom, shoe, occasion, season, dressiness),
             })
            .OrderByDescending(result => result.Score)
            .ThenBy(result => result.Top.Id)
            .ThenBy(result => result.Bottom.Id)
            .ThenBy(result => result.Shoe.Id)
            .Take(3)
            .Select(result => new RecommendationOutfitDto(
                Math.Round(result.Score, 2),
                new List<RecommendationItemDto>
                {
                    new("top", result.Top.Id, result.Top.Name),
                    new("bottom", result.Bottom.Id, result.Bottom.Name),
                    new("shoes", result.Shoe.Id, result.Shoe.Name),
                },
                result.Notes))
            .ToList();

        return scoredOutfits;
    }

    private static decimal ScoreOutfit(
        WardrobeItemDto top,
        WardrobeItemDto bottom,
        WardrobeItemDto shoe,
        string? season,
        string? dressiness)
    {
        decimal score = 0.60m;

        score += ScoreSeason(top, season);
        score += ScoreSeason(bottom, season);
        score += ScoreSeason(shoe, season);

        score += ScoreDressiness(top, dressiness);
        score += ScoreDressiness(bottom, dressiness);
        score += ScoreDressiness(shoe, dressiness);

        score += ScoreColorHarmony(top.Color, bottom.Color, shoe.Color);

        return Math.Min(score, 0.99m);
    }

    private static decimal ScoreSeason(WardrobeItemDto item, string? season)
    {
        if (string.IsNullOrWhiteSpace(season))
        {
            return 0.03m;
        }

        return string.Equals(item.Season, season, StringComparison.OrdinalIgnoreCase)
            ? 0.08m
            : 0.01m;
    }

    private static decimal ScoreDressiness(WardrobeItemDto item, string? dressiness)
    {
        if (string.IsNullOrWhiteSpace(dressiness))
        {
            return 0.02m;
        }

        return string.Equals(item.FormalityLevel, dressiness, StringComparison.OrdinalIgnoreCase)
            ? 0.06m
            : 0.01m;
    }

    private static decimal ScoreColorHarmony(string topColor, string bottomColor, string shoeColor)
    {
        var normalizedTop = topColor.Trim().ToLowerInvariant();
        var normalizedBottom = bottomColor.Trim().ToLowerInvariant();
        var normalizedShoe = shoeColor.Trim().ToLowerInvariant();

        decimal score = 0.04m;

        if (normalizedTop != normalizedBottom)
        {
            score += 0.05m;
        }

        if (normalizedShoe is "brown" or "white" or "black")
        {
            score += 0.04m;
        }

        if (normalizedBottom is "navy" or "indigo" or "dark denim" or "charcoal" or "stone")
        {
            score += 0.04m;
        }

        return score;
    }

    private static IReadOnlyList<string> BuildNotes(
        WardrobeItemDto top,
        WardrobeItemDto bottom,
        WardrobeItemDto shoe,
        string occasion,
        string? season,
        string? dressiness)
    {
        var notes = new List<string>
        {
            $"Built for {occasion.Replace('_', ' ')}",
        };

        if (!string.IsNullOrWhiteSpace(season) &&
            string.Equals(top.Season, season, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(bottom.Season, season, StringComparison.OrdinalIgnoreCase))
        {
            notes.Add($"Strong {season.ToLowerInvariant()} match across the core pieces");
        }

        if (!string.IsNullOrWhiteSpace(dressiness) &&
            string.Equals(top.FormalityLevel, dressiness, StringComparison.OrdinalIgnoreCase))
        {
            notes.Add($"The top sets the outfit to a {dressiness.ToLowerInvariant()} feel");
        }

        if (shoe.Color.Equals("Brown", StringComparison.OrdinalIgnoreCase) ||
            shoe.Color.Equals("White", StringComparison.OrdinalIgnoreCase) ||
            shoe.Color.Equals("Black", StringComparison.OrdinalIgnoreCase))
        {
            notes.Add($"{shoe.Color} shoes keep the combination versatile");
        }

        if (top.Color.Equals(bottom.Color, StringComparison.OrdinalIgnoreCase))
        {
            notes.Add("The matching colors make this feel more coordinated");
        }
        else
        {
            notes.Add("The color contrast keeps the outfit from feeling flat");
        }

        return notes;
    }
}
