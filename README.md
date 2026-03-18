# Closet Copilot for Men

A wardrobe and outfit recommendation app. Enter your clothes, select an occasion, and get outfit suggestions from what you already own — no fashion expertise required.

---

## What It Does

- **Wardrobe management** — catalog your clothing with category, color, season, and formality tags
- **Rule-based recommendations** — define what works with what (and what doesn't)
- **Occasion-driven suggestions** — get 3–5 outfits for date night, business casual, weekend, and more
- **Stylist mode** — stylists can curate wardrobes and rules for clients
- **Gap analysis** — identify missing pieces that would unlock more outfit combinations

---

## Stack

| Layer | Technology |
|---|---|
| Backend API | .NET 8 Web API |
| Database | SQLite |
| Data access | Dapper |
| Auth | JWT (simple, stateless) |
| Frontend | Expo (React Native) |
| Styling | NativeWind (Tailwind for RN) |
| Server state | TanStack Query |
| Client state | Zustand |
| Routing | Expo Router |
| Language | C# (backend) · TypeScript (frontend) |

The frontend runs on **iOS, Android, and web** from a single codebase.

---

## Project Structure

```
closet-copilot-claude/
├── docs/                          # PRD, data model, recommendation engine spec
│   └── prd/
├── backend/                       # .NET 8 Web API
│   ├── ClosetCopilot.sln
│   ├── src/
│   │   ├── ClosetCopilot.Api/          # Controllers, middleware, JWT config
│   │   ├── ClosetCopilot.Core/         # Domain models, services, interfaces
│   │   └── ClosetCopilot.Infrastructure/  # Dapper repos, SQLite, seeding
│   └── tests/
│       └── ClosetCopilot.Tests/        # Unit tests (recommendation engine focus)
└── frontend/                      # Expo app — iOS, Android, Web
    ├── app/                       # Expo Router file-based routes
    ├── components/                # Shared UI components
    ├── hooks/                     # Custom React hooks
    ├── services/                  # Typed API client
    ├── store/                     # Zustand state stores
    └── types/                     # TypeScript types (mirrors backend DTOs)
```

---

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Node.js 20+](https://nodejs.org/)
- [Expo CLI](https://docs.expo.dev/get-started/installation/) — `npm install -g expo-cli`

### Backend

```bash
cd backend
dotnet restore
dotnet run --project src/ClosetCopilot.Api
```

The API starts at `http://localhost:5000`. SQLite database is created automatically on first run and seeded with reference data.

### Frontend

```bash
cd frontend
npm install
npx expo start
```

- Press `w` to open in browser
- Press `i` to open in iOS simulator
- Press `a` to open in Android emulator
- Scan the QR code with Expo Go on a physical device

---

## API Overview

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/auth/register` | Create account |
| POST | `/api/auth/login` | Get JWT token |
| GET | `/api/wardrobe` | List wardrobe items |
| POST | `/api/wardrobe` | Add a wardrobe item |
| PUT | `/api/wardrobe/{id}` | Update a wardrobe item |
| DELETE | `/api/wardrobe/{id}` | Remove a wardrobe item |
| GET | `/api/rules` | List compatibility rules |
| POST | `/api/rules` | Create a rule |
| PUT | `/api/rules/{id}` | Update a rule |
| DELETE | `/api/rules/{id}` | Delete a rule |
| POST | `/api/recommendations` | Generate outfit recommendations |
| GET | `/api/occasions` | List available occasions |

### Recommendation Request

```json
POST /api/recommendations
{
  "occasion": "date_night",
  "season": "fall",
  "anchorItemId": null,
  "desiredDressiness": null
}
```

### Recommendation Response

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

## Occasions (Seed Data)

| Slug | Display Name |
|---|---|
| `casual` | Casual |
| `date_night` | Date Night |
| `smart_casual` | Smart Casual |
| `business_casual` | Business Casual |
| `weekend` | Weekend |
| `dinner_out` | Dinner Out |
| `travel` | Travel |

---

## Recommendation Engine

The engine is deterministic and rule-based — no AI inference. Logic:

1. Filter to active, owned wardrobe items
2. Filter by occasion and season
3. Build candidate outfit combinations (top + bottom + shoes + optional outerwear)
4. **Hard reject** any outfit violating an `avoid_with` rule
5. Boost outfits with `works_with` and `best_with` rules
6. Score by: stylist approval → occasion match → season match → formality alignment → color harmony
7. Return top 3–5 distinct outfits

Rule precedence: negative beats positive · item-level beats category-level · stylist beats generic

---

## Development Notes

- `appsettings.Development.json` is gitignored — copy from `appsettings.json` and set your JWT secret locally
- SQLite database file (`.db`) is gitignored — it is created fresh on first run
- Seed data runs automatically on startup and is idempotent

---

## Roadmap

- [ ] Milestone 1: Solution skeleton, schema, seed data
- [ ] Milestone 2: Wardrobe CRUD + Rules CRUD
- [ ] Milestone 3: Recommendation engine + endpoint
- [ ] Milestone 4: Outfit persistence, favorites, anchor-item support
- [ ] Milestone 5: Frontend — wardrobe management screens
- [ ] Milestone 6: Frontend — recommendation and look book screens
- [ ] Milestone 7: Gap analysis, stylist mode foundation
- [ ] Post-MVP: Native iOS/Android polish, image upload, weather input

---

## License

Private. All rights reserved.
