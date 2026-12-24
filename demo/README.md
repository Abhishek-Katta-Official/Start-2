# Feature demo (Playwright)

The demo starts everything locally, opens each portal in a visible browser and walks through every feature one at a time. A caption in the bottom-right corner names each feature and explains it.

## Run it

From the repo root:

```bash
npm run demo              # demo data, the three portal tours, the member journey, then the cycle 1 flows
npm run demo:journey      # demo data + the member journey only (sign-in to sign-out with the mouse)
npm run demo:data         # create or check the demo brokers and members only
npm run demo:public       # Public Portal only
npm run demo:data-entry   # Data Entry Portal only
npm run demo:metadata     # Metadata Portal only
npm run demo:cycle1       # the five cycle 1 flow demos (photo requests, privacy, interest replies, search options, walk-in)
npm run demo:live         # the cycle 2 flow: bell, grouped alerts, quiet hours and instant chat
npm run demo:checks       # the cycle 3 flow: a checked detail, from consent to the badge
npm run demo:matchmaker   # the cycle 4 flow: a matchmaker asks, the member allows, and takes it back
npm run demo:branches     # the cycle 5 flow: a branch opens, a move is asked, refused and accepted
npm run demo:report       # open the HTML report with a video of every run
```

Run one cycle 1 flow on its own with its file prefix, for example `npx playwright test --config demo/playwright.config.ts 05-photo-requests`.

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

[journey/memberJourney.ts](journey/memberJourney.ts) takes a new member, Ravi Kumar, through 37 chapters on a fresh phone number each run. A visible cursor moves, clicks (with an orange ripple) and types like a person would:

1. Arrives as a guest (the sidebar shows only Discover, Plans and Sign in), looks through the royal welcome page, compares plans, signs in with the mobile code.
2. Chooses "Myself", accepts terms and privacy, then fills all ten wizard steps: basic, personal, family, career, lifestyle, horoscope, contact, profile photo and gallery (the photo is mandatory; the demo uploads generated portraits through the file chooser), partner preferences, review and submit. Every choice is made in a dropdown.
3. A second window opens the Data Entry Portal. Broker Suresh signs in, approves Ravi in the verification queue and signs out.
4. Back on Ravi's screen: the profile is published. The sidebar now shows every member tab in groups; he closes and opens it. He looks at preferences and onboarding, buys Premium through the Simulated gateway and checks his payment history.
5. He searches (sorted by recently joined, filtered by city), shortlists Sravya, sends Ishita an interest with a message, views her profile (portrait, highlights, section cards), opens her photo gallery full screen and opens Matches with "Why?".
6. Ishita accepts on her own phone (an API call), Ravi starts a chat, and her reply arrives in the thread.
7. He visits Shortlists, Memberships, the bureau page and every Account tab, then signs out.

## Cycle 1 flow demos (with the mouse)

Each flow is a journey in `journey/` with its spec in `tours/`, from sign-in to sign-out, with a caption for every chapter. The people are created fresh on every run through the API ([data/cycle1/](data/cycle1/), phones `93` + run id + counter), found by user id or profile number, and hidden from search and matches when the run ends, so the other tours and the QA suite are not affected. A second person who answers on screen gets their own window, with its own video in `demo/results/<flow>-<person>/`.

| Spec | Journey | Chapters | Who | What it shows |
|------|---------|----------|-----|---------------|
| [05-photo-requests](tours/05-photo-requests.spec.ts) | [photoRequestsJourney](journey/photoRequestsJourney.ts) | 16 | Arjun (groom), Meera (bride, own window) | PRF-40..42: Arjun finds Meera in search, sees "Photos shared on request", requests; Meera declines Karthik and approves Arjun in Profile → Photo requests; Arjun sees the photos, withdraws his pending request to Divya; Meera revokes; the photos are hidden again |
| [06-privacy-centre](tours/06-privacy-centre.spec.ts) | [privacyCentreJourney](journey/privacyCentreJourney.ts) | 14 | Priya (bride) | PS-15, PS-18: Profile → Privacy; Visibility (who can find me, photos, contact, online, last seen, save); Blocked (names and dates, keep blocked, unblock); Consents (registration consents, keep, withdraw) |
| [07-interest-replies](tours/07-interest-replies.spec.ts) | [interestRepliesJourney](journey/interestRepliesJourney.ts) | 15 | Sneha (bride), Vikram (groom, own window) | INT-40..42: ten interests waiting four days pause her sending (banner and the refusal in Search); cards show only the server's actions; decline with a reason, ask for more information, accept; sending works again; Vikram reads only the kind message |
| [08-search-options](tours/08-search-options.spec.ts) | [searchOptionsJourney](journey/searchOptionsJourney.ts) | 10 | Vivek (groom) | SRCH-34..36, ID-23: gender locked from his profile, only brides; contacted profiles hidden and shown; Recently active this week and this month, respecting the last-seen audience; Advanced keeps the lock |
| [09-walk-in-registration](tours/09-walk-in-registration.spec.ts) | [walkInJourney](journey/walkInJourney.ts) | 12 | Suresh (Hyderabad matchmaker), Padma (Bengaluru staff, own window) | ID-24: branch choices from the staff scope with his own branch chosen, required fields, only the phone sent to Identity, the new member opens, the same phone again offers the existing record, Padma sees only her branch |

With the default settings in a visible window the five take about 12 minutes together: photo requests 2.6 min, privacy centre 2.2, interest replies 3.3 (it creates twelve members first), search options 1.8, walk-in 2.4.

Search result buttons are found inside the card that shows the profile number, so the demos work whether or not the accessible name includes it. After pulling new portal code, restart the portal dev servers with `--clear` if a screen still looks old: Metro on Windows can miss file changes.

Set-up done through the API before the cameras roll (and said so in the captions): approved photos with "On request" visibility, Karthik's and Arjun's earlier photo requests, Priya's two blocks (the portal has no Block button yet) and her optional consent, the ten interests to Sneha (moved four days back in LocalDB with `sqlcmd`), Vivek's interest to Charitha and each bride's last-seen audience. Every spec fails if a chapter is skipped.

## Live communication (cycle 2)

[journey/liveCommunicationJourney.ts](journey/liveCommunicationJourney.ts), spec [12-live-communication](tours/12-live-communication.spec.ts), 16 chapters with two windows open at once: Nitya (bride) and Rohit (groom, own window in `demo/results/live-communication-rohit/`). It shows NTF-01, 03, 07, 10, 17, 18, INT-44 and CHAT-07, 11, 16: "Your profile is live", an interest that raises the bell with no reload, two interests grouped into one alert, opening an alert lands on the right screen, chat that appears at once in the other window, Delivered, an alert that shows neither the text nor the name, security alerts always on, and quiet hours.

## Checked details (cycle 3)

[journey/verificationJourney.ts](journey/verificationJourney.ts), spec [13-verification](tours/13-verification.spec.ts), 17 chapters with three windows: Ananya (bride), a platform administrator on the Data Entry Portal (`demo/results/verification-staff/`) and Rohan (groom, `demo/results/verification-rohan/`). It shows VER-01 to 06, 08, 09, 11, 12, 14 and SRCH-37: consent before any document, sending a certificate, a decision that is refused until the document is opened, the record of who did what, search by "Education checked", the profile text that says what was compared and what it does not prove, and the check ending when the detail changes. The certificate is drawn for the demo and says so. Ananya's change of education is saved through the API, and the caption says so.

## Demo data

[data/seedDemoData.ts](data/seedDemoData.ts) runs first and can be run any number of times:

| Who | Phone | What |
|-----|-------|------|
| Suresh Broker | 9000000011 | MATCHMAKER, Hyderabad branch: reviews and approves profiles |
| Padma Broker | 9000000012 | BRANCH_STAFF, Bengaluru branch: registers and edits members, takes offline payments |
| Ishita Malhotra, Sravya Kodali, Nandini Joshi, Tanvi Deshpande | 9833300001-04 | brides with complete, published profiles and active preferences |
| Aditya Menon, Rohan Bhat, Siddharth Kapoor, Varun Chandra | 9833300005-08 | grooms with complete, published profiles and active preferences |

Everything goes through the real API: OTP sign-in, a profile photo and two gallery photos (portraits drawn by [data/portraitPng.ts](data/portraitPng.ts), approved by the platform admin; members seeded earlier get them on the next run), member registration with consent, every profile section, preferences activation, submission, and approval by the platform admin. Brokers get their role and bureau access through the Identity endpoints.

## How the demos are built

- **Tool:** [Playwright](https://playwright.dev) drives Microsoft Edge (`demo/playwright.config.ts`) and records a video of every run.
- **Mouse and typing:** [support/human.ts](support/human.ts) moves a visible cursor ([support/installCursor.ts](support/installCursor.ts)) to each element, clicks with a ripple and types letter by letter. `choose` opens a dropdown and picks the options.
- **Captions:** [journey/JourneyNarrator.ts](journey/JourneyNarrator.ts) and [support/runTour.ts](support/runTour.ts) draw the caption box ([support/renderCaption.ts](support/renderCaption.ts)) and attach a screenshot per chapter.
- **Data:** [data/](data/) creates people through the real API before the cameras roll.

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
| `DEMO_BROWSER_PATH` | unset | path to an installed Chromium; replaces `DEMO_BROWSER` (used on Linux machines and in containers) |
| `DEMO_SQL_SERVER` | LocalDB | server name for the few set-up steps that use `sqlcmd` |
| `QA_KEEP_MEMBERS` | unset | `1` keeps the QA members visible after `demo/playwright.qa.config.ts`, for suites that run side by side |
| `DEMO_MEMBER_PHONE` | `9876500001` | member used by the Public Portal tour |
| `DEMO_STAFF_PHONE` | `9000000001` | staff member used by the Data Entry tour |
| `DEMO_ADMIN_PHONE` | `9000000000` | platform admin used by the Metadata tour |
| `DEMO_API_URL` | `http://localhost:5001` | API address given to the portals |

Example (PowerShell): `$env:DEMO_DWELL = 6000; npm run demo:public`

## Adding a feature

Add a stop to the portal's tour file. A stop has a `title`, a `narration`, either `link` (a navigation label to click) or `path` (a route to open), and an optional `act(page)` that does something on the screen.
