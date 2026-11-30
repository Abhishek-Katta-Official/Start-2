# Metadata Portal

Expo (React Native + Expo Router) app that runs on web browsers (laptop, tablet, phone), Android and iOS from one codebase.

## Screens

| Route | Screen | Description |
|-------|--------|-------------|
| `/` | Overview | Control the Public Portal and the Data Entry Portal from one place. |
| `/master-data` | Master Data | Lookup lists used by forms and filters in both portals. |
| `/plans` | Plans and Feature Gates | Plans from Free to Luxury and the features each plan unlocks. |
| `/portal-settings` | Portal Settings | Branding, navigation and enabled features for each portal. |
| `/tenants` | Tenants and Branches | Approve bureaus and manage their branches. |

## Run

```bash
npm run web       # browser
npm run android   # Android device or emulator
npm run ios       # iOS simulator (macOS)
```

The app calls `Matrimony.Api` at `EXPO_PUBLIC_API_URL` (default `http://localhost:5001`). On a phone or emulator, set it to your computer's LAN address, for example `EXPO_PUBLIC_API_URL=http://192.168.1.10:5001`.

## Structure

| Path | Contents |
|------|----------|
| `src/app/` | Expo Router screens. `_layout.tsx` wraps every screen in the responsive `NavigationShell`. |
| `src/constants/` | API base URL, navigation items and the React Query client. |
| `assets/` | App icons and splash images. |

Shared components come from `@matrimony/ui`, theme from `@matrimony/config`, and API calls from `@matrimony/api-client` (see `packages/`).
