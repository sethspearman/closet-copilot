# Closet Copilot

Closet Copilot is a wardrobe recommendation app for men. The core MVP goal is simple: a user enters the clothes he already owns, selects an occasion, and gets 3-5 valid outfit suggestions built from that wardrobe using deterministic stylist rules.

## Project Intent

The product is designed to feel like a digital look book backed by clear rules instead of black-box AI. Based on the docs in [docs/prd](/mnt/c/_CODE/closet-copilot-codex/docs/prd), the MVP should prioritize:

- practical recommendations over trend discovery
- deterministic outfit generation over experimental AI
- owned wardrobe management over shopping features
- clarity, speed, and confidence over fashion jargon

Key MVP capabilities:

- wardrobe item CRUD
- compatibility rule CRUD
- seeded occasions
- deterministic recommendation engine
- simple saved outfit/favorite foundations if practical
- stylist-friendly structure for future expansion

## Recommended MVP Stack

The docs already point toward the right first stack, and it fits the product well:

- Backend: .NET 8 Web API
- Database: SQLite
- Data access: Dapper
- Mobile app: React Native + Expo
- Testing: xUnit
- Sample requests: `.http` files or Postman collection

## Why This Stack

- .NET 8 is a strong fit for a rules-heavy API with clear domain modeling and testable services.
- SQLite keeps the MVP fast to start, easy to demo locally, and simple to reset while the schema is still evolving.
- Dapper matches the docs' preference for readability and pragmatism without adding ORM complexity before the domain settles.
- A shared API-first backend lets us build iPhone and Android clients without rewriting the recommendation engine.
- React Native with Expo gives us one mobile UI codebase for both platforms, which is a better fit than a web-only frontend if mobile is definitely in the plan.

## Architecture Direction

Keep the implementation straightforward:

- `src/ClosetCopilot.Api`
- `src/ClosetCopilot.Core`
- `src/ClosetCopilot.Infrastructure`
- `src/ClosetCopilot.Mobile`
- `tests/ClosetCopilot.Tests`

Suggested responsibilities:

- API: endpoints, DTOs, validation, startup wiring
- Core: domain models, recommendation logic, service contracts
- Infrastructure: Dapper repositories, SQLite bootstrap, seed data
- Mobile: React Native screens, navigation, API client, local device UX
- Tests: recommendation engine and repository-level coverage where valuable

## Current Scaffold

The repository now includes an initial .NET 8 solution and starter projects:

- `ClosetCopilot.sln`
- `src/ClosetCopilot.Api`
- `src/ClosetCopilot.Core`
- `src/ClosetCopilot.Infrastructure`
- `tests/ClosetCopilot.Tests`
- `src/ClosetCopilot.Mobile`

What is in place today:

- minimal API host with `/` and `/health`
- starter wardrobe domain model
- Expo React Native mobile app scaffold
- xUnit test project with a simple smoke test
- clean project split ready for CRUD, repository, and recommendation work

One practical note: the API, Core, Infrastructure, and test projects are scaffolded and building individually. I kept the cross-project wiring minimal for the initial skeleton so the environment stays predictable while we start feature work.

## Mobile-First Direction

This product should now be treated as mobile-first.

That means:

- the `.NET` API remains the system of record and shared business logic layer
- the primary user experience will be built in `React Native + Expo`
- we should design endpoints, payloads, auth flow, and recommendation responses for mobile consumption first
- a web app, if added later, should be treated as a secondary client, not the primary product surface

## What This Means For Rework

We should not need to rewrite the backend for mobile.

We would only need to redo the UI if we built a separate web frontend first and then later decided to build native mobile. Choosing `React Native + Expo` now avoids that extra UI rewrite across iPhone and Android because both mobile apps can share one frontend codebase.

This does not mean every piece of UI can later be reused for web. It does mean we are making the right tradeoff for the stated product direction: mobile first, shared backend, one mobile client codebase.

## Product Notes From The Docs

- Recommendation quality matters more than feature breadth.
- Negative compatibility rules must always win.
- Item-level rules should outrank category-level rules.
- The same inputs and data should always produce the same results.
- A future stylist mode is important, but it should not complicate the first pass.

## What We Are Not Prioritizing In MVP

- image recognition
- retailer integrations
- black-box AI styling
- social features
- a complex authentication system
- a polished frontend before the API and engine are trustworthy

## Frontend Recommendation

For the first milestone, it is still reasonable to finish and validate the API, seed data, and recommendation engine first.

When we start the UI, the recommended path is:

- Mobile app: React Native + Expo

That keeps the first real product client aligned with the long-term iPhone and Android direction.

## Initial Delivery Plan

1. Create the .NET 8 solution and project structure.
2. Add SQLite bootstrap and seed the occasion data.
3. Build wardrobe CRUD.
4. Build compatibility rule CRUD.
5. Implement the deterministic recommendation engine.
6. Add sample data and request examples.
7. Scaffold the Expo mobile app and connect it to the API.
8. Add focused tests for recommendation behavior.

## Local Commands

In this environment, these commands are the reliable starting point:

```bash
DOTNET_CLI_HOME=/tmp dotnet restore src/ClosetCopilot.Api/ClosetCopilot.Api.csproj
DOTNET_CLI_HOME=/tmp dotnet build src/ClosetCopilot.Api/ClosetCopilot.Api.csproj --no-restore
DOTNET_CLI_HOME=/tmp dotnet build src/ClosetCopilot.Infrastructure/ClosetCopilot.Infrastructure.csproj --no-restore
DOTNET_CLI_HOME=/tmp dotnet build tests/ClosetCopilot.Tests/ClosetCopilot.Tests.csproj --no-restore
DOTNET_CLI_HOME=/tmp dotnet run --project src/ClosetCopilot.Api/ClosetCopilot.Api.csproj
```

The `DOTNET_CLI_HOME=/tmp` prefix is needed here because the default CLI home is not writable in the current sandbox.

For the mobile app:

```bash
cd src/ClosetCopilot.Mobile
npm start
npm run ios
npm run android
```

Expo is now scaffolded in the repo, so the next mobile step is adding navigation, an API client, and the first onboarding and recommendations screens.

## Working Assumption

This repository is starting with an API-first MVP and is following the explicit stack preference already documented in `docs/prd/codex-prompt.md`. If we want to challenge that decision, the most likely alternative would be a TypeScript-first backend, but the current docs are much more aligned with .NET than with Node.

## Next Steps

Current state after the latest working session:

- the Expo mobile app runs in the Android emulator
- the .NET API builds successfully
- wardrobe items can be added and removed from mobile
- wardrobe data is persisted in SQLite
- recommendations are returned from the API using simple deterministic scoring

Recommended next sequence:

1. Add web support to the current Expo app for faster feedback and UI iteration in a browser.
2. Add wardrobe item editing so the wardrobe screen becomes a more complete closet manager.
3. Improve recommendation scoring and rule logic, especially occasion sensitivity, outerwear support, and stronger styling heuristics.
4. Continue treating mobile as the primary product target, with web used mainly for speed of development and review.

Environment notes:

- Android Studio and the Android emulator are installed on Windows.
- The Android SDK path is `C:\Users\seths\AppData\Local\Android\Sdk`.
- In WSL, `adb` required wrapper fixes because Expo expected `adb` rather than `adb.exe`.
- Expo Go had to be installed manually once onto the emulator from a Windows-accessible path.
