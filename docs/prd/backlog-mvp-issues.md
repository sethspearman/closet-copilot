# Backlog: Closet Copilot MVP Issues

This document breaks the MVP into a practical implementation sequence suitable for GitHub issues, Codex review, or manual project planning.

---

## Label Suggestions

Priority:
- P0
- P1
- P2

Type:
- Type: Architecture
- Type: API
- Type: Core Feature
- Type: Enhancement
- Type: Testing
- Type: Docs

Scope:
- Scope: MVP
- Scope: Post-MVP

---

## P0 Issues

### 1. Create solution and project skeleton
**Priority:** P0  
**Type:** Type: Architecture  
**Scope:** Scope: MVP

#### Goal
Create the initial .NET 8 solution structure for the API and core application layers.

#### Deliverables
- .NET 8 Web API project
- basic folder structure
- dependency injection setup
- app settings structure
- health check endpoint or equivalent sanity route

#### Acceptance Criteria
- solution builds successfully
- application starts locally
- DI container is configured
- project structure is ready for feature work

---

### 2. Define SQLite schema and bootstrap database
**Priority:** P0  
**Type:** Type: Architecture  
**Scope:** Scope: MVP

#### Goal
Create the initial SQLite schema for core MVP entities.

#### Deliverables
- schema script or bootstrap migration approach
- tables for:
  - users
  - wardrobe_items
  - occasions
  - compatibility_rules
  - outfits
  - outfit_items
- indexes for key lookup paths

#### Acceptance Criteria
- database initializes on first run
- core tables are created successfully
- schema can be recreated from scratch
- app can connect and query the database

---

### 3. Seed occasion reference data
**Priority:** P0  
**Type:** Type: Architecture  
**Scope:** Scope: MVP

#### Goal
Seed a baseline set of occasions required for recommendations.

#### Deliverables
Seed records for:
- casual
- date_night
- smart_casual
- business_casual
- weekend
- dinner_out
- travel

#### Acceptance Criteria
- seed runs automatically or via startup routine
- occasions are available in API responses
- duplicates are not created on repeated startup

---

### 4. Implement wardrobe item domain model and repository
**Priority:** P0  
**Type:** Type: Core Feature  
**Scope:** Scope: MVP

#### Goal
Support persistence for wardrobe items.

#### Deliverables
- WardrobeItem domain model
- Dapper repository
- create/read/update/delete operations
- validation for required fields

#### Acceptance Criteria
- wardrobe items can be inserted, updated, queried, and deleted
- required fields are enforced
- repository code is testable and clear

---

### 5. Build wardrobe CRUD endpoints
**Priority:** P0  
**Type:** Type: API  
**Scope:** Scope: MVP

#### Goal
Expose wardrobe management via Web API.

#### Deliverables
Endpoints:
- GET /api/wardrobe
- GET /api/wardrobe/{id}
- POST /api/wardrobe
- PUT /api/wardrobe/{id}
- DELETE /api/wardrobe/{id}

#### Acceptance Criteria
- endpoints return correct status codes
- invalid requests are rejected cleanly
- created items are persisted and retrievable
- deleted items no longer appear in normal queries

---

### 6. Implement compatibility rule model and repository
**Priority:** P0  
**Type:** Type: Core Feature  
**Scope:** Scope: MVP

#### Goal
Support storage and lookup of compatibility rules.

#### Deliverables
- CompatibilityRule model
- Dapper repository
- support for:
  - works_with
  - avoid_with
  - best_with
- support for:
  - item-to-item rules
  - category-to-category rules
  - optional occasion context
  - optional season context

#### Acceptance Criteria
- rules persist successfully
- rules can be queried efficiently by source and target
- invalid rule configurations are rejected where appropriate

---

### 7. Build compatibility rule CRUD endpoints
**Priority:** P0  
**Type:** Type: API  
**Scope:** Scope: MVP

#### Goal
Expose compatibility rule management via API.

#### Deliverables
Endpoints:
- GET /api/rules
- POST /api/rules
- PUT /api/rules/{id}
- DELETE /api/rules/{id}

#### Acceptance Criteria
- users can create and edit rules
- negative and positive rules are stored distinctly
- responses are stable and documented

---

### 8. Implement basic recommendation engine service
**Priority:** P0  
**Type:** Type: Core Feature  
**Scope:** Scope: MVP

#### Goal
Generate outfit recommendations from wardrobe items and compatibility rules.

#### Required Logic
1. load active wardrobe items
2. filter by requested occasion
3. optionally filter by season
4. build candidate outfits
5. reject outfits violating avoid rules
6. boost outfits using works_with and best_with rules
7. rank and return top results

#### Acceptance Criteria
- engine returns valid outfits only
- engine never returns an outfit violating avoid rules
- engine returns fewer than 3 outfits when necessary instead of inventing results
- output is deterministic for the same inputs and data

---

### 9. Create recommendation endpoint
**Priority:** P0  
**Type:** Type: API  
**Scope:** Scope: MVP

#### Goal
Expose outfit generation through a single API endpoint.

#### Deliverables
Endpoint:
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

#### Acceptance Criteria
- endpoint returns recommended outfits
- response includes score and item breakdown
- invalid occasion values are handled gracefully
- endpoint returns empty results with explanation when no valid outfits exist

---

### 10. Add sample seed wardrobe and rules for local testing
**Priority:** P0  
**Type:** Type: Docs  
**Scope:** Scope: MVP

#### Goal
Make the project immediately demoable after first run.

#### Deliverables
- sample wardrobe items
- sample compatibility rules
- sample recommendation scenarios

#### Acceptance Criteria
- a developer can run the app and test recommendations without manual setup
- seeded data produces at least one meaningful recommendation scenario

---

## P1 Issues

### 11. Add outfit persistence model
**Priority:** P1  
**Type:** Type: Core Feature  
**Scope:** Scope: MVP

#### Goal
Persist saved outfits for later retrieval.

#### Deliverables
- outfit repository
- outfit item repository
- support saving generated outfits

#### Acceptance Criteria
- saved outfits can be retrieved later
- outfit items preserve role and ordering

---

### 12. Build save outfit endpoint
**Priority:** P1  
**Type:** Type: API  
**Scope:** Scope: MVP

#### Goal
Allow users to save a generated outfit.

#### Deliverables
Endpoint:
- POST /api/outfits/save

#### Acceptance Criteria
- user can save an outfit from recommendation output
- saved outfit is available in later queries

---

### 13. Add favorites support
**Priority:** P1  
**Type:** Type: Enhancement  
**Scope:** Scope: MVP

#### Goal
Allow users to favorite outfits.

#### Acceptance Criteria
- user can mark and unmark favorite outfits
- favorites can be queried separately

---

### 14. Add anchor-item recommendation support
**Priority:** P1  
**Type:** Type: Core Feature  
**Scope:** Scope: MVP

#### Goal
Allow recommendations to be built around a selected wardrobe item.

#### Acceptance Criteria
- when anchorItemId is provided, all returned outfits include that item
- invalid anchor item values are rejected cleanly

---

### 15. Add dressiness and season scoring refinements
**Priority:** P1  
**Type:** Type: Enhancement  
**Scope:** Scope: MVP

#### Goal
Improve ranking quality with explicit scoring factors.

#### Acceptance Criteria
- occasion alignment affects score
- season alignment affects score
- best_with rules carry more weight than works_with rules
- clearly inferior outfits rank lower than strong contextual matches

---

### 16. Add recommendation explanation text
**Priority:** P1  
**Type:** Type: Enhancement  
**Scope:** Scope: MVP

#### Goal
Return simple human-readable notes explaining why an outfit was selected.

#### Acceptance Criteria
- each returned outfit includes at least one explanation
- explanations are derived from actual rule or scoring inputs
- explanations avoid fashion jargon

---

### 17. Implement basic gap analysis
**Priority:** P1  
**Type:** Type: Enhancement  
**Scope:** Scope: MVP

#### Goal
Identify missing categories or common wardrobe gaps.

#### Examples
- no versatile sneakers
- not enough outerwear for cool weather
- insufficient bottoms for business casual looks

#### Acceptance Criteria
- system can return at least simple rules-based gap suggestions
- gap suggestions are grounded in actual wardrobe state

---

### 18. Add wardrobe item image support
**Priority:** P1  
**Type:** Type: Enhancement  
**Scope:** Scope: MVP

#### Goal
Support one or more images per wardrobe item.

#### Acceptance Criteria
- wardrobe items can store image metadata
- image support does not block core recommendation flow
- implementation is optional for local file or URL-based images in MVP

---

### 19. Add stylist-client relationship foundation
**Priority:** P1  
**Type:** Type: Architecture  
**Scope:** Scope: MVP

#### Goal
Preserve a clean domain model for future stylist workflows.

#### Acceptance Criteria
- schema supports linking a stylist to a client
- no full stylist UI is required yet
- model does not complicate consumer flow

---

## P2 Issues

### 20. Add recommendation session logging
**Priority:** P2  
**Type:** Type: Enhancement  
**Scope:** Scope: Post-MVP

#### Goal
Track recommendation requests for analytics and quality tuning.

#### Acceptance Criteria
- session inputs are stored
- result count is recorded
- feature can be disabled if needed

---

### 21. Add unit tests for recommendation engine
**Priority:** P2  
**Type:** Type: Testing  
**Scope:** Scope: MVP

#### Goal
Protect the most important business logic.

#### Test Scenarios
- avoid rule blocks invalid outfit
- best_with outranks works_with
- anchor item is enforced
- no valid outfits returns empty result
- item-level rules override category-level rules

#### Acceptance Criteria
- tests are readable
- critical rule logic is covered
- deterministic outputs are verifiable

---

### 22. Add API request examples
**Priority:** P2  
**Type:** Type: Docs  
**Scope:** Scope: MVP

#### Goal
Help developers and Codex quickly exercise the system.

#### Deliverables
- HTTP file, curl examples, or Postman collection
- sample wardrobe create requests
- sample rule create requests
- sample recommendation requests

#### Acceptance Criteria
- docs are enough for someone new to the project to test the API quickly

---

### 23. Add README implementation guide
**Priority:** P2  
**Type:** Type: Docs  
**Scope:** Scope: MVP

#### Goal
Provide setup and architecture guidance.

#### Acceptance Criteria
- README explains how to run the app
- README explains database initialization
- README explains seed data
- README explains core endpoint usage

---

## Suggested Initial Milestone Plan

### Milestone 1: Foundations
- Issue 1
- Issue 2
- Issue 3

### Milestone 2: Wardrobe and Rules
- Issue 4
- Issue 5
- Issue 6
- Issue 7

### Milestone 3: Recommendations
- Issue 8
- Issue 9
- Issue 10

### Milestone 4: Persistence and Quality
- Issue 11
- Issue 12
- Issue 14
- Issue 15
- Issue 16

### Milestone 5: Polish
- Issue 17
- Issue 18
- Issue 21
- Issue 22
- Issue 23

---

## Suggested First Ask for Codex

A good first request to Codex would be:

> Review the attached PRD, recommendation engine spec, data model, and MVP backlog. Propose a .NET 8 Web API project structure using SQLite and Dapper, then implement Milestone 1 and Milestone 2 with clear code and a runnable README.

That should keep it focused and stop it from trying to build the whole universe at once.
