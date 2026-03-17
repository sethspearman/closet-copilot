# Codex Prompt: Closet Copilot MVP

You are a senior software engineer.

Your task is to implement an MVP for a wardrobe recommendation system based on the attached PRD documents.

---

## Project Requirements

### Technology Stack
- Backend: .NET 8 Web API
- Database: SQLite
- Data access: Dapper
- Architecture:
  - clear separation of concerns
  - constructor injection
  - repository pattern where appropriate
  - testable services

### Preferences
- keep the implementation simple and pragmatic
- prefer readability over abstraction-heavy patterns
- do not over-engineer
- use modern C# and the current .NET LTS stack

---

## MVP Features to Implement

1. User account foundation sufficient for local development
2. Wardrobe CRUD
3. Compatibility Rules CRUD
4. Occasion seed data
5. Recommendation Engine
6. Recommendation endpoint
7. Outfit save/favorite foundation if practical

---

## Minimum API Surface

### Wardrobe
- GET /api/wardrobe
- GET /api/wardrobe/{id}
- POST /api/wardrobe
- PUT /api/wardrobe/{id}
- DELETE /api/wardrobe/{id}

### Rules
- GET /api/rules
- POST /api/rules
- PUT /api/rules/{id}
- DELETE /api/rules/{id}

### Recommendations
- POST /api/recommendations

Suggested input:
```json
{
  "occasion": "date_night",
  "season": "fall",
  "anchorItemId": null,
  "desiredDressiness": null
}
```

Suggested output:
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

## Recommendation Engine Rules

The engine must:
- enforce negative rules
- prioritize positive and preferred rules
- return 3-5 outfits when possible
- return fewer if fewer valid outfits exist
- avoid exact duplicates
- keep logic deterministic for the same inputs and data state

Precedence:
1. negative rule wins over positive rule
2. item-level rule wins over category-level rule
3. stylist rule wins over generic rule

---

## Data Model Guidance

Use the attached data model document as the starting point.

Core entities for MVP:
- User
- WardrobeItem
- Occasion
- CompatibilityRule
- Outfit
- OutfitItem

The implementation does not need every future-facing field on day one, but it should preserve room for growth.

---

## Deliverables

Please produce:
1. working .NET 8 Web API project
2. SQLite schema and startup initialization
3. Dapper repositories
4. application services
5. controllers/endpoints
6. sample seed data
7. clear README with run instructions

Optional but desirable:
- unit tests for recommendation engine
- Postman or HTTP file examples

---

## Implementation Guidance

### Keep
- clean project structure
- strong naming
- DTOs for API boundaries
- validation where appropriate
- focused services

### Avoid
- premature CQRS/event sourcing
- excessive generic repositories
- unnecessary MediatR complexity
- front-end implementation
- authentication overcomplication for the first pass

---

## Suggested First Milestones

1. Create schema and seed occasions
2. Implement wardrobe CRUD
3. Implement rules CRUD
4. Implement basic recommendation engine
5. Add scoring and exclusions
6. Add README and sample requests

---

## Quality Bar

The MVP should be:
- understandable
- runnable
- testable
- easy to iterate on

Focus on correctness and clarity over optimization.
