# PRD: Recommendation Engine

## Purpose

Generate outfit combinations from a user's wardrobe using deterministic, rule-based logic.

This engine is the core value of the product. It should produce reliable, confidence-building outfit suggestions rather than experimental or highly subjective fashion advice.

---

## Design Philosophy

- correctness over cleverness
- explicit rules over vague heuristics
- clarity over novelty
- deterministic behavior over black-box magic
- human stylist logic first

---

## Inputs

Required:
- occasion

Optional:
- season
- weather band
- desired dressiness
- anchor item
- user preference overrides

Example input:
```json
{
  "occasion": "date_night",
  "season": "fall",
  "anchorItemId": null,
  "desiredDressiness": "smart_casual"
}
```

---

## Output

Return 3-5 outfit recommendations when possible.

Each outfit should contain:
- top
- bottom
- shoes
- optional outerwear
- optional accessory later

Each recommendation should also include:
- score
- summary note
- explanation list
- warnings if relevant

Example output:
```json
{
  "outfits": [
    {
      "score": 0.92,
      "items": [
        { "role": "top", "itemId": 12, "name": "Navy Print Shirt" },
        { "role": "bottom", "itemId": 5, "name": "Dark Jeans" },
        { "role": "shoes", "itemId": 18, "name": "Brown Boots" }
      ],
      "notes": [
        "Strong date night combination",
        "Works well for cool weather"
      ]
    }
  ]
}
```

---

## Rule Types

### Positive Rules
Indicate combinations that work.

Examples:
- shirt A works with jeans B
- jacket C works with shirt D
- shoe E works with pants F

### Negative Rules
Indicate combinations that must not be returned.

Examples:
- quarter zip G not with gray pants
- item H avoid with item I

### Preferred Rules
Indicate stronger positive pairings than ordinary compatibility.

Examples:
- sport coat works best with dark jeans
- brown shoes best with brown pants or dark denim

### Contextual Rules
Apply only in specific contexts.

Examples:
- only for fall/winter
- only for date night
- only for business casual

---

## Recommendation Logic

### Step 1: Start With Active Items
Filter wardrobe to active, owned items only.

### Step 2: Filter by Context
Reduce candidate items by:
- occasion
- season
- weather band
- dressiness target

### Step 3: Build Candidate Sets
Construct outfit combinations from available roles:
- top
- bottom
- shoes
- optional outerwear

### Step 4: Apply Negative Rules
Reject any outfit that violates:
- item-to-item avoid rules
- category-to-category avoid rules
- context-specific exclusions

This is a hard stop. A rule violation should disqualify an outfit.

### Step 5: Apply Positive Rules
Boost combinations supported by:
- explicit item-level works_with rules
- category-level compatibility
- contextual relevance
- stylist approvals

### Step 6: Score Outfits
Consider:
1. explicit stylist-approved pairings
2. occasion match
3. season/weather match
4. formality alignment
5. color harmony
6. anchor item satisfaction
7. completeness of outfit

### Step 7: Rank and Return
Sort by score descending and return the top 3-5 distinct outfits.

---

## Scoring Guidance

Use weighted scoring.

Suggested priority:
1. explicit stylist rules
2. occasion match
3. season match
4. formality match
5. color harmony
6. variety penalty to avoid overly similar output

Suggested behavior:
- negative rule violation = immediate exclusion
- preferred rule = stronger boost than works_with
- missing required outfit role = exclusion

---

## Deterministic Requirements

The engine should be deterministic for the same input and the same wardrobe/rules state.

If randomness is introduced later for variety, it should be optional and controlled.

---

## Constraints

- must not return outfits that violate negative rules
- must include required outfit components
- must return fewer than 3 outfits if fewer than 3 valid outfits exist
- must explain why each outfit was selected in simple terms
- should avoid returning near-duplicate outfits when possible

---

## Example Scenarios

### Scenario 1: Date Night
Input:
- occasion = date_night
- season = fall

Expected behavior:
- prioritize polished but not overly formal combinations
- include dark denim, nicer shirts, boots, dressier layers when appropriate

### Scenario 2: Casual Weekend
Input:
- occasion = casual
- season = spring

Expected behavior:
- prefer tees, casual shirts, sneakers, lightweight layers

### Scenario 3: Anchor Item Selected
Input:
- occasion = business_casual
- anchorItem = tan sport coat

Expected behavior:
- build around the selected item
- filter to compatible shirts, bottoms, and shoes only

---

## Error and Edge Cases

### No Valid Outfits
Return:
- empty outfit list
- clear explanation
- optional suggestion such as adding or activating more items

### Not Enough Items
Return:
- message that wardrobe is incomplete for the requested occasion
- gap suggestion if possible

### Conflicting Rules
If conflicting rules exist:
- negative rule wins
- stylist-created rule outranks generic template rule
- item-level rule outranks category-level rule

---

## Future Enhancements

- weather API input
- learning from saved outfits
- AI-assisted suggestions
- explanation tuning
- wardrobe freshness and rotation
- travel packing mode
