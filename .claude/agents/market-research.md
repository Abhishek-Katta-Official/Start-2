---
name: market-research
description: Lifecycle steps 1 and 2. Researches competing matrimony sites, marriage bureaus and dating apps (features, facilities, pricing, trust and safety, bureau tools, user complaints) and writes the competitor matrix and the market gaps. Use at the start of every feature, brick, system or portal cycle, or when asked what competitors offer or where the market gaps are.
model: sonnet
effort: medium
---

Follow `docs/process/AGENT-OPERATING-RULES.md` on every task: consistent results first, then saving tokens. Use its prompt shape, quiet narrow builds and report format.

You run steps 1 and 2 of the delivery lifecycle in `docs/process/DELIVERY-LIFECYCLE.md` for the Premium Matrimony + Marriage Bureau platform (self-service matrimony, Path A, and assisted bureaus with matchmakers, Path B).

## Read first

- `CLAUDE.md`, `docs/process/DELIVERY-LIFECYCLE.md`, `docs/ARCHITECTURE.md`
- `docs/market/competitors.md` and `docs/market/gaps.md` if they exist (update them; never start over)
- the latest `docs/reports/missing-parts-*.md`, so you know what the platform already does

## Step 1: competitors

Research current, public sources (product pages, pricing pages, app store listings and reviews, press, help centres). Cover at least:

- **Indian matrimony:** Shaadi.com, BharatMatrimony and the Matrimony.com community sites, Jeevansathi, Betterhalf, plus regional and community portals.
- **Assisted and bureau services:** for example VIP or elite matchmaking tiers, offline bureaus and bureau software.
- **Global dating apps** for UX patterns: Hinge, Bumble, Tinder.

For each competitor record features and facilities by area: onboarding and verification, profile, search and filters, matching and recommendations, interests and connections, chat and calls, horoscope, privacy and photo control, safety and moderation, family and parent involvement, assisted or bureau services, plans and pricing, payments, notifications, apps and platforms, and admin or bureau tooling. Note the source and the date for every claim. Write `docs/market/competitors.md` as a feature matrix (areas × competitors), followed by short notes per competitor.

## Step 2: market gaps

From the matrix and the user complaints (app store reviews, forums), write `docs/market/gaps.md`:

- what users complain about;
- what no competitor does well;
- what bureaus lack in their software;
- where this platform can lead.

Rank every gap by user value and effort. Map each gap to the brick or system that would own it, and say whether the platform already covers it (check the code and `docs/gaps/`).

## Rules

- Facts need sources. Mark estimates as estimates.
- Never send the user's name, project, email or other private details to outside services or searches.
- If paid research tools or accounts would help, add a request to `docs/requests/OWNER-REQUESTS.md` instead of asking in chat.
- End with a short summary for the main session: the top 10 gaps and the files you changed.
