# PRD: Closet Copilot for Men

## Overview

Closet Copilot for Men is a wardrobe and outfit recommendation application designed to help men decide what to wear using the clothes they already own.

The application transforms a user's wardrobe into a structured, rule-based "look book" that provides outfit recommendations based on occasion, season, and stylist-defined compatibility rules.

---

## Problem Statement

Many men:
- do not feel confident combining clothes
- own decent pieces but do not know how to assemble them
- repeatedly wear the same safe outfits
- feel anxiety around events like dates, dinners, business casual settings, travel, or social gatherings
- benefit from stylists, but styling services do not scale well and the output is often static PDF guidance

The current manual look-book process works, but it is:
- expensive
- time-consuming
- hard to update
- not interactive
- not self-serve
- not easily reusable across changing wardrobes

---

## Product Vision

Create a simple, confidence-building app that answers:

> Given what I own, what should I wear right now for this situation?

The product should feel like:
- part wardrobe manager
- part outfit recommendation engine
- part digital stylist assistant

---

## Goals

### Primary Goal
Enable a user to:
> Select an occasion and receive 3-5 outfit recommendations from their existing wardrobe.

### Secondary Goals
- reduce decision fatigue when choosing outfits
- increase user confidence in appearance
- digitize and scale stylist-created look books
- provide a foundation for future monetization

---

## Non-Goals (MVP)

- AI-generated outfits from scratch
- social/sharing platform
- women's fashion support
- retail integrations
- automated image recognition
- trend or influencer content

---

## Target Users

### Primary User
Men aged roughly 30-65 who:
- want to look better but lack styling confidence
- prefer simple guidance over fashion exploration
- value convenience and clarity
- want practical advice, not fashion jargon

### Secondary User
Professional stylists who:
- create wardrobe plans and look books for clients
- want scalable, digital deliverables
- want reusable styling workflows
- may eventually want recurring platform revenue

### Tertiary User
A spouse, girlfriend, partner, or family member helping a man dress better.

---

## Product Principles

- Practical over inspirational
- Simple over trendy
- Confidence over fashion jargon
- Owned wardrobe first, shopping second
- Human styling logic first, AI second
- Fast decisions beat endless browsing

---

## MVP Scope

The MVP should prove one thing:

> A user can enter his wardrobe, select an occasion, and receive valid outfit suggestions from what he already owns.

### In Scope
- user account
- wardrobe item entry
- wardrobe item categorization
- outfit compatibility rules
- occasion tags
- season tags
- outfit recommendation engine
- look book generation
- "don't wear this with that" constraints
- missing-item suggestions
- stylist/admin mode for curated rule entry

### Out of Scope
- automatic photo recognition
- AI-generated style advice
- retailer API integrations
- affiliate commerce
- resale/closet economics
- laundry tracking
- social sharing
- women's fashion
- influencer content

---

## Core Features

### 1. User Accounts
- register/login
- basic profile
- optional preferences:
  - style comfort range
  - color preferences
  - fit preferences
  - casual vs dressy bias

### 2. Wardrobe Management
Users can:
- add/edit/delete clothing items
- upload an image
- tag items by type, color, season, and formality

#### Required Fields
- name
- category
- subcategory
- color
- season
- formality level

#### Optional Fields
- brand
- notes
- fit notes
- pattern
- image

### 3. Tagging System
Items support tags for:
- occasion
- season
- formality
- color family
- pattern/texture

### 4. Compatibility Rules
Rules define what works together and what does not.

#### Rule Types
- works_with
- avoid_with
- best_with
- contextual (occasion-specific or season-specific)

#### Example Concepts
- green quarter zip not with gray pants
- black jacket works with dark jeans
- wool coat elevates dressy combinations

Rules can be:
- user-defined
- stylist-defined
- template-based

### 5. Recommendation Engine
Inputs:
- occasion
- season/weather (optional for MVP)
- optional anchor item

Outputs:
- 3-5 outfits
- each outfit includes:
  - top
  - bottom
  - shoes
  - optional outerwear

High-level logic:
1. filter wardrobe by season
2. filter by occasion
3. apply exclusion rules
4. apply positive rules
5. score combinations
6. return top results

### 6. Look Book View
Displays outfit groupings by:
- occasion
- season
- anchor item

The experience should resemble a digital stylist look book:
- clear
- visual
- simple
- confidence-building
- rule-driven

### 7. Occasion Selector
Predefined:
- casual
- date night
- smart casual
- business casual
- weekend
- dinner out
- travel

### 8. Favorites
Users can:
- save outfits
- mark favorites
- reuse saved looks

### 9. Basic Gap Analysis
System identifies missing items that would improve wardrobe flexibility.

Example outputs:
- Add a white sneaker to unlock more outfits
- You lack a versatile casual jacket
- A brown shoe would improve several looks

### 10. Stylist Mode
Stylists can:
- create/edit client wardrobes
- define rules
- generate curated look books
- add notes

---

## User Flows

### Onboarding Flow
1. Create account
2. Prompt: Add 10 core items
3. Guided entry:
   - 2 tops
   - 2 layering pieces
   - 2 bottoms
   - 2 shoes
   - optional extras
4. Immediate recommendations become available

### What Should I Wear Flow
1. User selects occasion
2. Optional: user selects anchor item
3. System returns outfit options
4. User saves or views details

### Item Compatibility Flow
1. User selects item
2. System shows:
   - compatible items
   - incompatible items
   - notes

---

## Success Metrics

- onboarding completion rate
- average number of items added
- number of recommendation requests per week
- outfit save rate
- user feedback that recommendations were helpful

---

## Positioning

For men who want to look better without becoming fashion experts, Closet Copilot turns the clothes they already own into a simple, personalized digital look book.
