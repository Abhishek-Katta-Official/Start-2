# 04 - Preferences

**Group:** Identity & Member
**Main entity:** `PartnerPreference`. It is the aggregate root that the spec calls `PreferenceSet`; the class keeps its existing name.
**REST route:** `/api/preferences`
**MCP tool prefix:** `preferences_`

## Responsibility

This brick records the kind of partner a member is looking for. It holds criteria with an importance (Must have, Preferred, Acceptable, Excluded or For reference), versions, a lifecycle and field configuration. Search and Matching use only the active published version.

The member's own biodata belongs to Profile. Matching owns scoring.

- Specification: Confluence "Brick 04 — Preferences: Detailed Functional & Technical Requirements".
- Stories PREF-01 to PREF-27 are in `jira/plan/backlog/09-preferences.json`.
- Gaps are in [docs/gaps/preferences-brick.md](../../../docs/gaps/preferences-brick.md); the detailed requirements are in [REQUIREMENTS.md](REQUIREMENTS.md).

## Model

| Entity | Table | Purpose |
|--------|-------|---------|
| `PartnerPreference` | `preference.PartnerPreferences` | One set per member (`OwnerUserId`). Columns:<br>- `PreferenceNumber` (`PREF-000001`, from `preference.PreferenceNumbers`), `ProfileId`, `Name`<br>- `Status`, `Visibility`, `Revision`, `CurrentVersionNumber`, `HasUnpublishedChanges`<br>- Effective dates, `CompletionPercent`<br>- `DraftCriteria` and `PublishedCriteria` as JSON |
| `PreferenceVersion` | `preference.PreferenceVersions` | An immutable snapshot taken at each activation (Published, then Superseded) |
| `PreferenceChangeAudit` | `preference.PreferenceChangeAudits` | One row per changed criterion or lifecycle action, with source, actor, reason and correlation id |
| `PreferenceFieldSetting` | `preference.PreferenceFieldSettings` | Field overrides per Platform, Tenant and Branch |
| `PreferenceConfigurationRevision` | `preference.PreferenceConfigurationRevisions` | The configuration history for each scope |
| `PreferenceTemplate` | `preference.PreferenceTemplates` | Platform and tenant starting sets |
| `PreferenceOutboxMessage` | `preference.PreferenceOutboxMessages` | Events sent to `IPreferenceEventSubscriber` |

## Rules (`Domain/Rules`)

- **Field catalogue:**
  - `PreferenceFieldCatalogue` defines 52 fields in 8 sections, each with a data type, operators, modes, sensitivity, unknown-data policy, limits and options.
  - Horoscope and radius fields are off by default.
- **Validation:**
  - `PreferenceCriterionValidation` and `PreferenceValueChecks` check each criterion.
  - `PreferenceConflictDetection` finds criteria that are both required and excluded, impossible must-haves, duplicates and missing parent fields.
- **Completion and activation:**
  - `PreferenceCompletion` scores sections at 25/10/15/15/15/10/5/5 and lists required fields that are missing.
  - `PreferenceActivationRules` blocks activation on problems and asks for confirmation when exclusions grow (`PreferenceExclusionGrowth`).
- **Configuration:**
  - `PreferenceFieldConfigurationRules` resolves Platform → Tenant → Branch.
  - `PreferenceFieldGuardrails` lets lower levels narrow the rules only, and platform fields stay on.
- **Changes:**
  - `PreferenceLifecycle` holds the status transitions.
  - `PreferenceNegotiationRules` stops staff from changing criteria the member marked non-negotiable.
- **Compatibility:** `LegacyCriteriaConversion` keeps the earlier flat form and the Matching snapshot working.

## REST endpoints

The same workspace routes exist under `/api/preferences/me` and `/api/preferences/members/{memberUserId}`.

- The members route uses the policy `PermissionOrMemberAccess(PREFERENCE.VIEW, Profile)`, and staff also need the specific `PREFERENCE.*` permission with the member inside their scope.
- Send `If-Match: "<revision>"` to detect concurrent edits.

| Method | Route (under the workspace) | Purpose |
|--------|-----------------------------|---------|
| GET / POST / PUT | `/` | Read, create (409 if one exists), or save the flat form into the draft |
| PUT | `/settings` | Name, description, visibility, effective dates |
| POST / PUT / DELETE | `/criteria`, `/criteria/{id}`, `/criteria/bulk` | Change draft criteria |
| POST / GET | `/validate`, `/summary` | Validation report; readable summary |
| POST | `/activate` (`confirmExclusions`), `/pause`, `/archive`, `/restore`, `/confirm` | Lifecycle |
| GET / POST | `/versions`, `/versions/{n}`, `/versions/{n}/restore`, `/active-version`, `/history` | Versions and audit |
| POST / GET | `/templates/{id}/apply`, `/configuration` | Apply a template; effective fields for this member |

The remaining endpoints sit directly under `/api/preferences`:

| Method | Route | Purpose |
|--------|-------|---------|
| GET | `/` | List of preference sets in the caller's scope. Needs `PREFERENCE.VIEW` |
| GET | `/statistics` | Counts by status and average completion |
| GET | `/shared/{ownerUserId}` | Non-sensitive criteria, only when the member shares them with registered members |
| GET | `/configuration/fields?tenantId&branchId`, `/configuration/sections` | Effective configuration |
| GET / PUT | `/configuration/{Platform\|Tenant\|Branch}?scopeId=` | Overrides at one level. Needs `PREFERENCE.CONFIG.VIEW` or `PREFERENCE.CONFIG.MANAGE` |
| GET / POST / PUT | `/templates`, `/templates/{id}`, `/templates/{id}/publish` | Templates. Changing them needs `PREFERENCE.TEMPLATE.MANAGE` |

## Jobs

- **`preferences.legacy-import`:** runs at startup and imports the earlier flat preferences as version 1.
- **`preferences.outbox-dispatch`:** runs at startup and every hour.
- **`preferences.expiry`:** runs daily at 00:30 UTC.

## MCP tools

These tools are read-only: `preferences_list`, `preferences_find_for_user`, `preferences_list_effective_fields`, `preferences_calculate_statistics`.

## Tests

- `tests/Matrimony.Preferences.Tests` (41 tests) covers validation, conflicts, completion, lifecycle, configuration, negotiation and legacy conversion.
- The Matching exclusion and unknown-policy tests are in `tests/Matrimony.Matching.Tests`.
