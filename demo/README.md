# Feature demo (Playwright)

The demo starts everything locally, opens each portal in a visible browser and walks through every feature one at a time. A caption in the bottom-right corner names each feature and explains it.

## Run it

From the repo root:

```bash
npm run demo              # demo data, the three portal tours, then the member journey
npm run demo:journey      # demo data + the member journey only (sign-in to sign-out with the mouse)
npm run demo:data         # create or check the demo brokers and members only
npm run demo:public       # Public Portal only
npm run demo:data-entry   # Data Entry Portal only
npm run demo:metadata     # Metadata Portal only
npm run demo:report       # open the HTML report with a video of every run
```

The first run takes a few minutes, because the API builds and migrates LocalDB and each portal bundles for the web. Later runs reuse servers that are already running, such as `npm run public` or `dotnet run --project src/Host/Matrimony.Api`.

## What it starts

| Server | Address | Command |
|--------|---------|---------|
| API | http://localhost:5001 | `dotnet run --project src/Host/Matrimony.Api` (Development) |
| Public Portal | http://localhost:8081 | `npx expo start --web --port 8081` in `apps/public-portal` |
| Data Entry Portal | http://localhost:8082 | `npx expo start --web --port 8082` in `apps/data-entry-portal` |
| Metadata Portal | http://localhost:8083 | `npx expo start --web --port 8083` in `apps/metadata-portal` |

The servers stop when the demo ends, unless they were already running before it started.

## The member journey (with the mouse)

[journey/memberJourney.ts](journey/memberJourney.ts) takes a new member, Ravi Kumar, through 32 chapters on a fresh phone number each run. A visible cursor moves, clicks (with an orange ripple) and types like a person would:

1. Arrives as a guest, compares plans, signs in with the mobile code.
2. Chooses "Myself", accepts terms and privacy, then fills all nine wizard steps: basic, personal, family, career, lifestyle, horoscope, contact, partner preferences, review and submit.
3. A second window opens the Data Entry Portal. Broker Suresh signs in, approves Ravi in the verification queue and signs out.
4. Back on Ravi's screen: the profile is published. He looks at preferences and onboarding, buys Premium through the Simulated gateway and checks his payment history.
5. He searches (sorted by recently joined, filtered by city), shortlists Sravya, sends Ishita an interest with a message, views her profile and opens Matches with "Why?".
6. Ishita accepts on her own phone (an API call), Ravi starts a chat, and her reply arrives in the thread.
7. He visits Shortlists, Memberships, the bureau page and every Account tab, then signs out.

## Demo data

[data/seedDemoData.ts](data/seedDemoData.ts) runs first and can be run any number of times:

| Who | Phone | What |
|-----|-------|------|
| Suresh Broker | 9000000011 | MATCHMAKER, Hyderabad branch: reviews and approves profiles |
| Padma Broker | 9000000012 | BRANCH_STAFF, Bengaluru branch: registers and edits members, takes offline payments |
| Ishita Malhotra, Sravya Kodali, Nandini Joshi, Tanvi Deshpande | 9833300001-04 | brides with complete, published profiles and active preferences |
| Aditya Menon, Rohan Bhat, Siddharth Kapoor, Varun Chandra | 9833300005-08 | grooms with complete, published profiles and active preferences |

Everything goes through the real API: OTP sign-in, member registration with consent, every profile section, preferences activation, submission, and approval by the platform admin. Brokers get their role and bureau access through the Identity endpoints.

## The tours

| Tour | Signs in as | Stops |
|------|-------------|-------|
| [Public Portal](tours/publicPortalTour.ts) | demo member `9876500001`, created on first sign-in | Discover, Plans, Sign in, Profile, Profile wizard, Preferences, Onboarding, Search, Matches, Interests, Shortlists, Chat, Checkout (simulated payment), Payments, Memberships, Bureau, Account |
| [Data Entry Portal](tours/dataEntryPortalTour.ts) | matchmaker `9000000001` (Lakshmi P.) | Workspace, Members, Edit member, Memberships, Register walk-in, Onboarding, Verification, History, Curate, Interests, Payments desk, Leads, Account |
| [Metadata Portal](tours/metadataPortalTour.ts) | PlatformAdmin `9000000000` | Overview, Users, Roles, Permissions, Portal UI, Preferences, Back office, Master Data, Member/Profile/Preference/Search settings, Plans, Payments, Gateway, Matching, Engagement, Tenants |

Sign-in uses the phone OTP. In Development the API returns the code and the portal shows it, and the demo reads it from the screen.

The checkout stop buys the BASIC plan through the Simulated gateway, so each run adds a test order for the demo member in your local database.

If an action inside a stop fails, for example because a member list is empty, the demo records it as "demo step skipped" in the report and moves on.

## Settings

Set these as environment variables before `npm run demo`:

| Variable | Default | Meaning |
|----------|---------|---------|
| `DEMO_DWELL` | `3500` | milliseconds to stay on each feature |
| `DEMO_SLOWMO` | `250` | milliseconds between browser actions |
| `DEMO_MOUSE_STEPS` | `22` | steps the cursor takes moving to each target (more is smoother and slower) |
| `DEMO_TYPING` | `35` | milliseconds between typed characters |
| `DEMO_AFTER_CLICK` | `600` | milliseconds to wait after each click |
| `DEMO_JOURNEY_PHONE` | new each run | phone number for Ravi in the member journey |
| `DEMO_BROKER_PHONE` | `9000000011` | broker who approves Ravi |
| `DEMO_HEADLESS` | unset | `1` runs without a visible window, as a quick check |
| `DEMO_BROWSER` | `msedge` | Playwright channel: `msedge`, `chrome`, or `chromium` after `npx playwright install chromium` |
| `DEMO_MEMBER_PHONE` | `9876500001` | member used by the Public Portal tour |
| `DEMO_STAFF_PHONE` | `9000000001` | staff member used by the Data Entry tour |
| `DEMO_ADMIN_PHONE` | `9000000000` | platform admin used by the Metadata tour |
| `DEMO_API_URL` | `http://localhost:5001` | API address given to the portals |

Example (PowerShell): `$env:DEMO_DWELL = 6000; npm run demo:public`

## Adding a feature

Add a stop to the portal's tour file. A stop has a `title`, a `narration`, either `link` (a navigation label to click) or `path` (a route to open), and an optional `act(page)` that does something on the screen.
