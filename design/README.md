# Design system: Matrimony Premium

One set of design tokens drives both the Figma file and the apps.

```
design/tokens/tokens.json ──┬──> design/figma-plugin/dist/code.js ──> Figma file (styles, variables, components, screens)
design/tokens/screens.json ─┘
design/tokens/tokens.json ────> packages/config/src/*.ts ──> @matrimony/ui ──> all three portals
Figma file ──(npm run design:pull)──> design/figma/exports/*.png
```

| Path | Contents |
|------|----------|
| `tokens/tokens.json` | Colors, gradients, fonts, type scale, spacing, radius, shadows, breakpoints, device sizes. **Edit this to change the look.** |
| `tokens/screens.json` | Content of every designed screen (portals, navigation, cards, tables, plans). |
| `figma-plugin/` | Figma plugin that builds the whole design file. `src/plugin.js` is the source; `dist/code.js` is generated. |
| `scripts/buildDesign.mjs` | Builds the plugin bundle and regenerates `packages/config/src`. |
| `scripts/pullFigma.mjs` | Exports every screen frame from Figma as PNG into `figma/exports/`. |
| `figma/exports/` | Exported screens and a gallery `README.md`. |
| `figma/cache/` | Cached Figma API responses (git-ignored). |

## Portal themes

Each portal has its own theme in `tokens.json` under `themes` (overrides of the base tokens). The plugin builds styles, components and screens per theme, and `@matrimony/config` exports them as `portalThemes`.

| Theme | Portal | Purpose | Look |
|-------|--------|---------|------|
| `public` · Matrimony Premium | Public | Members and guests find a partner | Wine, champagne gold, ivory; Playfair Display headlines; gradient navigation |
| `dataEntry` · Bureau Workbench | Data Entry | Brokers enter and correct any member data | Teal `#0F6B6E` and saffron `#D9822B` on `#F3F6F6`; Inter only; compact spacing, 8 px corners, flat bordered cards; light sidebar |
| `metadata` · Control Center | Metadata | Admins control UI, user preferences, users, permissions and back office | Graphite navy `#111827`, indigo `#4338CA`, cyan `#0EA5A4` on `#F6F7FB`; Inter only; dark sidebar; settings panels and matrices |

Screen blocks in `screens.json`: `hero`, `cards`, `tabs`, `themes`, `form`, `profiles`, `checklist`, `matrix`, `settings`, `table`, `timeline`, `plans`, `conversation` (chat thread with sent and received bubbles and a composer), plus `actions` (header buttons) and `aside` (right column on laptop).

Every screen names its `brick` (`01 Identity` … `20 Reporting`, `System 01 · Member Onboarding`, or `00 Home`); the Screens page groups each portal's screens under one heading per brick. A `navigation` entry that starts with `# ` is a group heading in the laptop sidebar and is skipped in the tablet links and the phone tab bar. `navActive` names the navigation item a screen belongs to.

## The Public Portal look

- **Palette:** deep wine (`#3F0C25` → `#8E2C5A` gradient) with champagne gold (`#B8893B`) on ivory (`#FBF8F4`).
- **Type:** Playfair Display for headlines and numbers, Inter for everything else.
- **Surfaces:** white cards with a soft wine-tinted shadow, a gold accent bar and 12 px corners.
- **Navigation:** wine gradient sidebar (laptop), gradient header with links (tablet), gradient header plus bottom tab bar (phone); the active item gets a gold marker.

## 1. Build

```bash
npm run design:build
```

## 2. Generate the Figma file (one time, about 1 minute)

Figma's REST API cannot draw designs, so the design is created by a development plugin. This works on the free plan.

1. Install the **Figma desktop app** (development plugins only run in the desktop app) and sign in.
2. Create a new design file, for example **Matrimony Premium**.
3. Menu **Plugins → Development → Import plugin from manifest…** and choose `design/figma-plugin/manifest.json`.
4. Menu **Plugins → Development → Matrimony Premium Design Generator**.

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
