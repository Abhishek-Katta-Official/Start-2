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

## The look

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
| 01 Foundations | Color, gradient, type, spacing, radius and shadow specimens. Creates 24 color styles, 9 text styles, 2 shadow styles and a `Matrimony Premium` variable collection. |
| 02 Components | Button (Primary, Gold, Secondary, Ghost), Badge (Verified, Premium, Pending, Rejected), Nav Item, Stat Card, Profile Card, Text Field. |
| 03 Screens | One section per portal; every screen at Mobile 390, Tablet 834 and Laptop 1440 widths (27 frames). |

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
