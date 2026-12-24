# Market gaps

Lifecycle step 2 (see [DELIVERY-LIFECYCLE.md](../process/DELIVERY-LIFECYCLE.md)). Cycle 1, written 2026-12-12 from [competitors.md](competitors.md). Source tags such as `[S5]` point to that file's sources table. Each next cycle updates this file and does not replace it.

How this file was checked:

- Coverage was checked against the code on branch `System_update` and against [docs/gaps/](../gaps/README.md) and [missing-parts-2026-12-12.md](../reports/missing-parts-2026-12-12.md).
- **User value** (1-5) and **effort** (S = about 1 day, M = 2-5 days, L = more than a week) are *estimates*.
- **Rank** orders the gaps by value first, then by lower effort.

## 1. What users complain about

From app store reviews and consumer complaint sites. These are unverified individual accounts, but they repeat across brands.

| # | Complaint | Evidence |
|---|-----------|----------|
| C1 | Fake, duplicate, outdated or inactive profiles | BM reviews [S5]; Betterhalf "inactive profiles" [S13]; Marathi and Christian Matrimony complaints [S35]; BOOM report [S34] |
| C2 | Pushy sales calls and upgrades sold on promises of "more relevant profiles" | [S35], VIPShaadi [S21], BM assisted [S5], Jeevansathi [S10] |
| C3 | Refunds refused or never paid | Shaadi Select [S2], VIP [S20], Betterhalf [S13], BM [S9] |
| C4 | Assisted and VIP relationship managers who are unavailable, keep changing, or don't reply | Select Shaadi [S20][S18], VIP complaints [S21] |
| C5 | Accounts disabled or blocked without notice, then documents demanded | Shaadi [S2], Jeevansathi [S10][S12] |
| C6 | Few or no replies after paying; suspected fake likes; visibility loss after subscribing | Betterhalf [S13], BM assisted [S5] |
| C7 | Search ignores filters, misses profiles, repeats the same matches | BM [S5], Jeevansathi [S10] |
| C8 | Missing filters (family income, siblings) and wrong horoscope data (manglik) | Jeevansathi [S10] |
| C9 | Support hard to reach, automated, email only | Shaadi [S2], BM [S5], Jeevansathi [S10] |
| C10 | Photos misused or shown without consent | Elite allegation, Nov 2024 [S8] |
| C11 | Account recovery after an OTP sign-in creates a duplicate profile | Jeevansathi [S10] |
| C12 | Photo upload and verification stuck | Shaadi [S2], BM [S5] |

## 2. What no competitor does well

*Judgement from the matrix; estimates.*

- **Visible trust.** Everyone claims "verified", but no Indian site shows *what* was verified and when (phone, selfie, ID, education, employment, in-person visit). Betterhalf's claims did not match a reviewer's experience [S14]. Bumble lets members *filter* by verification and *ask* a match to verify [S28][S29]; no Indian matrimony site in our sources does.
- **Reply etiquette.** Indian sites sell more interests and contacts but do nothing about unanswered ones. Hinge's Your Turn Limits raised responsiveness by 20 % [S26]. No matrimony site offers polite decline templates or response-rate signals.
- **Accountable assisted service.** Assisted plans promise an RM, but the member cannot see the RM's activity, the promised number of introductions, response times or a named backup RM (C4).
- **Families working together.** "Profile created by parents" is common, but no site in our sources gives the candidate and the parents separate, scoped roles: who may see, shortlist, accept or chat. No site lets a family share a shortlist or approve a match.
- **Photo privacy that follows the relationship.** Photo control is either all-or-nothing or "Premium sees hidden photos" [S1]. That means paying unlocks photos, not consent. Nobody reveals photos only after mutual acceptance, or on a request the owner approves.
- **Fair moderation.** Hinge removes only the violating content and tells the user [S24]. Indian sites disable whole profiles without a reason (C5).
- **Meeting safety.** Tinder and Bumble share date plans with trusted contacts [S28][S33]. Matrimony sites, where families meet, have nothing like it.

## 3. What bureaus lack in their software

From Rishta Desk [S22] and the generic CRMs [S23]; absence means absence in their public listings.

- No member consent before a profile is shared with another family or bureau. Photo blur is the only privacy control [S22].
- No audit trail or change history, and no maker-checker on payments or refunds.
- No branch hierarchy, no matchmaker workload or capacity, no SLA tracking.
- No member-facing app tied to the bureau's records. Matches go out as WhatsApp cards and PDFs.
- No inter-bureau network for sharing profiles with consent and revenue share.
- No reporting on conversion, from lead to member to introduction to marriage.

What bureaus *do* value, and the platform should match:

- WhatsApp biodata cards
- Biodata import from WhatsApp and PDF
- Their own UPI collection with no platform fee
- A white-label storefront with their own domain

## 4. Where this platform can lead

1. **One platform for both paths:** self-service (Path A) and bureau-assisted (Path B) on the same records, with tenant isolation, consent and audit. No competitor in our sources has a bureau-grade back office *and* a consumer app.
2. **Trust you can see:** verification levels with dates on every card, a verified-only filter, and reasons on every moderation action.
3. **Consent-first privacy:** photos and contacts revealed by relationship stage (connected, approved request), not by payment.
4. **Accountable matchmaking:** an RM activity timeline, an introduction count against the plan, and SLA timers.
5. **Respectful engagement:** reply nudges, polite declines and response-rate badges.
6. **A family workspace:** scoped delegate roles (already modelled in Member), shared shortlists, a family approval step.

## 5. Ranked gaps

Coverage values:

- **Covered:** works end to end.
- **Partial:** built in part (the gap is named).
- **Backend only:** API done, no member or staff UI.
- **Missing:** not built.

| Rank | Gap | From | Value | Effort | Owner (brick / system) | Platform coverage today |
|------|-----|------|-------|--------|------------------------|-------------------------|
| 1 | **Photo reveal by relationship:** show `Matches` photos to connected members, and an "On request" photo request the owner approves | C10, §2 | 5 | S | 03 Profile (+ 07 Interest via `IInterestConnectionReader`) | **Partial.** `MediaVisibility` has `Matches` and `OnRequest`, but `ProfilePhotoFilter.IsVisibleToMembers` only passes `Public`/`Registered`, so those photos are never shown to anyone but the owner, delegates and staff. No photo-request flow. |
| 2 | **Member privacy centre:** hide or snooze the profile, photo, contact and last-seen audience, blocked list, consents | C10, C5, §4.3 | 5 | S | 17 PrivacySafety (UI in Public Portal) | **Backend only.** `PrivacyPreference` (discoverability, photo, contact, online, last-seen audience), blocks and consents have APIs. No `privacySafetyApi` in `@matrimony/api-client` and no Public Portal screen. Block and report exist only inside chat (`ChatSafetyActions`). |
| 3 | **Recently active signal and filter:** "active this week" on cards, a filter, and inactive profiles ranked lower | C1, C6, C7 | 5 | S | 05 Search (+ 01 Identity through a new SharedKernel activity reader) | **Missing.** Identity stores `UserAccount.LastSignInOn`. `CandidateSearchDocument` has `JoinedOn` and `ProfileUpdatedOn` but no activity field, and none of the 35 `SearchFieldCatalogue` fields covers activity. |
| 4 | **Visible verification levels with a verified-only filter** (phone, selfie, ID, education, employment, in-person) | C1, §2 | 5 | L | 16 Verification (+ 05 Search, 03 Profile) | **Missing.** The Verification brick is a scaffold (~5 %). Identity verifies phone. Profile moderates photos and documents. |
| 5 | **Respectful replies:** polite decline templates with reason codes, pending-reply count, a reply nudge before new interests (Your Turn style) | C6, §2 | 4 | S | 07 Interest | **Partial.** `InterestMessage.ReasonCode` and `MaximumPendingIncoming`/`Outgoing` policies exist. The decline UI sends no reason, the member UI ignores `availableActions` (interest gap P0), and there is no nudge. |
| 6 | **Hide profiles I already contacted, declined or dismissed** in search, with a toggle | C7 | 4 | S | 05 Search (+ 07 Interest contract; 06 Matching "Not interested") | **Missing in Search.** Matching has "Not interested" for recommendations. Search results do not exclude sent, received or declined interests. |
| 7 | **Accountable assisted service:** RM activity timeline visible to the member, introductions delivered vs plan, SLA, backup RM | C4, C2 | 5 | L | 12 Matchmaker + System 02 Matchmaking | **Missing.** Matchmaker ~10 %, S2 0 %. |
| 8 | **Moderation with reasons and an appeal** shown to the member, removing only the violating content | C5 | 4 | M | 17 PrivacySafety, 03 Profile | **Backend only.** `SafetyRestriction` with reasons, a second-moderator check and one appeal exist. No member or moderator UI (privacy-safety gap). |
| 9 | **Duplicate and fake profile detection** (same phone, photo or name and birth date), with a report-status page for the reporter | C1, C11 | 5 | M | 02 Member + 03 Profile + 17 PrivacySafety | **Partial.** Unique contacts in Identity; duplicate detection through Profile is open (missing parts 3.4). Reports go to `ModerationCase`, but the reporter sees no status. |
| 10 | **Transparent plans:** published refund rules, a cooling-off period, auto-renew opt-in, no "On request" price surprises for assisted plans | C2, C3 | 4 | M | 14 Subscription, 15 Payment | **Partial.** Immutable plan versions and refunds (maker-checker) exist. Renewals, cancellation, cooling-off and refund policy text are missing (R-10, R-11). |
| 11 | **Family workspace:** shared shortlist, family approval of a match, scoped delegate roles in the UI | §2, §4.6 | 4 | M | 02 Member, 08 Shortlist | **Partial.** `MemberUser` links and access grants exist. Shortlist sharing and delegated family access are open (shortlist gap). |
| 12 | **"Profile created by / managed by" shown on cards and in filters** | §2, family | 3 | S | 03 Profile, 05 Search | **Partial.** `ProfileFor` and `ManagedBy` are stored. `ProfileViewMapper` does not expose them, and Search has no such field. |
| 13 | **Calls without sharing the phone number** (masked voice or video) | matrix: Shaadi, BM SecureConnect [S1][S5] | 4 | L | 09 Chat + integration socket | **Missing.** Decision pending (R-14). |
| 14 | **Real-time chat and a notification inbox** | C9, matrix | 4 | L | 09 Chat, 18 Notification | **Missing.** Chat polls; Notification ~5 %. |
| 15 | **Kind-message nudge** ("Are you sure?") and a personal word filter in chat | §2 (Hinge, Bumble [S24][S28]) | 3 | S | 09 Chat | **Missing.** No word-list or tone check in Chat. |
| 16 | **Family filters asked for by users:** family income, number of siblings, siblings married | C8 | 3 | M | 03 Profile (`ProfileFamilyMember`), 05 Search | **Missing.** `ProfileFamilyMember` is open (profile gap). Search has `family.familyStatus`/`Type`/`Values`/`nativePlace` only. |
| 17 | **Meeting safety:** share meeting plans with family or trusted contacts, safe-meeting checklist | §2 (Tinder, Bumble [S28][S33]) | 3 | M | System 02 Matchmaking (meetings) | **Missing.** |
| 18 | **Bureau biodata tools:** WhatsApp biodata card, PDF biodata export, biodata import | §3 | 4 | M | 03 Profile, 13 CRM | **Missing.** No biodata export or card (grep found only free-text mentions). |
| 19 | **Inter-bureau sharing network** with consent and revenue share | §3, §4.1 | 4 | L | 10 Tenant, 12 Matchmaker, 17 PrivacySafety | **Missing.** Interests already cross tenants without sharing rules (interest gap P1). |
| 20 | **Support with SLA:** in-app tickets and status | C9 | 3 | M | 13 CRM (customer cases) | **Missing.** CRM ~5 %. |
| 21 | **Bureau conversion reporting:** lead to member to introduction to marriage | §3 | 3 | L | 20 Reporting | **Missing.** Reporting ~3 %. |
| 22 | **Account recovery** that never creates a duplicate profile on OTP sign-in | C11 | 3 | S | 01 Identity | **Likely covered** *(not tested)*. OTP sign-in resolves the existing `UserContact`. Needs an e2e check in step 6. |
| 23 | **Explainable matches** ("Why this match") | matrix: Betterhalf score [S13] | 3 | — | 06 Matching | **Covered.** Matches screen shows score, Why? and Not interested. |
| 24 | **Horoscope accuracy:** manglik and kundli detail | C8 | 3 | M | 06 Matching, 03 Profile | **Partial.** Basic `HoroscopeCompatibility` rules. Provider decision pending (R-15). |

## 6. Cycle 1 candidates

Each candidate meets three conditions:

- (a) it belongs to a brick that already works: Identity, Member, Profile, Preferences, Search, Matching, Interest, Shortlist, Chat, PrivacySafety, Subscription, Payment or Tenant;
- (b) it fits in roughly a day *(estimate)*;
- (c) it has clear user value.

Coverage was checked in the code on 2026-12-12.

### CY1-1: Photo reveal after connection, and photo requests (rank 1)

- **Owner:** 03 Profile. Reads 07 Interest through the existing SharedKernel `IInterestConnectionReader`.
- **Why:** families want photos seen only by people they have accepted (C10, [S8]). Today a photo set to `Matches` or `OnRequest` is invisible to everyone, which is a silent bug as well as a gap.
- **Scope:**
  - In `ProfilePhotoFilter` and `ProfileAccessResolver.IsVisibleToViewerAsync`, allow `Matches` when the viewer and the owner have an active connection.
  - Add a small `PhotoAccessRequest` (Pending, Approved, Declined, Revoked) so an approved request reveals `OnRequest` photos to that viewer.
  - Show "Photo visible after you connect" or "Request photo" on `ProfileViewCard`.
- **Done when:** unit tests cover each visibility for stranger, connected and approved-request viewers. The `/content` stream applies the same rule.

### CY1-2: Member privacy centre (rank 2)

- **Owner:** 17 PrivacySafety (the backend is done). Work is in `@matrimony/api-client` and the Public Portal.
- **Why:** members can't hide or snooze their profile or control photo and contact audience, although the API exists (C5, C10).
- **Scope:**
  - Add `privacySafetyApi` and `privacySafetyKeys` (preferences, blocks, consents).
  - Add a Public Portal `/privacy` screen with discoverability (Visible, Matches only, Hidden), photo, contact and last-seen audience, the blocked list with unblock, and granted consents with withdraw.
  - Add a link from Profile.
- **Done when:** changing discoverability to Hidden removes the profile from another member's search (already enforced through `IPrivacyPolicyDecider`). Typecheck and rules pass.
- **Follow-up, not in this cycle:** enforce `PhotoVisibility` and `ContactVisibility` from PrivacySafety inside Profile. Today only Profile's own per-photo visibility applies.

### CY1-3: "Recently active" signal and filter (rank 3)

- **Owner:** 05 Search, with 01 Identity implementing a new SharedKernel `IMemberActivityReader` (batch `LastSignInOn` by user id).
- **Why:** inactive and stale profiles are the most repeated complaint (C1, C6).
- **Scope:**
  - Read activity at query time for the result page. No projection change is needed, so there is no migration in Search.
  - Add an `activity.lastActiveWithinDays` filter to `SearchFieldCatalogue` and the filter UI.
  - Show an "Active this week" chip on result cards.
  - Respect PrivacySafety `LastSeenVisibility`: when hidden, show nothing and treat the member as unknown for the filter.
- **Done when:** unit tests cover the filter and the privacy rule.

### CY1-4: Respectful replies (rank 5)

- **Owner:** 07 Interest.
- **Why:** paid members get no replies (C6). Hinge's reply limit raised responsiveness by 20 % [S26].
- **Scope:**
  - Add a fixed list of polite decline reason codes (`InterestDeclineReasons`: not my preference, location, family decision, already in talks, other), sent as `ReasonCode` and shown to the sender only as a kind generic message.
  - Make the member `InterestCard` use the server's `availableActions` (closes part of interest gap P0, "Member-facing UI").
  - Add a "N interests waiting for your reply" banner. When pending incoming items older than the policy's days exceed a threshold, sending a new interest returns `interest.reply_pending` with a nudge.
  - Make the threshold a new `InterestPolicySettings` field, narrowed like the others. This needs one Interest migration.
- **Done when:** unit tests cover the reason validation and the nudge rule.

### CY1-5: Hide profiles already contacted or declined in search (rank 6)

- **Owner:** 05 Search, reading 07 Interest through a new SharedKernel `IInterestHistoryReader` (the counterpart ids with an open, accepted or declined request in either direction).
- **Why:** members see the same profiles again and again (C7).
- **Scope:**
  - Add an `excludeContacted` option, on by default for member searches and off for staff searches, applied after `CandidateEligibilityChecker`.
  - Show a "Show profiles I've contacted" toggle in `CandidateSearchPanel`.
- **Done when:** unit tests cover both directions and the staff default.

### Not chosen for cycle 1

- Ranks 4, 7 and 9 have high value, but they need bricks that are scaffolds (Verification, Matchmaker) or more than a day of work.
- Rank 12 ("profile created by") is a good half-day filler if a candidate finishes early.

## 7. Change log

| Date | Change |
|------|--------|
| 2026-12-12 | Cycle 1: first version, with 24 gaps and 5 cycle 1 candidates. |
| 2026-12-14 | Cycle 2: added section 8, notification and real-time candidates CY2-1..CY2-14. |

## 8. Cycle 2 candidates: notifications and real-time communication

Written 2026-12-14 from the "Cycle 2" section of [competitors.md](competitors.md) (tags S39 onwards). Value and size are estimates. Code coverage was checked against [docs/gaps/notification-brick.md](../gaps/notification-brick.md) (about 5 % covered: only the socket layer and a logging channel exist; producers call `INotificationDispatcher` directly; no stored notification; chat polls, no SignalR).

Market read:

- No Indian matrimony competitor showed a notification centre, per-category preferences, quiet hours or an unsubscribe page (all n/f). Global dating apps have settings but not quiet hours either (n/f).
- The loudest complaint is unwanted sales calls (N1, N2, [S43], [S5]), plus like-alert spam (N5) and notifications that fail to arrive (N4, N6).
- Bureau tools deliver by WhatsApp card only [S22]; staff alerts and family notification rules were not found.
- Shaadi's chat has delivery receipts and presence [S39]; Hinge and Bumble have no read receipts, Tinder sells them [S47].

Ranked (1 = do first). "Core slice" means the cycle 2 scope (stored notifications, templates, preferences, suppression, retry, bus, push).

| Rank | ID | Gap | Owner | Size | Value |
|------|----|-----|-------|------|-------|
| 1 | CY2-1 | Event bus and notification inbox with deduplication and outbox hand-off | Platform bus (SharedKernel + hosts) and 18 Notification | M | 5 |
| 2 | CY2-2 | In-app notification centre and bell, unread count, mark read | 18 Notification (+ portals) | M | 5 |
| 3 | CY2-3 | Real-time push to open portals (SignalR hub behind a socket) | Platform real-time socket | L | 5 |
| 4 | CY2-4 | Per-category and per-channel preferences, with security always on | 18 Notification | M | 4 |
| 5 | CY2-5 | Quiet hours and time zone | 18 Notification | S | 4 |
| 6 | CY2-6 | Instant chat delivery: push of new messages, delivered state, typing | 09 Chat on the real-time socket | M | 4 |
| 7 | CY2-7 | Interest and match alerts through the brick, rate-limited and grouped | 07 Interest, 18 Notification | S | 4 |
| 8 | CY2-8 | Unsubscribe and suppression (opt-out, bounce), contact-method consent | 18 Notification | S | 4 |
| 9 | CY2-9 | Retry with backoff and permanent/transient failure split, delivery receipts | 18 Notification | M | 3 |
| 10 | CY2-10 | Versioned templates and locales with allowlisted variables | 18 Notification | M | 3 |
| 11 | CY2-11 | Family or guardian copy of key alerts (with the member's consent) | 18 Notification with 02 Member links | M | 4 |
| 12 | CY2-12 | Matchmaker and bureau staff task alerts (reply due, intro pending) | 18 Notification, 12 Matchmaker | M | 4 |
| 13 | CY2-13 | Read receipts as a member-controlled privacy setting | 09 Chat with 17 PrivacySafety | S | 2 |
| 14 | CY2-14 | Daily digest of low-priority alerts | 18 Notification | M | 3 |

### Candidate detail

- **CY2-1 Event bus and inbox.** Gap: producers call the dispatcher directly, so a retried source outbox can notify twice (see gaps file, pipeline step 3). Evidence: code review only; competitors give no public detail. Core slice: yes. Shape: in-process bus over the existing outboxes plus `NotificationEventInbox` unique on event id.
- **CY2-2 Notification centre.** Gap: no competitor showed one (n/f), and the code stores nothing a member can read. Core slice: yes. Table, list and mark-read endpoints, bell in `NavigationShell`.
- **CY2-3 Real-time push.** Gap: Chat polls; competitor chat is real time (Shaadi [S39]). Core slice: yes. Add a `IRealtimePublisher` socket in Integrations.Abstractions, SignalR adapter in the API host, portal client with polling fallback.
- **CY2-4 Preferences.** Gap: only an unread Metadata Portal chip exists; global apps have toggles [S44]. Core slice: yes; categories TRANSACTIONAL, SECURITY, SERVICE, MARKETING as in the spec.
- **CY2-5 Quiet hours.** Gap: n/f at every competitor, so a differentiator. Core slice: yes; defer-not-drop for non-urgent pushes.
- **CY2-6 Chat delivery.** Gap: Chat has sequences and read counts but no push. Typing indicators are common (Bumble, Tinder [S47]). Core slice: push and delivered state; typing and presence later.
- **CY2-7 Interest alerts.** Gap: complaint N5 (alert spam) and N3 (promised alerts not delivered). Core slice: route the existing Interest subscriber through the brick with a per-hour cap and grouping.
- **CY2-8 Suppression.** Gap: unsubscribe not found at Indian competitors; sales-call complaints N1. Core slice: opt-out and contact-method consent from PrivacySafety `IConsentReader`; marketing never sent without consent.
- **CY2-9 Retry and receipts.** Gap: N4, N6 (undelivered OTP and alerts). Core slice: yes, on `IBackgroundJobScheduler`; real provider receipts later.
- **CY2-10 Templates.** Gap: 27 codes, no text. Core slice: minimal published templates in English; locales and admin editor later.
- **CY2-11 Family copy.** Gap: n/f except RM contact; family involvement is a cycle 1 theme. Later, needs consent design.
- **CY2-12 Staff alerts.** Gap: bureau software lacks them (n/f in [S22][S23]). Later; depends on Matchmaker brick maturity.
- **CY2-13 Read receipts.** Mixed market (none, none, paid [S47]); low value. Later.
- **CY2-14 Digests.** Daily alerts are common [S2][S10]; the brick table exists in the spec. Later, after quiet hours.

### In or out for cycle 2

- **In (core slice, bus and push):** CY2-1, 2, 3, 4, 5, 6 (push and delivered state only), 7, 8, 9, 10 (minimal).
- **Later:** CY2-11, 12, 13, 14, typing and presence, provider health and admin screens, WhatsApp and email real providers (need owner accounts).

## 9. Cycle 3 candidates: trust you can see

Written 2026-12-24 from the cycle 3 section of [competitors.md](competitors.md).

| Rank | ID | Gap | Owner | Size | Value |
|------|----|-----|-------|------|-------|
| 1 | CY3-1 | Nobody tells the reader what was checked, how, when and until when | 16 Verification, 03 Profile | M | 5 |
| 2 | CY3-2 | Plain consent before a document, with the wording version kept | 16 Verification | S | 5 |
| 3 | CY3-3 | Documents seen by one reviewer, every opening recorded, deleted after 30 days | 16 Verification | M | 5 |
| 4 | CY3-4 | A review desk a local bureau can run itself | 16 Verification, Data Entry Portal | M | 5 |
| 5 | CY3-5 | Checks that end, and a second reviewer for a refusal | 16 Verification | S | 4 |
| 6 | CY3-6 | Access gaps found in our own code (managers, staff lists, matches, change history) | 02, 06, 19 | S | 5 |
| 7 | CY3-7 | Search only profiles with a checked detail; interest status on cards | 05 Search | S | 4 |
| 8 | CY3-8 | Forget cached data when the person at the computer changes | Portals | S | 4 |
| 9 | CY3-9 | Signing in on several devices at once must not fail (found while testing this cycle) | 01 Identity | S | 3 |

**Later:** government ID and address checks (need the owner's legal decision, R-47), liveness and face match (specialist review), an outside ID provider (R-07), checks per tenant policy in the Metadata Portal.

**Privacy law.** India's Digital Personal Data Protection Rules were notified in November 2025, and most duties start 18 months later, around May 2027 [S56]. Consent wording, purpose limits and deletion are therefore built in from the start. This is not legal advice; R-48 asks for a review.

## 10. Cycle 4 candidates: a matchmaker who works with your permission

Written 2026-12-24 from the cycle 4 section of [competitors.md](competitors.md) and [the matchmaker gaps file](../gaps/matchmaker-brick.md). Size and value are estimates.

| Rank | ID | Gap | Owner | Size | Value |
|------|----|-----|-------|------|-------|
| 1 | CY4-6 | Access gaps in our own code: public staff directory exposes ids, any staff can act for any member, assignment is not validated, any staff can list another matchmaker's members | 12 Matchmaker, 02 Member, 01 Identity | M | 5 |
| 2 | CY4-1 | The member gives, sees and withdraws permission action by action (send interests, shortlist, see contact), enforced by every brick that acts | 12 Matchmaker (reader in SharedKernel), 07, 08, 03, Public Portal | L | 5 |
| 3 | CY4-4 | An activity log the member can read: who did what in their name, and when | 12 Matchmaker, Public Portal | M | 5 |
| 4 | CY4-2 | Assignment with history and reason, and an assigned person the member can see and ask to change | 12 Matchmaker, 02 Member, Public and Data Entry Portals | M | 5 |
| 5 | CY4-3 | Proposed matches with a reason the member answers; proposing or answering never contacts the candidate | 12 Matchmaker, 06 Matching, Public Portal | M | 4 |
| 6 | CY4-5 | Caseload limit per matchmaker, with an audited supervisor override | 12 Matchmaker, Data Entry Portal | S | 4 |
| 7 | CY4-7 | Reading a chat does not mark its notification as read (QA-20261224-21) | 09 Chat, 18 Notification | S | 3 |

**Order.** CY4-6 first because permission means nothing while any staff account can act for anyone. CY4-2 is built with or before CY4-1, since a permission belongs to an assignment.

**Coverage today.** The platform does not cover CY4-1 to CY4-5 as described ([matchmaker gaps](../gaps/matchmaker-brick.md), P0 to P1); CY4-6 and CY4-7 are open defects.

**Later:** task lists with SLA, introductions between two consenting members, performance reports.

## 11. Cycle 5 candidates: branches that are run properly

Written 2026-12-24 from the cycle 5 section of [competitors.md](competitors.md) and [the branch gaps file](../gaps/branch-brick.md). Size and value are estimates.

| Rank | ID | Gap | Owner | Size | Value |
|------|----|-----|-------|------|-------|
| 1 | CY5-6 | Access gaps in our own code: no branch permissions, and interrupted saves that leave a member with the wrong matchmaker | 11 Branch, 12 Matchmaker, 01 Identity | M | 5 |
| 2 | CY5-1 | Branches exist only as seed data: nobody can add, open, pause or close one | 11 Branch | M | 5 |
| 3 | CY5-3 | Staff move a member at once; neither the new branch nor the member is asked | 11 Branch, 02 Member, portals | L | 5 |
| 4 | CY5-4 | Nobody tells the member when a branch is open | 11 Branch, Public Portal | M | 4 |
| 5 | CY5-2 | Matchmakers exist only as seed data; a branch cannot see who has access | 12 Matchmaker, 01 Identity | M | 4 |
| 6 | CY5-5 | No screens for any of this | Data Entry Portal | M | 4 |

**Later:** moving many members when a branch closes, distance and map, branch settings that inherit from the bureau, tasks with SLA.
