# Phase 2: Matchmaking Path

> Self-service matrimony or an assisted local bureau

| Stories | Story points | Implemented | Bricks |
|----|----|----|----|
| 13 | 63 | 11 of 13 | 02.Member, 03.Profile, 04.Preferences, 05.Search, 10.Tenant, 11.Branch, 12.Matchmaker, 14.Subscription |

## 1. Goal

Let every member choose how they want to find a partner: search the platform themselves (Path A) or hand the search to a local bureau matchmaker (Path B). Both paths end in candidate profiles that feed the Match Engine in Phase 3.

## 2. Journey steps

1. Choose Matchmaking Path
2. Path A: Choose Plan (Free to Luxury) -> Search & Filter Profiles -> View Matches
3. Path B: Choose Branch / Matchmaker -> Subscribe to Bureau Service -> Matchmaker Verifies Profile -> Matchmaker Searches DB

## 3. End-to-end flow

Published member opens Choose path -> Path A: picks a plan (Free, Basic, Premium, Elite, Luxury, Ultra Luxury) -> subscription Active -> Search with filters -> Matches ranked by partner preferences. Path B: picks a branch -> picks a matchmaker at that branch -> subscribes to Bureau Service -> member is assigned to the matchmaker -> matchmaker sees the member in Data Entry, verifies the profile and searches the database on the member's behalf.

## 4. Actors

| Actor | Role in this phase |
|----|----|
| Member | Chooses the path, plan or bureau |
| Matchmaker | Verifies assisted members and searches the database for them |
| Platform admin | Maintains plans, branches and matchmakers |

## 5. Portals and screens

| Portal | Screens |
|----|----|
| Public Portal | Choose path, Plans, Search, Matches, Bureau selection, Subscription status |
| Data Entry Portal | My assigned members, Database search |
| Metadata Portal | Plans catalogue (read) |

## 6. User stories

| ID | Story | Priority | Points | Portal | Epic | Jira | Status |
|----|----|----|----|----|----|----|----|
| JP2-01 | **Choose my matchmaking path**: As a member with a published profile, I want to choose self-service or assisted matchmaking, so that I find partners the way I prefer. | P0 | 3 | Public | EPIC-11 Member Profile Management | [SCRUM-134](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-134) | Implemented |
| JP2-02 | **Compare plans from Free to Ultra Luxury**: As a member, I want to compare plans and their features, so that I can pick the right one. | P0 | 3 | Public | EPIC-17 Subscription & Payments | [SCRUM-135](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-135) | Implemented |
| JP2-03 | **Subscribe to a plan**: As a member, I want to subscribe to a plan, so that its features are unlocked. | P0 | 5 | Public | EPIC-17 Subscription & Payments | [SCRUM-136](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-136) | Implemented |
| JP2-04 | **Search and filter profiles**: As a member, I want to filter profiles by age, religion, city and more, so that I find suitable people. | P0 | 8 | Public | EPIC-12 Search & Preferences | [SCRUM-137](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-137) | Implemented |
| JP2-05 | **View matches from my preferences**: As a member, I want to see profiles that fit my partner preferences, so that I don't have to set filters each time. | P0 | 5 | Public | EPIC-13 Matching Engine | [SCRUM-138](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-138) | Implemented |
| JP2-06 | **Choose a bureau branch**: As a member on the assisted path, I want to choose a local branch, so that I work with a bureau near me. | P0 | 3 | Public | EPIC-10 Multi-Tenant & Branch Management | [SCRUM-139](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-139) | Implemented |
| JP2-07 | **Choose a matchmaker**: As a member, I want to choose a matchmaker at my branch, so that one expert owns my search. | P0 | 3 | Public | EPIC-16 CRM & Matchmaker Operations | [SCRUM-140](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-140) | Implemented |
| JP2-08 | **Subscribe to the bureau service**: As a member, I want to subscribe to the bureau service, so that my matchmaker starts working for me. | P0 | 5 | Public | EPIC-17 Subscription & Payments | [SCRUM-141](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-141) | Implemented |
| JP2-09 | **See my assigned members**: As a matchmaker, I want to see the members assigned to me, so that I know whose profiles to verify and search for. | P0 | 3 | Data Entry | EPIC-16 CRM & Matchmaker Operations | [SCRUM-142](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-142) | Implemented |
| JP2-10 | **Search the member database**: As a matchmaker, I want to search all profiles including unpublished ones, so that I can find candidates for my clients. | P0 | 5 | Data Entry | EPIC-16 CRM & Matchmaker Operations | [SCRUM-143](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-143) | Implemented |
| JP2-11 | **See the plan catalogue in the Metadata Portal**: As a platform admin, I want to see the configured plans, so that I can check what members are offered. | P2 | 2 | Metadata | EPIC-18 Administration & Reporting | [SCRUM-144](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-144) | Implemented |
| JP2-12 | **Pay for a plan with Razorpay**: As a member, I want to pay with UPI, card or net banking, so that my plan activates instantly. | P0 | 13 | Public | EPIC-17 Subscription & Payments | [SCRUM-145](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-145) | Planned |
| JP2-13 | **Save a search and get alerts**: As a member, I want to save a search and be alerted to new results, so that I don't repeat it. | P2 | 5 | Public | EPIC-12 Search & Preferences | [SCRUM-146](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-146) | Planned |

## 7. Acceptance criteria

### JP2-01 Choose my matchmaking path

- **Given** my profile is Published **when** I choose Self-service **then** my path is saved and I am taken to Plans.
- **Given** my profile is not Published **when** I open Choose path **then** I am told to finish verification first.

### JP2-02 Compare plans from Free to Ultra Luxury

- **Given** I open Plans **when** the page loads **then** I see all six plans with price, tagline and features from the catalogue.

### JP2-03 Subscribe to a plan

- **Given** I choose Premium **when** I confirm **then** an Active Premium subscription is recorded for me (payment simulated).
- **Given** I already have an active plan **when** I choose another **then** the previous plan is replaced.

### JP2-04 Search and filter profiles

- **Given** I filter age 25-30 and city Hyderabad **when** I search **then** only Published profiles matching both filters are shown, without my own.
- **Given** I am on the Free plan **when** I use the education filter **then** I am asked to upgrade.

### JP2-05 View matches from my preferences

- **Given** my preferences are age 25-31 and Hindu **when** I open Matches **then** I see Published profiles in that range, best preference fit first.

### JP2-06 Choose a bureau branch

- **Given** three branches are active **when** I open Choose branch **then** I see each branch with its city and address.

### JP2-07 Choose a matchmaker

- **Given** I picked the Hyderabad branch **when** I open matchmakers **then** I see only Hyderabad matchmakers with their experience and languages.

### JP2-08 Subscribe to the bureau service

- **Given** I chose a branch and matchmaker **when** I subscribe **then** an Active Bureau Service subscription is recorded and I am assigned to that matchmaker.

### JP2-09 See my assigned members

- **Given** two members subscribed with me **when** I open Members **then** I see both with their profile status.

### JP2-10 Search the member database

- **Given** profiles exist in several statuses **when** I search with filters **then** I see matching profiles of every status, labelled with their status.

### JP2-11 See the plan catalogue in the Metadata Portal

- **Given** plans are configured **when** I open Plans **then** I see the same plans members see.

### JP2-12 Pay for a plan with Razorpay

- **Given** payment succeeds **when** the webhook arrives **then** the subscription activates exactly once.

### JP2-13 Save a search and get alerts

- **Given** I save a search **when** a new matching profile is published **then** I get a notification.

## 8. Functional requirements

| ID | Requirement |
|----|----|
| FR-P2-01 | A member chooses Path A (Self-service) or Path B (Assisted) and can change it later. |
| FR-P2-02 | The plan catalogue (Free to Ultra Luxury plus Bureau Service) is configuration data, not code. |
| FR-P2-03 | Subscribing creates an Active subscription. Payment is simulated in this phase; Razorpay comes in EPIC-17. |
| FR-P2-04 | Search filters: gender, age range, height range, religion, mother tongue, city, education, marital status; results are paged and show only Published profiles of the opposite gender by default. |
| FR-P2-05 | View Matches runs the search with the member's saved partner preferences and orders results by how many preferences match. |
| FR-P2-06 | Path B lists active branches, then matchmakers at the chosen branch with their current workload. |
| FR-P2-07 | Subscribing to Bureau Service assigns the member to the chosen branch and matchmaker. |
| FR-P2-08 | Matchmakers see their assigned members and can search the whole database, including profiles that are not yet published. |

## 9. Business rules

| ID | Rule |
|----|----|
| BR-P2-01 | Only members with a Published profile can search or view matches. |
| BR-P2-02 | Members never see their own profile in results. |
| BR-P2-03 | Free plan: basic filters only; advanced filters (education, mother tongue, height) need Basic or higher (feature gate ADVANCED_SEARCH). |
| BR-P2-04 | A member has one active plan subscription and at most one active bureau service. |
| BR-P2-05 | Matchmakers only see members of their own tenant. |

## 10. API endpoints

- `PUT /api/members/me/path`
- `GET /api/subscriptions/plans, GET /api/subscriptions/me, POST /api/subscriptions/me`
- `GET /api/profiles/search`
- `GET /api/branches, GET /api/matchmakers?branchId=`
- `GET /api/members/assigned (staff)`
- `GET /api/profiles/staff-search (staff)`

## 11. Domain events

`MatchmakingPathChosen`, `SubscriptionActivated`, `MatchmakerAssigned`

## 12. Out of scope for this phase

- Real payments and invoices (EPIC-17)
- Weighted compatibility score, horoscope and overrides (Phase 3 Match Engine)
- Saved searches and alerts
- Bureau CRM leads (Phase 6)

## 13. Open questions

- [ ] Can a member be on Path A and Path B at the same time?
- [ ] Final prices per plan and per city?
- [ ] Should Path B members also be able to search themselves?

## 14. Brick details

- [02.Member](../../src/Bricks/02.Member/REQUIREMENTS.md)
- [03.Profile](../../src/Bricks/03.Profile/REQUIREMENTS.md)
- [04.Preferences](../../src/Bricks/04.Preferences/REQUIREMENTS.md)
- [05.Search](../../src/Bricks/05.Search/REQUIREMENTS.md)
- [10.Tenant](../../src/Bricks/10.Tenant/REQUIREMENTS.md)
- [11.Branch](../../src/Bricks/11.Branch/REQUIREMENTS.md)
- [12.Matchmaker](../../src/Bricks/12.Matchmaker/REQUIREMENTS.md)
- [14.Subscription](../../src/Bricks/14.Subscription/REQUIREMENTS.md)
