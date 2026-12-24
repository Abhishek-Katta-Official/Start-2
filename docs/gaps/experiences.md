# Gaps: Lean, Premium and Classic experiences and the motion system

Source of requirements: [docs/specs/experiences.md](../specs/experiences.md), rules UX-01 to UX-13 in `design/ux/uxStandards.json`. Stories in `jira/plan/backlog/04-portals.json`.

## What exists today

- `design/tokens/tokens.json` has an `experiences` block (lean, premium, classic) with colour, gradient, radius and shadow overrides; the Figma plugin draws draft frames for them (`design/figma-plugin/src/experiences.js`).
- `NavigationShell` is one structure only (Lean-like): sidebar that opens and collapses on laptop, drawer on tablet, bottom tabs on phone. No closed state, no top bar, no masthead.
- `portal-ui` configuration documents carry hidden tabs, banner, maintenance notice and default language; there is no `experience` value and no tenant or branch level.
- UX-09 durations are documented, but there are no motion tokens and no shared motion helpers; screens animate ad hoc or not at all.
- The Welcome page has no background video.

## Missing

| Id | Gap | Story |
|----|-----|-------|
| EXP-G01 | No `experience` in `PortalUiSettings`, no resolved-experience endpoint, no tenant or branch override, no preview tokens, no `ADMIN.EXPERIENCE.*` permissions | BL-18-15 |
| EXP-G02 | Metadata Portal Portal UI screen shows theme cards but cannot set the experience or preview it | BL-18-16 |
| EXP-G03 | Data Entry Portal has no experience switch within the staff scope | BL-18-17 |
| EXP-G04 | No `ExperienceShell`, `TopBar`, `Masthead`, `TabRow`, closed sidebar or floating menu button; navigation items have no `priority` for the five top-bar links and seven tabs | BL-19-06 |
| EXP-G05 | No page templates; every screen positions its own content and actions | BL-19-07 |
| EXP-G06 | Public Portal pages do not use templates (29 routes) | BL-19-08, BL-19-09, BL-19-10 |
| EXP-G07 | Guests cannot be resolved to a bureau's experience until tenant domains exist (Tenant brick, TEN domains) | Follow-up after TEN domains; until then guests see the platform default |
| EXP-G08 | No motion tokens in `tokens.json`, no `MotionProvider`, no reduced-motion handling, `react-native-reanimated` not installed | BL-19-11 |
| EXP-G09 | Data Entry and Metadata portals have no transitions for routes, menus, tabs, lists or sheets | BL-19-14 |
| EXP-G10 | No runtime switch or staff preview ribbon in the Public Portal; experience not cached on the device | BL-19-12 |
| EXP-G11 | Welcome page has no video, posters or clip rotation; clips not encoded; licence for the drone clip not confirmed (R-29) | BL-19-13 |
| EXP-G12 | Figma has draft frames for Welcome, Profile and Matches only; the nine templates per experience and device, shell states and motion spec frames are missing | BL-07-08 |
| EXP-G13 | `check:ux` checks budgets against the strictest laptop budget only; nothing checks the rendered pages per experience and device | BL-21-05 |
| EXP-G14 | Admin brick has no outbox, so `PortalExperienceChanged` is recorded as an `AuditEntry` only; no other brick needs the event yet | Follow-up if a subscriber appears |
| EXP-G19 | Closed: textile button hover is built in `@matrimony/skin-heritage` (`TextileButtonBackdrop`) for `PremiumButton`, the More trigger and the select Done button, on hover, keyboard focus and press, 180 ms fade, instant with reduced motion. Dark-mode overlay waits for EXP-G18 | BL-07-12 |
| EXP-G20 | Partly closed: Appearance control in Account (System, Light, Dark), choice stored on the device (`matrimony.colorMode`, localStorage on web, SecureStore on native), pre-paint script in `apps/public-portal/public/index.html` (mode, background, theme-color), status bar per mode, reload on a settled system change. Still open: splash per mode, dark brand mark, a dark-coverage check in `design:build` and a committed Playwright run in both modes | BL-07-11 |
| EXP-G18 | Closed: `@matrimony/config` exports `palettes` (light and dark) and resolves `colors`, `gradients` and `shadows` for `colorMode` before any style is built; the Public Portal runs in light or dark, every screen checked at laptop and phone size in both modes. Staff themes stay light (`isColorModeSupported` false) | BL-07-11 |
| EXP-G17 | Closed: every Public Portal popup (OverflowMenu, SelectField, InterestSheet and its sheets, PhotoLightbox) uses `PopupSurface`; the heritage skin scales it in over 200 ms, shows a bright rotating colour glow and edge around every open popup, with the same colours washing over the background while it loads, and cycles status messages (skip under 300 ms, at least 600 ms, "Still working…" at 15 s, Retry at 30 s, slow colour fade instead of rotation when the device asks for reduced motion) | Done |
| EXP-G16 | Closed: textile accents are `SkinAccent` kinds drawn by the heritage skin (ikat band on the sign-in panel and phone tab bar, kantha rule under the brand and in dividers, butta before overlines and list points, jaali corner on hero banners, zari edge on featured cards); hidden from screen readers and absent in the staff portals | BL-07-10 |
| EXP-G15 | Closed for the shared components: no seals, diamond ornaments or gold frames in the sidebar, links, dividers, hero, cards and popups; Inter only (Playfair is no longer loaded); pill buttons. Screens compared with the Lean exports: Matches, Search results and Interests use the Figma photo-tile grid (`ProfileTileCard`, Send interest plus More), sign-in, register and reset password sit in a centred `AuthColumn`, the featured plan carries a Recommended overline | BL-07-09 |

## Conflicts between existing story UX and the new structures

| Id | Existing requirement | Conflict | Resolution in the spec |
|----|----------------------|----------|------------------------|
| EXP-C01 | SRCH-36: a "Show profiles I've contacted" toggle above results | uxStandards puts "Include contacted" in the Search overflow; the toggle would be a seventh visible option on phone | Keep it in overflow (filters sheet) on phone in every experience; on laptop and tablet the toggle may sit in the filter bar (within budget). Empty results still suggest it (BL-19-09) |
| EXP-C02 | PS-15: on laptop, settings left and an explanation panel right | Classic is a single centred column | Classic shows the explanation as a muted line under each choice; Lean and Premium keep the side panel (BL-19-10) |
| EXP-C03 | PRF-42: sticky action under the photo strip on phone | Premium puts primary actions in a sticky bottom bar | Premium uses its bottom bar; Lean keeps the sticky row under the strip; Classic places it under the highlights (BL-19-09) |
| EXP-C04 | INT-41: card actions in a row under the card on phone, at the right on laptop | Premium cards show one action plus More; Classic rows use text actions | Received interests are the exception to Premium's "one action plus More": Accept and Decline both stay visible (UX-04 allows two) and the rest goes to More; Classic shows them as text buttons (BL-19-09) |
| EXP-C05 | INT-42: reply-pending banner with "Reply now" on Interests | Adds a fifth visible option on Interests | Within every budget (5 on phone); banner placement per template (BL-19-09) |
| EXP-C06 | `/profile` and `/search` list six visible options | Premium and Classic phone allow five | "Preview as others see it" and "Save search" move to overflow on those devices (spec section 6) |
| EXP-C07 | uxStandards Premium navigation: "mobile shows the Menu only" | Lean phone keeps a bottom tab bar | Accepted difference: Premium phone has no bottom tabs; frequent pages are the first group of the Menu sheet |
