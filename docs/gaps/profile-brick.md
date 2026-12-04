# Profile brick gaps

Source: Confluence "Brick 03 — Profile: Detailed Functional & Technical Requirements", stories PRF-01 to PRF-25 (Jira, under SCRUM-9 EPIC-11). Every gap below has a follow-up story PRF-26 to PRF-39 or an open task on an In Progress story. When a gap is closed, set the story (or task) to `Done` in `jira/plan/backlog/07-profile.json`, run `npm run jira:backlog` and `npm run jira:backlog-sync -- --apply`, then remove the row.

Last reviewed: 2026-12-02.

## What is built

| Area | Status | Notes |
|------|--------|-------|
| Profile core (number, profile for, managed by, version, metrics, concurrency) | Done | `PRF-000001` numbers from a SQL sequence; `If-Match` version check plus row version; 409 `profile.concurrent_change` |
| Lifecycle (draft, submitted, published, rejected, suspended, unpublished, archived) | Done | Date of birth, gender or marital-status change by a member after approval sends the profile back to review |
| Sections: basic, personal, family, career and income, religion and lifestyle, horoscope, contact | Done | Server validation per section; field codes in `details` |
| Education records | Done | Several records, one primary |
| Versions and restore | Done | Snapshot on every accepted change; restore creates a new version |
| Weighted completion and quality score | Done | Weights Basic 15, Personal 15, Family 10, Education 10, Career 15, Lifestyle 15, Horoscope 5, Photos 10, Contact 5 |
| Field configuration with platform, tenant and branch overrides | Done | Guardrails: protected, private, read-only and required only tighten; ranges inside platform limits; safe regex |
| Privacy projection (view and preview) | Done | Date of birth, employer, exact income, caste, contact never shown to other members by default |
| Photos and private documents with moderation | Done | Signature check, size and count limits, primary, visibility, reorder, protected content endpoints |
| PROFILE.* permissions and staff scope | Done | 22 permissions; the member-access policy now checks the staff member's bureau and branch scope |
| Outbox events and notifications | Done | `ProfileOutboxMessages`, `IProfileEventSubscriber` (SharedKernel) |
| Portals | Done | Public: nine-step wizard, profile management panel, profile view. Data Entry: all fields, profile management tab, photo and document moderation. Metadata: Profile fields screen |

## Gaps

| # | Gap | Story |
|---|-----|-------|
| 1 | Individual family members (`ProfileFamilyMember`) with per-person visibility | PRF-26 |
| 2 | Multiple career records | PRF-27 |
| 3 | Languages known and hobbies as records from master data | PRF-28 |
| 4 | Typed location records (current, native, birth, work) with postal code and visibility | PRF-29 |
| 5 | EXIF/GPS removal, resizing, thumbnails and malware scanning of uploads | PRF-30 |
| 6 | Signed short-lived URLs (Azure Blob adapter); development streams files through the API | PRF-31 |
| 7 | Published snapshot kept while a draft edit is pending; search and view read live fields | PRF-32 |
| 8 | Tenant-configurable completion weights and "approval required" policy (approval is always required today) | PRF-33 |
| 9 | Configuration versions, effective dates, publish and member form preview; overrides apply immediately | PRF-34 |
| 10 | Matches-only and on-request photo visibility (treated as hidden), per-field member privacy choices | PRF-35 |
| 11 | Matching and Verification subscribers for profile events; verification signals in quality (the Search subscriber is built) | PRF-36 |
| 12 | Lookup IDs from master data (marital status, education level, religion → community hierarchy, locations); values are stored as text | PRF-37 |
| 13 | Automated API integration tests in CI; logging of sensitive-field reads | PRF-38 |
| 14 | Wizard and Data Entry editor read the effective configuration for labels, hidden fields and required markers | PRF-39 |
| 15 | Tenant-defined custom fields (`ProfileCustomFieldValue`) | PRF-18 |
| 16 | Routes use the project convention `/api/profiles`, not `/api/v1/profiles`; API versioning is a platform decision | — |
| 17 | Effective configuration is not cached (`ICacheStore`) yet | PRF-34 |
