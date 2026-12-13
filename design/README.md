# Design system: Matrimony Premium

One set of design tokens drives both the Figma file and the apps.

```
design/tokens/tokens.json ──────┬──> design/figma-plugin/dist/code.js ──> Figma file (styles, variables, components, screens)
design/tokens/screens.json ─────┤
design/tokens/staffPortals.json ┘
design/tokens/tokens.json + staffPortals.json ──> packages/config/src/*.ts ──> @matrimony/ui ──> all three portals
Figma file ──(npm run design:pull)──> design/figma/exports/*.png
```

| Path | Contents |
|------|----------|
| `tokens/tokens.json` | Base tokens (the Public Portal look), the `public` theme and the Public `experiences` (Lean, Premium, Classic): colors, gradients, fonts, type scale, spacing, radius, shadows, breakpoints, device sizes. **Edit this to change the Public look.** |
| `tokens/screens.json` | Content of every designed Public Portal screen. |
| `tokens/staffPortals.json` | The Data Entry and Metadata portals: their `themes` (overrides of the base tokens) and their `screens`, in the same shapes. `buildDesign.mjs` merges it with the two files above. |
| `figma-plugin/` | Figma plugin that builds the whole design file. `src/plugin.js` is the source; `dist/code.js` is generated. |
| `scripts/buildDesign.mjs` | Builds the plugin bundle and regenerates `packages/config/src`. |
| `scripts/pullFigma.mjs` | Exports every screen frame from Figma as PNG into `figma/exports/`. |
| `figma/exports/` | Exported screens and a gallery `README.md`. |
| `figma/cache/` | Cached Figma API responses (git-ignored). |

## Portal themes

Each portal has its own theme: `public` in `tokens.json`, `dataEntry` and `metadata` in `staffPortals.json`, both under `themes` (overrides of the base tokens). The plugin builds styles, components and screens per theme, and `@matrimony/config` exports them as `portalThemes`.

| Theme | Portal | Purpose | Look |
|-------|--------|---------|------|
| `public` · Matrimony | Public | Members and guests find a partner | Lean premium: porcelain and white, ink type and buttons, one rosewood accent; Inter only; light navigation with hairlines |
| `dataEntry` · Bureau Workbench | Data Entry | Brokers enter and correct any member data | Teal `#0F6B6E` and saffron `#D9822B` on `#F3F6F6`; Inter only; compact spacing, 8 px corners, flat bordered cards; light sidebar |
| `metadata` · Control Center | Metadata | Admins control UI, user preferences, users, permissions and back office | Graphite navy `#111827`, indigo `#4338CA`, cyan `#0EA5A4` on `#F6F7FB`; Inter only; dark sidebar; settings panels and matrices |

Screen blocks in `screens.json`: `hero`, `cards`, `tabs`, `themes`, `form`, `profiles`, `checklist`, `matrix`, `settings`, `table`, `timeline`, `plans`, `conversation` (chat thread with sent and received bubbles and a composer), plus `actions` (header buttons) and `aside` (right column on laptop).

Every screen names its `brick` (`01 Identity` … `20 Reporting`, `System 01 · Member Onboarding`, or `00 Home`); the Screens page groups each portal's screens under one heading per brick. A `navigation` entry that starts with `# ` is a group heading in the laptop sidebar and is skipped in the tablet links and the phone tab bar. `navActive` names the navigation item a screen belongs to.

## The Public Portal look (Lean, spec section 0 of `docs/specs/experiences.md`)

- **Palette:** porcelain `#FAFAF9` and white surfaces, ink `#18181B` text and primary buttons, muted `#71717A`, hairlines `#E7E5E4`, and one rosewood accent `#B4325E` (token key `gold`) for the match score, active marker, links and the recommended plan.
- **Type:** Inter only, 600 headlines with tight tracking.
- **Surfaces:** flat white cards with a 1 px hairline and 12 px corners; shadows only on menus, sheets and sticky bars; no gradients, ornaments or seals.
- **Navigation:** white sidebar with a hairline edge (laptop), drawer (tablet), white header and bottom tab bar (phone); the active item sits on a mist fill.
- **Light and dark mode:** the `modes` block in `tokens.json` holds the dark palettes (Lean, Premium, Classic) and dark textile threads. The plugin draws every experience twice, for example "Lean" and "Lean Dark", in 01 Foundations, 02 Components and 03 Screens; each dark theme gets its own variable collection with a "Dark" mode (the free plan allows one mode per collection).
- **Textile button hover:** every Public button has a "State=Hover" variant with a textile pattern from `assets/textile-hover/` (Banarasi Paisley for Lean, Zardozi Jasmine for Premium, Kalamkari Bloom for Classic, Peacock & Lotus for Gold buttons) under a 64% white (light) or 32% black (dark) overlay. The plugin wires "While hovering → Change to", so every button instance in the Public screens shows it in prototype mode; 01 Foundations shows a "Button hover backgrounds" board. `buildDesign.mjs` embeds the images in the bundle.
- **Textile accents (signature):** tiny Indian textile details on small areas only, from the `textile` block in `tokens.json` and drawn by `figma-plugin/src/textileMotifs.js`: ikat border (sign-in card, phone tab bar), kantha stitch (sidebar and section rules), butta paisley (overline bullet), jaali lattice (hero corners at low opacity) and zari edge (featured cards). Public Portal only; at most two per screen on phone, three on laptop. 01 Foundations shows them under "Textile accents".

## 1. Build

```bash
npm run design:build
```

## 2. Generate the Figma file (one time, about 1 minute)

Figma's REST API cannot draw designs, so the design is created by a development plugin. This works on the free plan.

1. Install the **Figma desktop app** (development plugins only run in the desktop app) and sign in.
2. Create a new design file, for example **Matrimony Premium**.
3. Menu **Plugins → Development → Import plugin from manifest…** and choose `design/figma-plugin/manifest.json`.
4. Menu **Plugins → Development → Matrimony Premium Design Generator**, then one of:
   - **Generate light and dark themes**: everything (longest run).
   - **Generate light theme only** / **Generate dark theme only**: replaces only that mode; the other mode stays as it is.

   If the sub-menu does not appear, re-import the manifest (step 3), because Figma reads the menu when the plugin is imported.

The plugin builds three pages (the free plan allows three per file):

| Page | Contents |
|------|----------|
| 01 Foundations | Color, gradient, type, spacing, radius and shadow specimens for each theme. Styles are grouped by theme (`Public/`, `Data Entry/`, `Metadata/`) with one variable collection per theme. |
| 02 Components | Per theme: Button (Primary, Gold, Secondary, Ghost), Badge, Nav Item, Stat Card, Profile Card, Text Field. |
| 03 Screens | One section per portal in its own theme, grouped by brick; every screen at Mobile 390, Tablet 834 and Laptop 1440 widths (291 frames: Public 35, Data Entry 30, Metadata 32 screens covering all 20 bricks and the Member Onboarding system). Generation takes a few minutes. |

Running the plugin again replaces everything it created earlier and leaves your own layers alone.

## 3. Pull the screens into the repo

1. Copy the file key from the Figma URL `https://www.figma.com/design/<FileKey>/...`.
2. Put it in `Figma.FileKey` in `appsettings.Secrets.json` (repo root, git-ignored).
3. Run:

```bash
npm run design:pull
```

This uses at most **2 Figma API calls** (file structure and image URLs) and caches both for 24 hours; add `-- --force` to ignore the cache. The free plan has a small monthly budget for these endpoints, so run it only after real design changes.

## Changing the design

1. Edit `tokens/tokens.json` (or `tokens/screens.json`).
2. `npm run design:build` updates `@matrimony/config`; the portals pick it up on reload.
3. Re-run the plugin in Figma, then `npm run design:pull`.
