# QA findings: cycle 3 (2026-12-24)

Lifecycle steps 6 and 7 for cycle 3 "Trust you can see". It covers the 17 cycle 3 stories, all earlier suites again, and every screen of the three portals.

## Results

| Suite | Tests | Result |
|-------|-------|--------|
| Search, interests, photos, privacy, phone width, notifications, live chat, every screen (01 to 05, 08 to 11) | - | All passed |
| Walk-in and branch scope (06) | 5 | Set-up failed once on QA-20261224-13; passed after the fix |
| Access control (07) | 7 | Passed, with two new tests for ID-27 |
| Verification (12) | 8 | 8 passed |
| **All** | **97** | **97 passed**, over the full run and the reruns after fixes |

Specs 01 to 05 and 08 to 11 ran before the sign-in fix and the two label fixes, and were not repeated. Specs 06, 07 and 12 and the demo flows 10 and 13 ran after the sign-in fix.

## Findings

| ID | Area | Severity | Problem | Cause | Status |
|----|------|----------|---------|-------|--------|
| QA-20261224-13 | Functional | High | Signing in on two devices at the same moment could end in a server error. | Both sign-ins changed the same account row and the second save was refused. | Fixed (ID-27): sign-in takes the latest row version and saves again; the same code sent twice still opens one session |
| QA-20261224-14 | Trust | High | Cards and texts said "Verified" for members nobody had checked. | Hard-coded labels. | Fixed: only checked details show, each with its name |
| QA-20261224-15 | Security | High | Some managers, staff lists, matches and change history reached further than the person's rights. | Missing scope checks. | Fixed (MEM-34, MAT-26) |
| QA-20261224-16 | Privacy | Medium | On a shared computer, lists of the previous person could still be shown after a new sign-in. | The portal kept its cached answers. | Fixed (ID-26) |
| QA-20261224-17 | UI | Low | The review queue said "Member" instead of the name. | The name was read from the account, which can be empty. | Fixed: the profile name comes first |
| QA-20261224-18 | UI | Low | An ended check said "On your profile" next to the old value. | One label for two meanings. | Fixed: "Detail compared" |
| QA-20261224-19 | UI | Low | "PhD" was shown as "Ph D". | The label helper split every capital letter. | Fixed in `humanize` |
| QA-20261224-20 | Demo | Low | The latest changes tour opened "This profile is not available", so the gallery chapter was skipped. | It read a field that does not exist. | Fixed; no chapter is skipped |
| QA-20261224-21 | Functional | Low | Reading a chat does not mark its notification as read. | The two bricks do not tell each other. | Fixed in cycle 4 (CHAT-18) |
| QA-20261224-11 | Functional | Low | A request cancelled during the token check logged an error. | Raised inside the JWT handler. | Changed: the cancellation is caught there. Not forced in a test |
| QA-20261213-6 | Business rule | Low | Search cards showed "Contacted" without the interest status. | The response had no status field. | Fixed (SRCH-37) |

Screenshots: `docs/qa/screenshots/2026-12-24/`.

## Not covered

- Android and iOS builds; only the web portals were driven.
- A real malware scanner, and real email, SMS and push providers.
- Changed permissions on curation, overrides and family registration were checked by page loads and unit tests, not click by click.
