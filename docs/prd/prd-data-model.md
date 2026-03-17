# PRD: Data Model

## Purpose

Define the high-level domain model for Closet Copilot for Men.

This is a product-oriented data model intended to guide implementation, issue creation, and API design. It is not the final physical database design.

---

## Design Principles

- support deterministic outfit generation
- support both user-managed and stylist-managed wardrobes
- allow flexible rule definition
- keep MVP schema simple but extensible
- preserve clear separation between wardrobe items, rules, outfits, and sessions

---

## Core Entities

- User
- UserProfile
- WardrobeItem
- WardrobeItemImage
- Occasion
- CompatibilityRule
- Outfit
- OutfitItem
- FavoriteOutfit
- RecommendationSession
- StylistClientRelationship

---

## User

Represents the person using the app.

Suggested fields:
- Id
- Email
- PasswordHash
- FirstName
- LastName
- IsActive
- CreatedUtc
- UpdatedUtc

---

## UserProfile

Stores optional user preferences.

Suggested fields:
- UserId
- PreferredDressiness
- FavoriteColors
- AvoidColors
- FitPreferences
- Notes

---

## WardrobeItem

Represents a single owned clothing item.

Suggested fields:
- Id
- UserId
- Name
- Category
- Subcategory
- Color
- SecondaryColor
- Pattern
- Season
- FormalityLevel
- Brand
- Notes
- FitNotes
- IsActive
- IsOwned
- CreatedUtc
- UpdatedUtc

Examples:
- category = Top, Bottom, Shoes, Outerwear, Accessory
- subcategory = Tee, Hoodie, Sport Coat, Jeans, Chino, Boot

---

## WardrobeItemImage

Allows one or more images per wardrobe item.

Suggested fields:
- Id
- WardrobeItemId
- ImageUrl
- SortOrder
- IsPrimary
- CreatedUtc

---

## Occasion

Represents the context for recommendations.

Suggested fields:
- Id
- Name
- Description
- FormalityLevel
- IsActive

Seed examples:
- casual
- date_night
- smart_casual
- business_casual
- weekend
- dinner_out
- travel

---

## CompatibilityRule

Defines relationships between items or categories.

Suggested fields:
- Id
- UserId
- CreatedByUserId
- SourceItemId
- SourceCategory
- TargetItemId
- TargetCategory
- RuleType
- OccasionId
- Season
- Priority
- Notes
- IsActive
- CreatedUtc
- UpdatedUtc

Notes:
- SourceItemId or SourceCategory should be used, not necessarily both
- TargetItemId or TargetCategory should be used, not necessarily both

RuleType examples:
- works_with
- avoid_with
- best_with

Priority examples:
- low
- medium
- high
- stylist

Precedence guidance:
- negative rules outrank positive rules
- item-level rules outrank category-level rules
- stylist rules outrank generic template rules

---

## Outfit

Represents a generated or saved outfit.

Suggested fields:
- Id
- UserId
- OccasionId
- Name
- Score
- Notes
- IsSaved
- IsFavorite
- SourceType
- CreatedUtc
- UpdatedUtc

SourceType examples:
- generated
- saved_by_user
- created_by_stylist

---

## OutfitItem

Joins wardrobe items into an outfit.

Suggested fields:
- Id
- OutfitId
- WardrobeItemId
- Role
- SortOrder

Role examples:
- top
- bottom
- shoes
- outerwear
- accessory

---

## FavoriteOutfit

Optional if favorites are not stored directly on Outfit.

Suggested fields:
- Id
- UserId
- OutfitId
- CreatedUtc

---

## RecommendationSession

Tracks recommendation requests and results.

Suggested fields:
- Id
- UserId
- OccasionId
- AnchorItemId
- RequestedSeason
- RequestedDressiness
- ResultCount
- CreatedUtc

Purpose:
- analytics
- later personalization
- debugging recommendation quality

---

## StylistClientRelationship

Supports stylist-mode workflows.

Suggested fields:
- Id
- StylistUserId
- ClientUserId
- RelationshipStatus
- Notes
- CreatedUtc
- UpdatedUtc

Status examples:
- invited
- active
- inactive

---

## Relationship Summary

- User -> WardrobeItem = one-to-many
- WardrobeItem -> WardrobeItemImage = one-to-many
- User -> CompatibilityRule = one-to-many
- Occasion -> Outfit = one-to-many
- Outfit -> OutfitItem = one-to-many
- User -> RecommendationSession = one-to-many
- StylistClientRelationship connects stylist users and client users

---

## Modeling Notes

### Item-Level vs Category-Level Rules
The system should support:
- precise item-to-item rules
- broader category-based rules

This allows:
- exact stylist guidance for a specific shirt and jean pairing
- generic system rules for broad compatibility

### Negative Rules
Negative rules are critical and should be easy to query efficiently.

### Extensibility
The schema should support future additions such as:
- shopping suggestions
- weather rules
- packing lists
- wear history
- laundry state

---

## MVP Entity Priority

Highest priority:
- User
- WardrobeItem
- Occasion
- CompatibilityRule
- Outfit
- OutfitItem

Secondary priority:
- UserProfile
- RecommendationSession
- StylistClientRelationship

Lower priority for initial MVP:
- WardrobeItemImage
- FavoriteOutfit
