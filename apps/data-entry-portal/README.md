# Data Entry Portal

Expo (React Native + Expo Router) app that runs on web browsers (laptop, tablet, phone), Android and iOS from one codebase.

## Screens

| Route | Screen | Description |
|-------|--------|-------------|
| `/` | Dashboard | Bureau staff and matchmakers enter and verify member data here. |
| `/members` | Members | Register members and manage their account status. |
| `/profiles` | Profiles | Enter biodata and partner preferences on behalf of members. |
| `/verification` | Verification | Verify phone numbers, photos and government IDs. |
| `/leads` | CRM Leads | Leads, follow-ups, meetings and family discussions. |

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
