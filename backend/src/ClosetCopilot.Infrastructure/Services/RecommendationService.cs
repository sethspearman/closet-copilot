using ClosetCopilot.Core.DTOs.Recommendations;
using ClosetCopilot.Core.Interfaces;
using ClosetCopilot.Core.Models;

namespace ClosetCopilot.Infrastructure.Services;

public class RecommendationService : IRecommendationService
{
    private readonly IWardrobeRepository _wardrobe;
    private readonly ICompatibilityRuleRepository _rules;
    private readonly IOccasionRepository _occasions;

    public RecommendationService(
        IWardrobeRepository wardrobe,
        ICompatibilityRuleRepository rules,
        IOccasionRepository occasions)
    {
        _wardrobe = wardrobe;
        _rules = rules;
        _occasions = occasions;
    }

    public async Task<RecommendationResponse> GenerateAsync(int userId, RecommendationRequest request)
    {
        // Step 1 — Resolve occasion
        var occasion = await _occasions.GetByNameAsync(request.Occasion);
        if (occasion is null)
            return Fail($"Unknown occasion '{request.Occasion}'. Valid occasions: casual, weekend, travel, smart_casual, date_night, dinner_out, business_casual.");

        // Step 2 — Load wardrobe (active + owned)
        var allItems = (await _wardrobe.GetByUserIdAsync(userId))
            .Where(i => i.IsOwned)
            .ToList();

        var rules = (await _rules.GetActiveRulesForUserAsync(userId)).ToList();

        // Step 3 — Filter by season and formality context
        var contextItems = allItems
            .Where(i => MatchesSeason(i, request.Season))
            .Where(i => MatchesFormality(i, occasion))
            .ToList();

        if (contextItems.Count == 0)
            return Fail("No wardrobe items found for the requested occasion and season. Try adding more items or selecting a different season.");

        // Step 4 — Partition by role
        var tops     = contextItems.Where(i => i.Category.Equals("Top",       StringComparison.OrdinalIgnoreCase)).ToList();
        var bottoms  = contextItems.Where(i => i.Category.Equals("Bottom",    StringComparison.OrdinalIgnoreCase)).ToList();
        var shoes    = contextItems.Where(i => i.Category.Equals("Shoes",     StringComparison.OrdinalIgnoreCase)).ToList();
        var outerwear = contextItems.Where(i => i.Category.Equals("Outerwear", StringComparison.OrdinalIgnoreCase)).ToList();

        var missing = new List<string>();
        if (tops.Count == 0)    missing.Add("tops");
        if (bottoms.Count == 0) missing.Add("bottoms");
        if (shoes.Count == 0)   missing.Add("shoes");

        if (missing.Count > 0)
            return Fail($"Not enough items to build outfits for '{request.Occasion}'. Missing categories: {string.Join(", ", missing)}.");

        // Step 5 — Apply anchor item (forces one role bucket to a single item)
        if (request.AnchorItemId.HasValue)
        {
            var anchor = allItems.FirstOrDefault(i => i.Id == request.AnchorItemId.Value);
            if (anchor is null)
                return Fail($"Anchor item {request.AnchorItemId} not found or not available.");

            switch (anchor.Category.ToLowerInvariant())
            {
                case "top":      tops     = [anchor]; break;
                case "bottom":   bottoms  = [anchor]; break;
                case "shoes":    shoes    = [anchor]; break;
                case "outerwear": outerwear = [anchor]; break;
                default:
                    return Fail($"Anchor item category '{anchor.Category}' is not supported for outfit building.");
            }
        }

        // Step 6 — Build candidate outfits
        var candidates = BuildCandidates(tops, bottoms, shoes, outerwear).ToList();

        // Step 7 — Hard-reject negative rule violations
        var validCandidates = candidates
            .Where(c => !ViolatesNegativeRules(c, rules, request, occasion))
            .ToList();

        if (validCandidates.Count == 0)
            return Fail("No valid outfits found. Your compatibility rules may be too restrictive for this occasion and season. Try relaxing some rules or adding more wardrobe items.");

        // Step 8 — Score
        foreach (var candidate in validCandidates)
            ScoreCandidate(candidate, rules, occasion, request);

        // Step 9 — Rank, deduplicate, return top 5
        var results = SelectTopOutfits(validCandidates, maxResults: 5);

        return new RecommendationResponse
        {
            Outfits = results.Select(ToOutfitResult).ToList()
        };
    }

    // ── Filtering ─────────────────────────────────────────────────────────────

    private static bool MatchesSeason(WardrobeItem item, string? season)
    {
        if (string.IsNullOrWhiteSpace(season)) return true;
        return item.Season.Equals("all",   StringComparison.OrdinalIgnoreCase)
            || item.Season.Equals(season,  StringComparison.OrdinalIgnoreCase);
    }

    private static bool MatchesFormality(WardrobeItem item, Occasion occasion)
    {
        return Math.Abs(item.FormalityLevel - occasion.FormalityLevel) <= 2;
    }

    // ── Candidate building ────────────────────────────────────────────────────

    private static IEnumerable<CandidateOutfit> BuildCandidates(
        List<WardrobeItem> tops,
        List<WardrobeItem> bottoms,
        List<WardrobeItem> shoes,
        List<WardrobeItem> outerwear)
    {
        foreach (var top in tops)
        foreach (var bottom in bottoms)
        foreach (var shoe in shoes)
        {
            yield return new CandidateOutfit(top, bottom, shoe, null);

            foreach (var outer in outerwear)
                yield return new CandidateOutfit(top, bottom, shoe, outer);
        }
    }

    // ── Negative rule enforcement ─────────────────────────────────────────────

    private static bool ViolatesNegativeRules(
        CandidateOutfit candidate,
        List<CompatibilityRule> rules,
        RecommendationRequest request,
        Occasion occasion)
    {
        foreach (var rule in rules)
        {
            if (rule.RuleType != "avoid_with") continue;
            if (!RuleContextMatches(rule, request, occasion)) continue;

            // Check both directions (rules are authored as A→B but mean A conflicts with B)
            if (RuleMatchesPair(rule, candidate) || RuleMatchesPairReversed(rule, candidate))
                return true;
        }
        return false;
    }

    // ── Scoring ───────────────────────────────────────────────────────────────

    private static void ScoreCandidate(
        CandidateOutfit candidate,
        List<CompatibilityRule> rules,
        Occasion occasion,
        RecommendationRequest request)
    {
        double score = 0.30; // every surviving candidate starts here

        // Evaluate each item pair once, applying the highest-weight matching rule
        var items = candidate.Items;
        for (var i = 0; i < items.Count; i++)
        for (var j = i + 1; j < items.Count; j++)
        {
            double bestBoost = 0;
            string? bestNote = null;

            foreach (var rule in rules)
            {
                if (rule.RuleType == "avoid_with") continue;
                if (!RuleContextMatches(rule, request, occasion)) continue;

                var pairMatch = RuleMatchesPair(rule, items[i], items[j])
                             || RuleMatchesPair(rule, items[j], items[i]);
                if (!pairMatch) continue;

                double boost = GetRuleWeight(rule);
                if (boost > bestBoost)
                {
                    bestBoost = boost;
                    bestNote  = BuildRuleNote(rule, items[i], items[j]);
                }
            }

            if (bestBoost > 0)
            {
                score += bestBoost;
                if (bestNote is not null) candidate.Notes.Add(bestNote);
            }
        }

        // Formality alignment
        var avgFormality = candidate.Items.Average(i => i.FormalityLevel);
        var formalityDiff = Math.Abs(avgFormality - occasion.FormalityLevel);
        if (formalityDiff <= 1)      { score += 0.20; candidate.Notes.Add($"Formality is well-matched for {FormatName(occasion.Name)}"); }
        else if (formalityDiff <= 2) { score += 0.10; }

        // Season alignment
        if (!string.IsNullOrWhiteSpace(request.Season))
        {
            var seasonSpecific = candidate.Items.Count(i => i.Season.Equals(request.Season, StringComparison.OrdinalIgnoreCase));
            if (seasonSpecific == candidate.Items.Count)       { score += 0.10; candidate.Notes.Add($"Ideal for {request.Season}"); }
            else if (seasonSpecific > 0)                       { score += 0.05; }
        }

        // Outerwear completeness bonus
        if (candidate.Outer is not null)
        {
            score += 0.05;
            candidate.Notes.Add($"Layered with {candidate.Outer.Name}");
        }

        // Default note if none generated
        if (candidate.Notes.Count == 0)
            candidate.Notes.Add(score >= 0.60
                ? $"Good {FormatName(occasion.Name)} combination"
                : $"Works for {FormatName(occasion.Name)}");

        candidate.Score = Math.Round(Math.Min(1.0, score), 2);
    }

    private static double GetRuleWeight(CompatibilityRule rule) => rule.RuleType switch
    {
        "best_with"  when rule.Priority == "stylist" => 0.25,
        "best_with"                                  => 0.15,
        "works_with" when rule.Priority == "stylist" => 0.15,
        "works_with"                                 => 0.08,
        _                                            => 0.0
    };

    private static string BuildRuleNote(CompatibilityRule rule, WardrobeItem a, WardrobeItem b)
    {
        if (!string.IsNullOrWhiteSpace(rule.Notes)) return rule.Notes;
        return rule.RuleType == "best_with"
            ? $"Great pairing: {a.Name} with {b.Name}"
            : $"{a.Name} pairs well with {b.Name}";
    }

    // ── Rule matching helpers ─────────────────────────────────────────────────

    private static bool RuleContextMatches(CompatibilityRule rule, RecommendationRequest request, Occasion occasion)
    {
        if (rule.OccasionId.HasValue && rule.OccasionId != occasion.Id) return false;
        if (!string.IsNullOrWhiteSpace(rule.Season) && !string.IsNullOrWhiteSpace(request.Season)
            && !rule.Season.Equals(request.Season, StringComparison.OrdinalIgnoreCase)) return false;
        return true;
    }

    // Check if rule fires when item A is the source and item B is the target
    private static bool RuleMatchesPair(CompatibilityRule rule, WardrobeItem source, WardrobeItem target)
    {
        bool sourceMatch =
            (rule.SourceItemId.HasValue   && rule.SourceItemId == source.Id) ||
            (!rule.SourceItemId.HasValue  && rule.SourceCategory != null &&
             rule.SourceCategory.Equals(source.Category, StringComparison.OrdinalIgnoreCase));

        bool targetMatch =
            (rule.TargetItemId.HasValue   && rule.TargetItemId == target.Id) ||
            (!rule.TargetItemId.HasValue  && rule.TargetCategory != null &&
             rule.TargetCategory.Equals(target.Category, StringComparison.OrdinalIgnoreCase));

        return sourceMatch && targetMatch;
    }

    // Overload: checks both directions within a single candidate (for avoid_with enforcement)
    private static bool RuleMatchesPair(CompatibilityRule rule, CandidateOutfit candidate)
    {
        var items = candidate.Items;
        for (var i = 0; i < items.Count; i++)
        for (var j = i + 1; j < items.Count; j++)
            if (RuleMatchesPair(rule, items[i], items[j])) return true;
        return false;
    }

    private static bool RuleMatchesPairReversed(CompatibilityRule rule, CandidateOutfit candidate)
    {
        var items = candidate.Items;
        for (var i = 0; i < items.Count; i++)
        for (var j = i + 1; j < items.Count; j++)
            if (RuleMatchesPair(rule, items[j], items[i])) return true;
        return false;
    }

    // ── Selection and deduplication ───────────────────────────────────────────

    private static List<CandidateOutfit> SelectTopOutfits(List<CandidateOutfit> candidates, int maxResults)
    {
        // Sort by score desc, then by sort key asc for determinism on ties
        var sorted = candidates
            .OrderByDescending(c => c.Score)
            .ThenBy(c => c.SortKey)
            .ToList();

        var selected = new List<CandidateOutfit>();

        foreach (var candidate in sorted)
        {
            // Skip near-duplicates: outfits that share all 3 required roles with an already-selected outfit
            if (selected.Any(s => SharesRequiredRoles(s, candidate)))
                continue;

            selected.Add(candidate);
            if (selected.Count >= maxResults) break;
        }

        return selected;
    }

    private static bool SharesRequiredRoles(CandidateOutfit a, CandidateOutfit b)
    {
        return a.Top.Id    == b.Top.Id
            && a.Bottom.Id == b.Bottom.Id
            && a.Shoes.Id  == b.Shoes.Id;
    }

    // ── DTO mapping ───────────────────────────────────────────────────────────

    private static OutfitResult ToOutfitResult(CandidateOutfit candidate)
    {
        var items = new List<OutfitItemResult>
        {
            ToItemResult("top",    candidate.Top),
            ToItemResult("bottom", candidate.Bottom),
            ToItemResult("shoes",  candidate.Shoes),
        };
        if (candidate.Outer is not null)
            items.Add(ToItemResult("outerwear", candidate.Outer));

        return new OutfitResult
        {
            Score = candidate.Score,
            Items  = items,
            Notes  = candidate.Notes,
        };
    }

    private static OutfitItemResult ToItemResult(string role, WardrobeItem item) => new()
    {
        Role     = role,
        ItemId   = item.Id,
        Name     = item.Name,
        Category = item.Category,
        Color    = item.Color,
    };

    // ── Utility ───────────────────────────────────────────────────────────────

    private static RecommendationResponse Fail(string message) =>
        new() { Outfits = [], Message = message };

    private static string FormatName(string slug) =>
        slug.Replace('_', ' ');

    // ── Private working model ─────────────────────────────────────────────────

    private sealed class CandidateOutfit
    {
        public WardrobeItem  Top    { get; }
        public WardrobeItem  Bottom { get; }
        public WardrobeItem  Shoes  { get; }
        public WardrobeItem? Outer  { get; }

        public double       Score { get; set; }
        public List<string> Notes { get; } = [];

        // Composite sort key — deterministic tie-breaking
        public string SortKey => $"{Top.Id:D6}-{Bottom.Id:D6}-{Shoes.Id:D6}-{Outer?.Id ?? 0:D6}";

        // All items in role order
        public List<WardrobeItem> Items { get; }

        public CandidateOutfit(WardrobeItem top, WardrobeItem bottom, WardrobeItem shoes, WardrobeItem? outer)
        {
            Top    = top;
            Bottom = bottom;
            Shoes  = shoes;
            Outer  = outer;
            Items  = outer is null
                ? [top, bottom, shoes]
                : [top, bottom, shoes, outer];
        }
    }
}
