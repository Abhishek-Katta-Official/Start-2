# Preferences brick: gaps

This file compares the Confluence specification "Brick 04 — Preferences: Detailed Functional & Technical Requirements" with the code in `src/Bricks/04.Preferences`. The stories are PREF-01 to PREF-27 in `jira/plan/backlog/09-preferences.json` (epic EPIC-12).

Last reviewed: 2026-12-03.

## Decisions taken (section 14 of the spec)

These are the spec's recommended defaults.

| # | Decision | What the code does |
|---|----------|--------------------|
| 1 | One active set per member | `PartnerPreference` is the spec's PreferenceSet. There is one row per owner, with a unique index. |
| 2 | Modes are configurable per field | Each field allows Must have, Preferred, Acceptable, Excluded or For reference. Lower levels may only narrow the list. |
| 3 | Matchmakers relax criteria only through an approved exception | Staff edits to non-negotiable criteria are refused. The exception workflow itself is not built (PREF-23). |
| 4 | Missing candidate data is configurable per criterion | Each catalogue field has an `UnknownDataPolicy`. Matching receives `PassWhenUnknown`. |
| 5 | Configuration goes Platform → Tenant → Branch | `PreferenceFieldSetting` plus guardrails. |
| 6 | Only approved custom criteria | Custom criteria are not built yet (PREF-12). |
| 7 | Horoscope is optional and off by default | All six horoscope fields start disabled. |
| 8 | A version becomes active only by explicit activation | Saving changes only the draft. Activation publishes a new `PreferenceVersion`. |

## Built

- **Aggregate and versions:**
  - Draft criteria and published criteria are stored as typed JSON on the set.
  - An immutable `PreferenceVersion` is created at every activation, and the previous one is marked Superseded.
  - Restoring a version copies it into the draft.
  - Set numbers look like `PREF-000001`. The If-Match revision check returns 409 `preferences.concurrent_change`.
- **Field catalogue:** 52 fields in 8 sections, each with a data type, operators, modes, sensitivity, unknown-data policy, limits and options.
  - Option codes match the Profile values so that Matching compares like with like.
- **Validation:**
  - Data type, operator, mode, ranges against effective limits, strict options, required currency, weight and priority bounds.
  - Disabled fields cannot be changed. A saved value on a field that has since been disabled is kept but not used (PR-023).
- **Conflicts:**
  - Duplicate importance on the same field.
  - Must-haves that can never all be met.
  - A value that is both required and excluded.
  - A child field (community, sub-caste) without its parent field.
- **Completion:** uses the spec's section weights. Optional sections never lower it, and "No preference" counts as an answer.
- **Lifecycle:**
  - Draft → Active → Paused / Expired / Archived. Restore brings a set back as Paused.
  - Confirming the set records the date.
  - The end date is enforced on every read, and a daily expiry job runs at 00:30 UTC.
- **Activation rules:** activation is blocked by validation errors, conflicts and missing required fields.
  - It also needs `confirmExclusions` when the new version excludes more candidates than the active one.
- **Audit:**
  - A `PreferenceChangeAudit` row is written per changed criterion and per lifecycle action, with source, actor, reason and correlation id.
  - Sensitive values are hidden from staff who lack `PREFERENCE.SENSITIVE.VIEW`.
- **Events:** published through `PreferenceOutboxMessages` to `IPreferenceEventSubscriber`.
  - The payloads carry field codes only, never values.
  - The Member Onboarding system subscribes and refreshes its case.
- **Configuration:**
  - Effective fields per tenant and branch, with a configuration version (`P{n}.T{n}.B{n}`) and revision history per scope.
  - Guardrails: platform fields stay on; a field turned off above stays off; modes and operators only narrow; limits stay within platform bounds.
- **Templates:** platform and tenant templates can be created and published.
  - Applying a template only adds fields the draft does not have yet.
- **Security:**
  - 18 `PREFERENCE.*` permissions are granted to roles.
  - Access is allowed for the member, a delegate with profile access, or staff with the permission and the member inside their scope.
  - The `/shared/{ownerUserId}` view shows non-sensitive criteria only when the member chose Registered visibility.
- **Matching:**
  - Matching uses only sets that are active and in effect, built from the published criteria.
  - Excluded values filter candidates out.
  - An unknown candidate value passes when the field's policy allows it.
- **Frontend:**
  - `PreferenceManagementPanel` with Overview, Criteria by section, Versions and History tabs.
  - A Public Portal Preferences screen, and the profile wizard now saves and then activates.
  - A Data Entry "Preferences & versions" tab, and a Metadata Portal "Preference fields" screen.
- **Existing data:** the earlier flat preferences were imported in the background as version 1 (change type Import).
  - The flat `GET`/`PUT /api/preferences/me` contract still works.

## Gaps

| Area | Status | Gap | Story |
|------|--------|-----|-------|
| Feet and inches | Missing | Height is edited in centimetres only. | PREF-04 |
| Religion taxonomy | Partial | Only the parent field's presence is checked. Communities aren't validated against the selected religion, because there is no shared lookup service. | PREF-05 |
| Education rank | Partial | `EDUCATION_LEVEL` is captured, but Matching doesn't compare levels by rank. | PREF-06 |
| Income | Partial | Income is captured with a currency, but there is no exchange-rate source and Matching doesn't use it. | PREF-07 |
| Radius and relocation | Partial | Both are captured only. No geocoding, and relocation doesn't relax city matching. | PREF-08 |
| Custom criteria | Missing | No tenant-defined fields. | PREF-12 |
| Section configuration | Missing | No `PreferenceSectionConfiguration`. Section weights and order are fixed in `PreferenceSectionCatalogue`. | PREF-17 |
| Draft or publish configuration | Partial | Each save is published immediately as a new revision. There are no effective dates and no cache. | PREF-17 |
| `PreferenceCriterionOption` table | Not planned | Values are stored inside the criterion JSON. The spec allows this ("keep editable criteria in a draft aggregate"). | PREF-01 |
| Template screens | Missing | The API is complete. There's no admin screen and no picker in the editor. | PREF-19, PREF-25 |
| Search | Done | The Search brick builds Preference and Combined searches from the active published version (must-haves and exclusions) through `IMatchPreferenceSource`. | PREF-21 |
| Recommendation version | Missing | Recommendations don't store the preference version. Criterion weights and priority aren't used in scoring. | PREF-22 |
| Unknown policy Review | Partial | Review passes the candidate but nothing flags them for manual review. | PREF-22 |
| Matchmaker exceptions | Missing | No candidate-specific exception request or member approval (PR-017, PR-018). | PREF-23 |
| Matchmaker assignment | Partial | "Assigned member" means "inside the staff member's branch scope" until the Matchmaker brick has assignments. | PREF-23 |
| Step wizard | Partial | The editor works by section. There's no step-by-step wizard with a review step. | PREF-24 |
| Rate limits | Missing | Configuration and bulk endpoints aren't rate limited. | PREF-26 |
| Tenant isolation | Partial | Enforced through staff scope. `PartnerPreference` isn't `ITenantScoped` because tenant resolution is still a placeholder (JP7-06). | PREF-26 |
| Integration tests | Partial | 41 unit tests and a 32-step end-to-end script, but nothing runs automatically in CI. | PREF-27 |
| Field-level history | Changed | `PartnerPreference` is no longer `IChangeTracked`. The brick keeps its own audit instead, so Data Entry "Edited" markers no longer cover preferences, and old Admin history rows for preferences can't be reverted. | — |
