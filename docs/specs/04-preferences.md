# 04. Preferences

Source: the detailed requirements document supplied by the product owner on 05 December 2026. Where it differs from CLAUDE.md (.NET 8, PostgreSQL, `/api/v1`, React web), CLAUDE.md wins; see [00-platform-baseline.md](00-platform-baseline.md) for the project adaptations.

# **Brick 04 — Preferences: Detailed Functional & Technical Requirements**

**Module:** `04.Preferences`\
**Purpose:** To capture, configure, validate and manage the partner criteria that a member is looking for in a matrimonial match.

The Preferences brick defines **what kind of partner a member is looking for**. It does not define the member's own biodata—that belongs to `03.Profile`.

For example:

- Profile: Member is 28 years old, 175 cm tall, lives in Hyderabad and works as a software engineer.
- Preferences: Wants a partner aged 24–29, height 155–170 cm, preferably from Telangana, with a postgraduate qualification.

Preferences become the input to Search and Matching. They also support matchmaker-assisted recommendations and explainable match scoring.

**Technology baseline:** .NET 8 Web API, EF Core, PostgreSQL, React, TypeScript and React Query.

## **1. Scope and boundaries**

### **1.1 What Preferences owns**

1. Partner age range.
2. Partner height range.
3. Marital status criteria.
4. Religion and community criteria.
5. Education criteria.
6. Career and occupation criteria.
7. Income criteria.
8. Location and relocation criteria.
9. Lifestyle criteria.
10. Family background criteria.
11. Horoscope criteria.
12. Physical and other optional criteria.
13. Custom tenant-specific criteria.
14. Must-have and preferred criteria.
15. Excluded criteria.
16. Preference visibility and privacy.
17. Preference versions and history.
18. Preference activation and expiry.
19. Multiple preference sets, if enabled by product policy.

### **1.2 What Preferences must not own**

| Functionality                          | Owning brick     |
| -------------------------------------- | ---------------- |
| Member's own biodata                   | Profile          |
| Actual member status                   | Member           |
| Login and identity                     | Identity         |
| Search execution and result pagination | Search           |
| Match compatibility calculation        | Matching         |
| Sending an interest                    | Interest         |
| Shortlisting a match                   | Shortlist        |
| Matchmaker assignments                 | Matchmaker       |
| Subscription entitlements              | Subscription     |
| Privacy and consent policy             | Privacy & Safety |

Preferences provides criteria and their priority. Search executes filters; Matching evaluates compatibility and calculates scores.

### **1.3 Key distinction: preference versus restriction**

Not every criterion should behave like a mandatory filter.

For example, a member might prefer:

- Age: 25–29.
- Education: Master's degree.
- Location: Hyderabad or Bengaluru.
- Income: ₹10–20 LPA.

But they may be willing to consider someone outside those preferences.

Therefore, each criterion needs an explicit matching mode.

| Mode          | Meaning                                     | Matching behavior                   |
| ------------- | ------------------------------------------- | ----------------------------------- |
| MUST_HAVE     | Essential condition                         | Candidate must satisfy it           |
| PREFERRED     | Desired condition                           | Improves compatibility score        |
| ACCEPTABLE    | Acceptable range or option                  | Candidate may qualify without bonus |
| EXCLUDED      | Explicitly unwanted                         | Candidate is excluded               |
| INFORMATIONAL | Captured but not used for filtering/scoring | Display only, subject to privacy    |

Never interpret a blank field as a rejection criterion.

## **2. Core design principles**

The Preferences brick should be **criteria-driven and configuration-driven**, rather than a collection of hardcoded forms.

Use these design principles:

1. One preference set belongs to one Member/Profile.
2. A preference set contains multiple independent criteria.
3. Each criterion has a matching mode, priority and optional weight.
4. Criteria support ranges, single values, multiple values and exclusions.
5. Every criterion has a stable field code, such as `AGE`, `HEIGHT_CM` or `EDUCATION_LEVEL`.
6. Preferences are versioned so the platform can explain which criteria produced an earlier recommendation.
7. Preferences can be changed without modifying the member's Profile.
8. Search and Matching consume a validated, published preference version.
9. Tenant configuration may extend supported criteria but cannot override platform privacy or security restrictions.
10. A missing preference means no constraint unless an explicit business rule says otherwise.

### **2.1 Recommended aggregate structure**

**PreferenceSet**

Member's active partner criteria

Basic criteria

Religion & community

Education

Career & income

Location

Lifestyle

Family

Horoscope

Custom criteria

Exclusions

**PreferenceVersion**

Immutable published criteria snapshot

**Search**

Candidate filtering

**Matching**

Compatibility scoring

Recommended default: one active preference set per Member. Historical versions are retained. Additional preference sets should be introduced only if there is a real business need—for example, separate criteria for different matrimonial profiles or a matchmaker maintaining a separate proposal set.

## **3. Entities and relationships**

### **3.1 Core entities**

#### **A.&#x20;**`PreferenceSet`**&#x20;— aggregate root**

Represents the member's partner-search criteria.

| Property         | Type              | Required | Rules                                    |
| ---------------- | ----------------- | -------- | ---------------------------------------- |
| Id               | UUID              | Yes      | Primary key                              |
| MemberId         | UUID              | Yes      | FK to Member                             |
| ProfileId        | UUID              | Yes      | FK/reference to Profile                  |
| PreferenceNumber | varchar(30)       | Yes      | System-generated unique number           |
| Name             | varchar(100)      | Yes      | Example: My Partner Preferences          |
| Description      | varchar(500)      | No       | Optional notes                           |
| Status           | enum              | Yes      | DRAFT, ACTIVE, PAUSED, EXPIRED, ARCHIVED |
| IsPrimary        | boolean           | Yes      | One primary active set per Member        |
| CurrentVersionId | UUID              | No       | Current published version                |
| EffectiveFrom    | timestamptz       | No       | Start date                               |
| EffectiveTo      | timestamptz       | No       | Expiry date                              |
| LastConfirmedAt  | timestamptz       | No       | Last confirmation                        |
| CreatedAt        | timestamptz       | Yes      | UTC                                      |
| CreatedBy        | UUID              | Yes      | Actor                                    |
| UpdatedAt        | timestamptz       | Yes      | UTC                                      |
| UpdatedBy        | UUID              | Yes      | Actor                                    |
| RowVersion       | concurrency token | Yes      | Concurrent update protection             |
| IsDeleted        | boolean           | Yes      | Soft-delete where policy permits         |

Rules:

- A PreferenceSet must belong to an existing Member and their Profile.
- The Profile and Member relationship must be validated.
- A Member may have only one primary active set under the default policy.
- A preference set cannot be active if its owner Member is closed or otherwise ineligible.
- The system must not silently activate a draft.
- The current published version must belong to the same PreferenceSet.

#### **B.&#x20;**`PreferenceVersion`

Stores an immutable snapshot of a preference set.

| Property        | Type         | Required | Rules                                                     |
| --------------- | ------------ | -------- | --------------------------------------------------------- |
| Id              | UUID         | Yes      | PK                                                        |
| PreferenceSetId | UUID         | Yes      | FK                                                        |
| VersionNumber   | integer      | Yes      | Unique within set                                         |
| Snapshot        | jsonb        | Yes      | Complete criteria snapshot                                |
| ChangeType      | enum         | Yes      | CREATED, MEMBER_EDIT, MATCHMAKER_EDIT, ADMIN_EDIT, IMPORT |
| ChangeSummary   | varchar(500) | No       | Optional                                                  |
| Status          | enum         | Yes      | DRAFT, PUBLISHED, SUPERSEDED                              |
| CreatedAt       | timestamptz  | Yes      | UTC                                                       |
| CreatedBy       | UUID         | Yes      | Actor                                                     |
| PublishedAt     | timestamptz  | No       | Publication time                                          |
| PublishedBy     | UUID         | No       | Publishing actor                                          |

Rules:

- Every published change creates a new version.
- Published versions cannot be edited in place.
- A historical version can be copied into a new draft.
- Search and Matching must know the version used for a calculation.
- A version must not be published until all enabled criteria pass validation.

#### **C.&#x20;**`PreferenceCriterion`

Represents one criterion within a preference set.

| Property            | Type         | Required | Rules                                                                                     |
| ------------------- | ------------ | -------- | ----------------------------------------------------------------------------------------- |
| Id                  | UUID         | Yes      | PK                                                                                        |
| PreferenceSetId     | UUID         | Yes      | FK                                                                                        |
| PreferenceVersionId | UUID         | Yes      | FK                                                                                        |
| FieldDefinitionId   | UUID         | Yes      | FK                                                                                        |
| FieldCode           | varchar(100) | Yes      | Stable code                                                                               |
| MatchMode           | enum         | Yes      | MUST_HAVE, PREFERRED, ACCEPTABLE, EXCLUDED, INFORMATIONAL                                 |
| Operator            | enum         | Yes      | EQUALS, NOT_EQUALS, BETWEEN, GREATER_THAN, LESS_THAN, IN, NOT_IN, CONTAINS, WITHIN_RADIUS |
| ValueJson           | jsonb        | No       | Validated criterion value                                                                 |
| Weight              | decimal(5,2) | No       | Used for scoring                                                                          |
| Priority            | smallint     | Yes      | Ordering/importance                                                                       |
| IsEnabled           | boolean      | Yes      | Enabled state                                                                             |
| IsNegotiable        | boolean      | Yes      | Whether matchmaker/member may relax it                                                    |
| Notes               | varchar(500) | No       | Private explanation                                                                       |
| CreatedAt           | timestamptz  | Yes      | UTC                                                                                       |
| UpdatedAt           | timestamptz  | Yes      | UTC                                                                                       |

Important:

- `FieldCode` must be resolved against an active field definition.
- `ValueJson` must be validated against the field's declared data type and operator.
- `Weight` must be ignored for `MUST_HAVE`, `EXCLUDED` and `INFORMATIONAL` criteria unless a separate scoring rule explicitly supports it.
- A criterion with `IsEnabled = false` must not be used by Search or Matching.
- A criterion cannot use an unsupported operator for its data type.

#### **D.&#x20;**`PreferenceCriterionOption`

Use this entity for multi-select criteria and normalized selected values.

| Property     | Type         | Required | Rules                              |
| ------------ | ------------ | -------- | ---------------------------------- |
| Id           | UUID         | Yes      | PK                                 |
| CriterionId  | UUID         | Yes      | FK                                 |
| OptionCode   | varchar(100) | Yes      | Lookup code                        |
| OptionValue  | varchar(200) | No       | Display/value snapshot if required |
| DisplayOrder | smallint     | Yes      | UI ordering                        |

Unique constraint: `(CriterionId, OptionCode)`.

Use this for religion, community, marital status, education levels, occupations, locations and other multi-select criteria.

#### **E.&#x20;**`PreferenceFieldDefinition`

Defines the platform-supported preference criteria.

| Property          | Type         | Required | Rules                                                              |
| ----------------- | ------------ | -------- | ------------------------------------------------------------------ |
| Id                | UUID         | Yes      | PK                                                                 |
| FieldCode         | varchar(100) | Yes      | Unique stable identifier                                           |
| SectionCode       | varchar(50)  | Yes      | BASIC, EDUCATION, etc.                                             |
| DisplayName       | varchar(150) | Yes      | Default label                                                      |
| DataType          | enum         | Yes      | STRING, INTEGER, DECIMAL, DATE, BOOLEAN, LOOKUP, MULTI_LOOKUP, GEO |
| AllowedOperators  | jsonb        | Yes      | Approved operator list                                             |
| AllowedMatchModes | jsonb        | Yes      | Approved matching modes                                            |
| DefaultWeight     | decimal(5,2) | No       | Default scoring weight                                             |
| IsSystemField     | boolean      | Yes      | Protected field                                                    |
| IsSensitive       | boolean      | Yes      | Privacy classification                                             |
| IsSearchable      | boolean      | Yes      | Search capability                                                  |
| IsActive          | boolean      | Yes      | Enabled state                                                      |
| DisplayOrder      | integer      | Yes      | Default ordering                                                   |

#### **F.&#x20;**`PreferenceFieldConfiguration`

Configures how each preference field behaves for platform, tenant or branch.

| Property             | Type         | Purpose                  |
| -------------------- | ------------ | ------------------------ |
| Id                   | UUID         | PK                       |
| FieldDefinitionId    | UUID         | FK                       |
| ScopeType            | enum         | PLATFORM, TENANT, BRANCH |
| ScopeId              | UUID?        | Scope identifier         |
| Label                | varchar(150) | UI label                 |
| HelpText             | varchar(500) | Guidance                 |
| IsVisible            | boolean      | Show/hide                |
| IsEnabled            | boolean      | Allow usage              |
| IsRequired           | boolean      | Required for completion  |
| IsSearchable         | boolean      | Search integration       |
| IsScorable           | boolean      | Matching integration     |
| AllowedModes         | jsonb        | Permitted match modes    |
| AllowedOperators     | jsonb        | Permitted operators      |
| MinimumValue         | numeric?     | Lower bound              |
| MaximumValue         | numeric?     | Upper bound              |
| DisplayOrder         | integer      | Ordering                 |
| EffectiveFrom        | timestamptz  | Start                    |
| EffectiveTo          | timestamptz? | End                      |
| ConfigurationVersion | integer      | Version                  |

#### **G.&#x20;**`PreferenceChangeAudit`

Tracks changes to important preference data.

| Property            | Type         | Purpose                           |
| ------------------- | ------------ | --------------------------------- |
| Id                  | UUID         | PK                                |
| PreferenceSetId     | UUID         | FK                                |
| PreferenceVersionId | UUID         | Affected version                  |
| FieldCode           | varchar(100) | Changed field                     |
| OldValue            | jsonb        | Previous value, access-controlled |
| NewValue            | jsonb        | New value, access-controlled      |
| ChangeSource        | enum         | MEMBER, MATCHMAKER, ADMIN, SYSTEM |
| ChangedBy           | UUID         | Actor                             |
| ChangedAt           | timestamptz  | UTC                               |
| Reason              | varchar(500) | Optional                          |
| CorrelationId       | UUID         | Request/event correlation         |

Do not copy sensitive values into ordinary logs. Apply retention and access controls to audit snapshots.

### **3.2 Preference sections and supported criteria**

The following is the recommended standard field catalogue. Each field should have a stable `FieldCode`, data type, supported operators and permitted matching modes.

#### **A. Basic partner criteria**

| Field code        | Property            | Data type     | Supported operators              |
| ----------------- | ------------------- | ------------- | -------------------------------- |
| `AGE`             | Preferred age       | Integer range | BETWEEN, GREATER_THAN, LESS_THAN |
| `HEIGHT_CM`       | Preferred height    | Integer range | BETWEEN, GREATER_THAN, LESS_THAN |
| `MARITAL_STATUS`  | Marital status      | Multi-lookup  | IN, NOT_IN                       |
| `CHILDREN_STATUS` | Children preference | Lookup        | IN, NOT_IN                       |
| `GENDER`          | Partner gender      | Lookup        | EQUALS, IN                       |
| `MOTHER_TONGUE`   | Mother tongue       | Multi-lookup  | IN, NOT_IN                       |

Example:

```
{
  "fieldCode": "AGE",
  "matchMode": "MUST_HAVE",
  "operator": "BETWEEN",
  "value": {
    "minimum": 25,
    "maximum": 30
  },
  "priority": 1,
  "isNegotiable": false
}
```

Rules:

- Age range must be logically valid: minimum must not exceed maximum.
- The candidate's age must be calculated from their date of birth, not from a stored age field.
- Height must use a standard unit internally (centimetres).
- UI may display feet/inches, but conversion must occur consistently.
- Marital status and children criteria must be independently configurable.

#### **B. Religion and community criteria**

| Field code           | Property           | Data type    |
| -------------------- | ------------------ | ------------ |
| `RELIGION`           | Religion           | Multi-lookup |
| `COMMUNITY`          | Community          | Multi-lookup |
| `SUB_COMMUNITY`      | Sub-community      | Multi-lookup |
| `CASTE`              | Caste              | Multi-lookup |
| `SUB_CASTE`          | Sub-caste          | Multi-lookup |
| `GOTRA`              | Gotra              | Multi-lookup |
| `RELIGIOUS_PRACTICE` | Religious practice | Lookup       |

Rules:

- Child options must depend on their parent lookup where the taxonomy requires it.
- A community must be valid for the selected religion.
- A sub-community must be valid for the selected community.
- Allow members to choose `ANY`, `NO_PREFERENCE` or specific options as appropriate.
- Do not interpret an empty selection as `ANY` if the criterion is explicitly enabled with a required value.
- These criteria are sensitive and should be private by default.
- A tenant may configure the form and permitted criteria, but cannot override platform privacy restrictions.

#### **C. Education criteria**

| Field code          | Property                    | Data type       |
| ------------------- | --------------------------- | --------------- |
| `EDUCATION_LEVEL`   | Minimum/preferred education | Lookup or range |
| `QUALIFICATION`     | Specific qualification      | Multi-lookup    |
| `SPECIALIZATION`    | Specialization              | Multi-lookup    |
| `UNIVERSITY_TYPE`   | Institution type            | Lookup          |
| `EDUCATION_COUNTRY` | Education country           | Multi-lookup    |

Examples:

- MUST_HAVE: Bachelor's degree or higher.
- PREFERRED: Master's degree.
- ACCEPTABLE: Any recognized degree.
- EXCLUDED: Specific qualification only where the member explicitly configures this criterion and the product policy permits it.

Rules:

- Define a platform-managed education hierarchy.
- Avoid comparing qualification labels alphabetically.
- Define an explicit education-level rank or equivalency mapping.
- Support multiple acceptable qualifications.
- Distinguish a qualification level from a specialization.

#### **D. Career and income criteria**

| Field code        | Property                | Data type     |
| ----------------- | ----------------------- | ------------- |
| `EMPLOYMENT_TYPE` | Employment type         | Multi-lookup  |
| `OCCUPATION`      | Occupation              | Multi-lookup  |
| `INDUSTRY`        | Industry                | Multi-lookup  |
| `JOB_LEVEL`       | Job seniority           | Lookup        |
| `ANNUAL_INCOME`   | Annual income           | Numeric range |
| `CURRENCY`        | Income currency         | Lookup        |
| `WORK_COUNTRY`    | Preferred work country  | Multi-lookup  |
| `WORK_LOCATION`   | Preferred work location | Location      |

Income rules:

- Store numeric amounts with explicit currency.
- Do not compare ₹10 lakh with $10,000 as raw numbers.
- If currency conversion is needed, Matching must use a defined exchange-rate source and conversion timestamp.
- Support `NO_PREFERENCE`, `NOT_DISCLOSED` and income ranges.
- A candidate who has not disclosed income should not automatically fail a preference unless the member explicitly selected a policy that treats missing information as disqualifying.

#### **E. Location and relocation criteria**

| Field code              | Property                  | Data type    |
| ----------------------- | ------------------------- | ------------ |
| `PREFERRED_COUNTRY`     | Preferred country         | Multi-lookup |
| `PREFERRED_STATE`       | Preferred state           | Multi-lookup |
| `PREFERRED_CITY`        | Preferred city            | Multi-lookup |
| `PREFERRED_REGION`      | Preferred region          | Multi-lookup |
| `LOCATION_RADIUS_KM`    | Distance radius           | Integer      |
| `RELOCATION_ACCEPTABLE` | Willing to relocate       | Boolean      |
| `NATIVE_LOCATION`       | Preferred native location | Multi-lookup |
| `NRI_ACCEPTABLE`        | NRI candidates acceptable | Boolean      |

Location rules:

- Support multiple cities and countries.
- Support radius-based preferences where the member chooses a centre location.
- Store geospatial coordinates only where required and permitted.
- Do not expose exact residential coordinates to other members.
- Distinguish current residence, native place and work location.
- Relocation preference must not be inferred from the selected city.
- A candidate living outside the preferred city may still qualify if relocation is acceptable.

#### **F. Lifestyle criteria**

| Field code         | Property            | Data type    |
| ------------------ | ------------------- | ------------ |
| `DIET`             | Diet preference     | Multi-lookup |
| `SMOKING`          | Smoking preference  | Multi-lookup |
| `DRINKING`         | Drinking preference | Multi-lookup |
| `FITNESS_LEVEL`    | Fitness preference  | Multi-lookup |
| `HOBBIES`          | Preferred hobbies   | Multi-lookup |
| `LANGUAGES`        | Preferred languages | Multi-lookup |
| `LIFESTYLE_VALUES` | Lifestyle values    | Multi-lookup |

Rules:

- Do not treat a candidate's undisclosed lifestyle information as a negative match automatically.
- Allow multiple acceptable values.
- Distinguish `NO_PREFERENCE` from `NOT_DISCLOSED`.
- Sensitive or potentially stigmatizing criteria should be governed by platform policy and not enabled indiscriminately.

#### **G. Family criteria**

| Field code           | Property                      | Data type    |
| -------------------- | ----------------------------- | ------------ |
| `FAMILY_TYPE`        | Preferred family type         | Multi-lookup |
| `FAMILY_STATUS`      | Family status                 | Multi-lookup |
| `FAMILY_VALUES`      | Family values                 | Multi-lookup |
| `FAMILY_LOCATION`    | Preferred family location     | Multi-lookup |
| `FAMILY_DESCRIPTION` | Free-text family expectations | Text         |

Rules:

- Free text must not be used as a direct search filter.
- Family preferences should be optional.
- Do not assume family income or status based on a candidate's occupation or location.

#### **H. Horoscope criteria**

| Field code                 | Property                    | Data type    |
| -------------------------- | --------------------------- | ------------ |
| `HOROSCOPE_REQUIRED`       | Horoscope available         | Boolean      |
| `RASHI`                    | Preferred Rashi             | Multi-lookup |
| `NAKSHATRA`                | Preferred Nakshatra         | Multi-lookup |
| `MANGLIK_STATUS`           | Manglik criteria            | Multi-lookup |
| `HOROSCOPE_COMPATIBILITY`  | Minimum compatibility score | Numeric      |
| `HOROSCOPE_MATCH_REQUIRED` | Horoscope matching required | Boolean      |

Rules:

- Horoscope preferences are optional by default.
- Do not calculate compatibility in the Preferences brick.
- Matching owns compatibility scoring and astrology integration.
- Unknown or missing birth details must be represented as unknown, not silently treated as compatible or incompatible.
- Store the matching rules and calculation version in Matching, not in the preference form.

#### **I. Custom criteria**

Allow tenant-defined criteria such as:

- Willingness to move abroad.
- Preference for a particular work arrangement.
- Specific family expectations.
- Custom bureau-specific matching questions.

Custom criteria require:

- Unique field code.
- Declared data type.
- Approved operators.
- Approved match modes.
- Display label and help text.
- Validation rules.
- Privacy classification.
- Search/scoring eligibility.
- Tenant scope.
- Effective configuration version.

Do not let tenant administrators execute arbitrary SQL, expressions or scripts through custom criteria.

### **3.3 Additional entities for advanced functionality**

#### **H.&#x20;**`PreferenceTemplate`

Reusable starting configurations maintained by the platform or tenant.

| Property           | Type                   |
| ------------------ | ---------------------- |
| Id                 | UUID                   |
| Name               | varchar(150)           |
| Description        | varchar(500)           |
| ScopeType          | enum: PLATFORM, TENANT |
| ScopeId            | UUID?                  |
| TemplateDefinition | jsonb                  |
| IsActive           | boolean                |
| CreatedAt          | timestamptz            |
| CreatedBy          | UUID                   |

Examples:

- Basic matrimonial preference template.
- Premium matchmaking template.
- Bureau-specific assisted matchmaking template.

A template must create a new PreferenceSet or draft version. It must never overwrite an existing member's preferences automatically.

#### **I.&#x20;**`PreferenceSectionConfiguration`

| Property                | Type         |
| ----------------------- | ------------ |
| Id                      | UUID         |
| SectionCode             | varchar(50)  |
| ScopeType               | enum         |
| ScopeId                 | UUID?        |
| Label                   | varchar(150) |
| IsVisible               | boolean      |
| IsEnabled               | boolean      |
| DisplayOrder            | integer      |
| IsRequiredForActivation | boolean      |
| EffectiveFrom           | timestamptz  |
| EffectiveTo             | timestamptz? |

This lets administrators configure the order and availability of entire preference sections independently from individual fields.

### **3.4 Entity relationship diagram**


**Important implementation note:** The diagram describes logical ownership. Avoid duplicating the full criterion data independently in the set and version tables. A practical implementation is to keep editable criteria in a draft aggregate, then publish an immutable snapshot and reference its version from the set.

## **4. Business logic and validation rules**

### **4.1 Preference creation**

Supported scenarios:

1. Member creates preferences during onboarding.
2. Member creates preferences later from their dashboard.
3. Parent or guardian creates preferences for a delegated Member.
4. Matchmaker creates preferences during an assisted matchmaking consultation.
5. Authorized staff applies a template as a starting point.

Business rules:

- Member and Profile must exist.
- Actor must have permission to manage preferences for that Member.
- A new set starts in `DRAFT`.
- Default criteria must not be interpreted as the member's actual choices.
- Every criterion must reference a valid field definition.
- The set must be linked to the correct Member and Profile.
- A preference set cannot be created for an archived or ineligible Member.
- The system records who created the set and the source channel.

### **4.2 Preference update**

Every update must follow this sequence:


Rules:

- Only authorized actors can update a preference set.
- The backend validates every criterion, even if the frontend has already validated it.
- Disabled fields cannot be updated through the API.
- Unsupported operators must be rejected.
- Values must match the field's declared data type.
- A multi-select value must contain only valid lookup IDs/codes.
- A numeric range must have a minimum less than or equal to its maximum.
- An update to one criterion must not overwrite unrelated criteria.
- Concurrent changes must return a conflict rather than silently overwrite another user's changes.

### **4.3 Preference lifecycle**

Recommended statuses:

| Status   | Meaning                            | Search usage |
| -------- | ---------------------------------- | ------------ |
| DRAFT    | Being created or edited            | No           |
| ACTIVE   | Published and currently applicable | Yes          |
| PAUSED   | Temporarily disabled by member     | No           |
| EXPIRED  | Past its effective date            | No           |
| ARCHIVED | No longer used                     | No           |

Lifecycle rules:

- A member can save an incomplete draft.
- A draft becomes active only after validation and explicit activation.
- Activating a new version supersedes the previous active version.
- Pausing a set removes its criteria from active search/matching processing.
- An expired set must not remain active simply because a background job failed.
- A member must be able to reactivate a paused set if the set is still valid.
- Archiving is not the same as deleting preference history.

### **4.4 Range validation**

For numeric ranges:

\\[ Minimum \leq Maximum \\]

Examples:

| Criterion | Valid      | Invalid    |
| --------- | ---------- | ---------- |
| Age       | 24–30      | 30–24      |
| Height    | 150–180 cm | 180–150 cm |
| Income    | ₹8–15 lakh | ₹15–8 lakh |
| Distance  | 50 km      | -10 km     |

Also validate against platform limits. A tenant cannot configure impossible or unsafe ranges simply by changing frontend controls.

### **4.5 Multiple values**

For criteria such as religion, education, occupation and location, support multiple acceptable options.

Example:

```
{
  "fieldCode": "PREFERRED_CITY",
  "matchMode": "PREFERRED",
  "operator": "IN",
  "values": [
    "HYDERABAD",
    "BENGALURU",
    "CHENNAI"
  ]
}
```

Rules:

- All values must be valid for the selected field.
- Duplicate options must be removed or rejected.
- Option ordering may be retained for display, but must not affect match results unless explicitly configured.
- `IN` means at least one selected option matches.
- `NOT_IN` means none of the selected excluded options match.

### **4.6 Must-have criteria**

A MUST_HAVE criterion is a hard eligibility condition.

Example:

```
{
  "fieldCode": "AGE",
  "matchMode": "MUST_HAVE",
  "operator": "BETWEEN",
  "value": {
    "minimum": 25,
    "maximum": 30
  }
}
```

If the candidate's calculated age is outside this range, the candidate does not pass this condition.

Rules:

- MUST_HAVE criteria must be explicit.
- A member must be able to understand that a hard criterion excludes candidates.
- A MUST_HAVE criterion with missing candidate data requires a configurable unknown-data policy.
- Do not silently convert a preferred criterion into a must-have criterion.
- A member or authorized delegate must confirm changes that materially increase exclusions.

### **4.7 Preferred criteria**

Preferred criteria contribute to compatibility scoring but do not automatically exclude a candidate.

Example:

- Preferred education: Master's degree.
- Candidate education: Bachelor's degree.
- Result: Candidate can remain eligible but receives a lower score.

Matching owns the exact score calculation. Preferences supplies the priority and configured weight.

### **4.8 Excluded criteria**

EXCLUDED explicitly prevents matching candidates who satisfy the excluded condition.

Example:

- Exclude a particular occupation category.
- Exclude a selected location.
- Exclude a selected marital status.

Rules:

- An exclusion must be explicit and traceable to the member's choice.
- Exclusion criteria must be clearly displayed in the preference editor.
- Conflicting must-have and excluded criteria must be rejected.
- Exclusion rules must follow platform policy and applicable legal requirements.

### **4.9 Negotiable preferences and matchmaker overrides**

This is particularly important for the assisted matchmaking business model.

A member may configure:

- Age: MUST_HAVE, not negotiable.
- Education: PREFERRED, negotiable.
- City: PREFERRED, negotiable.
- Horoscope: MUST_HAVE, not negotiable.

A matchmaker must not silently change the member's actual criteria.

Recommended workflow:

1. Matchmaker identifies a potentially suitable candidate outside a negotiable criterion.
2. System displays which criterion does not match.
3. Matchmaker requests permission to consider the candidate.
4. Member approves or declines.
5. Matching records the approved exception separately.
6. Original preferences remain unchanged.

The exception/override record should be owned by Matchmaker or Matching, not used to mutate the member's preference data.

Suggested override data:

| Property            | Purpose                              |
| ------------------- | ------------------------------------ |
| Id                  | Unique override ID                   |
| MemberId            | Preference owner                     |
| PreferenceVersionId | Original criteria version            |
| CandidateMemberId   | Candidate being considered           |
| FieldCode           | Criterion outside preference         |
| OriginalValue       | Original preference                  |
| ProposedValue       | Exception being requested            |
| Reason              | Matchmaker explanation               |
| RequestedBy         | Matchmaker                           |
| ApprovedBy          | Member or authorized delegate        |
| Status              | PENDING, APPROVED, REJECTED, EXPIRED |
| RequestedAt         | Request time                         |
| RespondedAt         | Response time                        |
| ExpiresAt           | Expiry                               |

An approved exception applies only to the specified candidate and criterion unless the member explicitly chooses to update their general preferences.

### **4.10 Unknown and undisclosed candidate data**

This is a critical matching rule.

Suppose the member requires a particular income range, but the candidate has not disclosed income.

Do not assume the candidate meets the criterion. Also do not automatically treat the candidate as failing every criterion.

Define an unknown-data policy for each field/matching mode:

| Unknown-data policy | Behavior                               |
| ------------------- | -------------------------------------- |
| FAIL                | Candidate fails the criterion          |
| PASS                | Candidate remains eligible             |
| IGNORE              | Criterion is not evaluated             |
| REVIEW              | Candidate is flagged for manual review |

Recommended defaults:

- MUST_HAVE: `FAIL` or `REVIEW`, depending on criterion and product policy.
- PREFERRED: `IGNORE` with no scoring bonus.
- INFORMATIONAL: `IGNORE`.
- EXCLUDED: Do not exclude without evidence that the exclusion applies.

The actual default must be configured by the platform for each field. Users must not be misled into thinking undisclosed data has been verified.

### **4.11 Preference completeness**

Calculate completeness separately from Profile completeness.

Example sections:

| Section                | Example weight |
| ---------------------- | -------------- |
| Basic criteria         | 25%            |
| Education              | 15%            |
| Career and income      | 15%            |
| Religion and community | 10%            |
| Location               | 15%            |
| Lifestyle              | 10%            |
| Family                 | 5%             |
| Horoscope              | 5%             |
| **Total**              | **100%**       |

Rules:

- Optional sections must not make a preference incomplete.
- `NO_PREFERENCE` is a valid explicit answer.
- An untouched field is not the same as `NO_PREFERENCE`.
- Completion is calculated by the backend.
- Completeness does not automatically activate a preference set.
- A member may activate a preference set with incomplete optional sections.

### **4.12 Conflict detection**

The system must detect contradictions such as:

- Age MUST_HAVE: 25–30, while AGE EXCLUDED: 27.
- Education MUST_HAVE: Master's, while education EXCLUDED: Master's.
- City MUST_HAVE: Hyderabad, while city EXCLUDED: Hyderabad.
- Income minimum greater than income maximum.
- A selected sub-community belonging to another community.
- A criterion using a disabled or unavailable lookup value.

The system should reject logically contradictory rules rather than allowing Search and Matching to resolve them differently.

## **5. Integration with Search and Matching**

Preferences is a provider of criteria, not the engine that applies them.

### **5.1 Search integration**

When a member searches for candidates:

1. Search identifies the member's active preference version.
2. Search obtains the supported criteria.
3. Search applies eligible hard filters.
4. Search applies the member's explicit exclusions.
5. Search retrieves matching candidate profiles.
6. Search applies privacy and visibility rules.
7. Search returns results with appropriate match explanations.

Search must never bypass profile visibility restrictions merely because a candidate satisfies the preferences.

### **5.2 Matching integration**

Matching consumes:

- Active preference version.
- Enabled criteria.
- Match mode.
- Priority.
- Weight.
- Unknown-data policy.
- Candidate profile data.
- Candidate visibility and eligibility status.

Example score concept:

\\[ Score = \frac{\sum (MatchedWeight_i \times CriterionWeight_i)} {\sum ApplicableWeight_i} \times 100 \\]

This is an illustrative scoring model, not a final scoring algorithm.

Rules:

- MUST_HAVE failures are evaluated before weighted scoring.
- EXCLUDED criteria are evaluated before weighted scoring.
- PREFERRED criteria contribute to the compatibility score.
- INFORMATIONAL criteria do not affect the score.
- Missing values follow the configured unknown-data policy.
- The final algorithm and weights are owned by Matching.
- Every recommendation should retain the preference version and matching-rule version used to produce it.

### **5.3 Domain events**

Publish events after successful database commits using a transactional outbox.

| Event                            | When emitted                  | Consumers              |
| -------------------------------- | ----------------------------- | ---------------------- |
| `PreferenceSetCreated`           | New set created               | Notification, Audit    |
| `PreferenceCriteriaUpdated`      | Draft criteria changed        | Audit                  |
| `PreferenceVersionPublished`     | New version activated         | Search, Matching       |
| `PreferenceSetActivated`         | Set activated                 | Search, Matching       |
| `PreferenceSetPaused`            | Set paused                    | Search, Matching       |
| `PreferenceSetExpired`           | Set expires                   | Search, Matching       |
| `PreferenceSetArchived`          | Set archived                  | Audit                  |
| `PreferenceCompletenessChanged`  | Completion changes            | Frontend, Notification |
| `PreferenceTemplateApplied`      | Template applied              | Audit                  |
| `PreferenceConfigurationChanged` | Field configuration published | Frontend, API cache    |

Event payloads should contain:

- PreferenceSetId.
- MemberId.
- ProfileId.
- VersionId.
- TenantId where applicable.
- Changed field codes.
- CorrelationId.
- OccurredAt.

Do not publish the full personal preference values to every consumer unnecessarily.

## **6. Frontend requirements — React + TypeScript**

The preference experience should be a guided wizard, with the ability to revisit and edit individual sections.

A member should not be forced to fill every criterion during registration.

### **6.1 Recommended folder structure**

```
04.Preferences/
├── api/
│   ├── preference.api.ts
│   ├── preference-criteria.api.ts
│   ├── preference-config.api.ts
│   └── preference-version.api.ts
│
├── components/
│   ├── PreferenceWizard/
│   ├── PreferenceSection/
│   ├── PreferenceFieldRenderer/
│   ├── PreferenceModeSelector/
│   ├── PreferenceRangeInput/
│   ├── PreferenceMultiSelect/
│   ├── PreferencePrioritySelector/
│   ├── PreferenceCompletion/
│   ├── PreferenceSummary/
│   ├── PreferenceConflictAlert/
│   └── PreferenceStatusBadge/
│
├── pages/
│   ├── MyPreferences/
│   │   ├── PreferenceOverview/
│   │   ├── BasicCriteria/
│   │   ├── ReligionCommunityCriteria/
│   │   ├── EducationCriteria/
│   │   ├── CareerIncomeCriteria/
│   │   ├── LocationCriteria/
│   │   ├── LifestyleCriteria/
│   │   ├── FamilyCriteria/
│   │   ├── HoroscopeCriteria/
│   │   ├── CustomCriteria/
│   │   ├── PreferenceSummary/
│   │   └── PreferenceHistory/
│   │
│   └── PreferenceAdministration/
│       ├── FieldDefinitions/
│       ├── FieldConfiguration/
│       ├── SectionConfiguration/
│       ├── PreferenceTemplates/
│       ├── MatchingModeConfiguration/
│       └── ValidationRules/
│
├── hooks/
│   ├── usePreferences.ts
│   ├── usePreferenceCriteria.ts
│   ├── usePreferenceConfiguration.ts
│   ├── usePreferenceVersions.ts
│   └── usePreferencePermissions.ts
│
├── schemas/
│   ├── basic-preferences.schema.ts
│   ├── education-preferences.schema.ts
│   ├── career-preferences.schema.ts
│   └── location-preferences.schema.ts
│
├── types/
│   ├── preference.types.ts
│   ├── preference-criterion.types.ts
│   └── preference-config.types.ts
│
└── utils/
    ├── preference-validation.ts
    ├── preference-completion.ts
    └── preference-summary.ts
```

### **6.2 Member screens**

| Screen               | Functionality                         |
| -------------------- | ------------------------------------- |
| Preference Overview  | Status, completion, active version    |
| Basic Criteria       | Age, height, marital status, children |
| Religion & Community | Religion, community, sub-community    |
| Education            | Education levels and qualifications   |
| Career & Income      | Occupation, employment, income range  |
| Location             | Country, state, city, relocation      |
| Lifestyle            | Diet, smoking, drinking, languages    |
| Family               | Family background criteria            |
| Horoscope            | Astrology preferences                 |
| Custom Criteria      | Tenant-configured fields              |
| Preference Summary   | Review all criteria together          |
| Preference History   | View previous versions                |
| Preference Settings  | Activate, pause, expire or archive    |

### **6.3 Preference wizard**

Recommended steps:

1. Basic partner criteria.
2. Religion and community.
3. Education.
4. Career and income.
5. Location.
6. Lifestyle.
7. Family.
8. Horoscope.
9. Additional criteria.
10. Review and activate.

Each step must:

- Display only enabled fields.
- Show which fields are required.
- Allow the user to select a match mode.
- Provide help text explaining how the criterion affects matches.
- Validate input before proceeding.
- Allow skipping optional sections.
- Save draft data.
- Show previous answers when revisiting.
- Support mobile layouts.

### **6.4 Match mode selection UI**

Each configurable criterion should let the member select its importance.

Example interaction:

**Preferred partner age**

Minimum age

# **25**

Maximum age

# **30**

**How important is this?**

Must have

Candidate must meet the age range

Illustrative UI. Actual controls and values come from the effective configuration.

For each field, the UI should explain:

- Must have: candidates outside the condition will be excluded.
- Preferred: candidates matching the condition may receive a higher score.
- Acceptable: candidate values are acceptable without necessarily increasing score.
- Excluded: candidates satisfying the condition will be excluded.
- Informational: saved for reference but not used for filtering or scoring.

Do not show unsupported modes for a field.

### **6.5 Preference overview**

**My Partner Preferences**

Active

Preference completion

# **85%**

**Criteria summary**

**Age**

Must have

25–30

**Height**

Preferred

155–170 cm

**Education**

Preferred

Master's degree

**Location**

Preferred

Hyderabad, Bengaluru

**Income**

Preferred

₹8–15 LPA

Illustrative data only — values are not a real member's saved preferences.

### **6.6 Frontend interaction requirements**

- Use React Query for server state.
- Use controlled forms for criteria.
- Use schema validation for immediate feedback.
- Backend remains the authoritative validator.
- Debounce search-like lookup controls.
- Support dependent lookups such as Religion → Community → Sub-community.
- Display configuration changes without requiring a new frontend deployment.
- Prevent double submission during activation.
- Use optimistic updates only for safe draft operations.
- Invalidate active preference queries after publishing.
- Display conflict messages when another authorized user changes the same preference set.

### **6.7 Matchmaker portal**

Matchmaker screens should support:

- View assigned member's active preferences.
- View must-have and preferred criteria separately.
- View non-negotiable criteria.
- View criteria that may be relaxed.
- Create a proposed candidate exception.
- Request member approval.
- View approval/rejection status.
- Compare candidate information with preferences.
- Record consultation notes separately from the member's actual preferences.

A matchmaker must not silently change a member's criteria.

### **6.8 Admin portal**

Administrators should be able to:

- Manage supported preference fields.
- Configure sections.
- Configure permitted operators.
- Configure matching modes.
- Configure default weights for Matching.
- Configure field visibility and requiredness.
- Create and publish templates.
- Configure tenant and branch overrides.
- View configuration history.
- Preview the member-facing form.

## **7. Property-level configuration requirements**

This is especially important for your multi-tenant marriage-bureau platform.

A field should have a definition independent of how it is displayed or used by a particular tenant.

### **7.1 Field configuration properties**

| Property          | Example                       | Configurable?            |
| ----------------- | ----------------------------- | ------------------------ |
| Field code        | `AGE`                         | No; platform-managed     |
| Label             | Preferred age                 | Yes                      |
| Help text         | Select your desired age range | Yes                      |
| Placeholder       | Enter age                     | Yes                      |
| Section           | Basic criteria                | Platform-controlled      |
| Visibility        | Show/hide                     | Yes, within policy       |
| Enabled           | Allow preference selection    | Yes, within policy       |
| Required          | Required for activation       | Yes, within policy       |
| Input type        | Range slider                  | Only compatible types    |
| Minimum value     | 18                            | Within platform bounds   |
| Maximum value     | 80                            | Within platform bounds   |
| Allowed operators | BETWEEN                       | Platform-constrained     |
| Allowed modes     | MUST_HAVE, PREFERRED          | Platform-constrained     |
| Default mode      | PREFERRED                     | Yes, within policy       |
| Searchable        | Used in Search                | Yes, platform-approved   |
| Scorable          | Used by Matching              | Yes, platform-approved   |
| Display order     | 1                             | Yes                      |
| Sensitive         | Sensitive classification      | Platform-controlled      |
| Lookup source     | Education levels              | Platform-managed         |
| Unknown policy    | REVIEW                        | Platform-controlled      |
| Custom field      | Tenant-defined question       | Yes, approved types only |

### **7.2 Configuration hierarchy**

**Platform**

Supported field catalogue, data types, security and matching restrictions

**Tenant**

Labels, visibility, section ordering, allowed fields and approved criteria

**Branch**

Permitted local presentation and operational overrides

**Effective Preference Configuration**

Same resolved rules for UI, API, Search and Matching

### **7.3 Example configuration**

Suppose a tenant wants to enable height as a mandatory criterion.

```
{
  "fieldCode": "HEIGHT_CM",
  "scopeType": "TENANT",
  "scopeId": "tenant-guid",
  "label": "Preferred height",
  "helpText": "Select your preferred height range",
  "isVisible": true,
  "isEnabled": true,
  "isRequired": false,
  "defaultMatchMode": "PREFERRED",
  "allowedMatchModes": [
    "MUST_HAVE",
    "PREFERRED",
    "ACCEPTABLE"
  ],
  "allowedOperators": [
    "BETWEEN",
    "GREATER_THAN",
    "LESS_THAN"
  ],
  "minimumValue": 100,
  "maximumValue": 230,
  "isSearchable": true,
  "isScorable": true,
  "displayOrder": 2
}
```

Here, `isRequired` refers to whether the user must configure the field before activation. It is different from `MUST_HAVE`, which determines how the criterion affects candidate eligibility.

### **7.4 Configuration resolution rules**

1. Load platform defaults.
2. Apply permitted tenant overrides.
3. Apply permitted branch overrides.
4. Validate each override against platform constraints.
5. Resolve the final effective configuration.
6. Return a configuration version.
7. Cache by tenant, branch and version.
8. Invalidate cache when a new configuration is published.

### **7.5 Important distinction: three different kinds of configuration**

Do not mix these settings:

| Configuration type    | Owner       | Example                                          |
| --------------------- | ----------- | ------------------------------------------------ |
| Form configuration    | Preferences | Display label, requiredness, input type          |
| Search configuration  | Search      | Whether the field can be used as a search filter |
| Scoring configuration | Matching    | Weight and compatibility scoring rule            |

Preferences may store the member's chosen importance, but Matching must own the final scoring algorithm.

**Never let a tenant configure arbitrary scoring code or SQL expressions.** Use approved operators, rule definitions and bounded numeric weights.

### **7.6 Configuration validation**

Before publishing configuration:

- Validate the field code.
- Validate data type and control type compatibility.
- Validate operator compatibility.
- Validate matching modes.
- Validate numeric bounds.
- Validate lookup dependencies.
- Validate default match mode.
- Validate required-field behavior.
- Validate tenant and branch scope.
- Reject prohibited privacy or security overrides.
- Create an immutable configuration version.
- Record who changed it and when.

If a configuration is changed after members have already saved preferences, do not silently erase, reinterpret or invalidate existing values. Run a compatibility check and require a controlled migration where necessary.

## **8. Backend API requirements**

Base route:

`/api/v1/preferences`

Use DTOs rather than exposing EF Core entities. All commands must enforce actor, Member, Profile, tenant and branch authorization.

### **8.1 PreferenceSet endpoints**

| Method | Endpoint                      | Purpose                         |
| ------ | ----------------------------- | ------------------------------- |
| POST   | `/`                           | Create preference set           |
| GET    | `/{preferenceSetId}`          | Get preference set              |
| GET    | `/by-member/{memberId}`       | Get Member's preference set     |
| PUT    | `/{preferenceSetId}`          | Update preference set metadata  |
| GET    | `/{preferenceSetId}/overview` | Get summary and completeness    |
| POST   | `/{preferenceSetId}/activate` | Activate preferences            |
| POST   | `/{preferenceSetId}/pause`    | Pause preferences               |
| POST   | `/{preferenceSetId}/archive`  | Archive preferences             |
| POST   | `/{preferenceSetId}/restore`  | Restore eligible archived set   |
| POST   | `/{preferenceSetId}/confirm`  | Confirm preferences are current |
| GET    | `/{preferenceSetId}/history`  | Get change history              |

### **8.2 Criterion endpoints**

| Method | Endpoint                       | Purpose                       |
| ------ | ------------------------------ | ----------------------------- |
| GET    | `/{id}/criteria`               | Get all criteria              |
| POST   | `/{id}/criteria`               | Add criterion                 |
| PUT    | `/{id}/criteria/{criterionId}` | Update criterion              |
| DELETE | `/{id}/criteria/{criterionId}` | Remove criterion              |
| POST   | `/{id}/criteria/bulk`          | Save multiple criteria        |
| POST   | `/{id}/validate`               | Validate draft                |
| GET    | `/{id}/summary`                | Get readable criteria summary |

The bulk endpoint should validate the whole submitted change set before saving. It should not partially save an invalid set unless partial success is an explicitly designed feature.

### **8.3 Version endpoints**

| Method | Endpoint                             | Purpose                       |
| ------ | ------------------------------------ | ----------------------------- |
| GET    | `/{id}/versions`                     | List versions                 |
| GET    | `/{id}/versions/{versionId}`         | Get a version                 |
| POST   | `/{id}/versions/{versionId}/restore` | Copy version into a new draft |
| GET    | `/{id}/active-version`               | Get active version            |

### **8.4 Template endpoints**

| Method | Endpoint                          | Purpose                  |
| ------ | --------------------------------- | ------------------------ |
| GET    | `/templates`                      | List permitted templates |
| GET    | `/templates/{templateId}`         | Get template             |
| POST   | `/templates/{templateId}/apply`   | Apply template as draft  |
| POST   | `/templates`                      | Create template          |
| PUT    | `/templates/{templateId}`         | Update template          |
| POST   | `/templates/{templateId}/publish` | Publish template         |

### **8.5 Configuration endpoints**

| Method | Endpoint                            | Purpose                     |
| ------ | ----------------------------------- | --------------------------- |
| GET    | `/configuration/effective`          | Get effective configuration |
| GET    | `/configuration/sections`           | Get preference sections     |
| GET    | `/configuration/fields`             | Get supported fields        |
| GET    | `/configuration/fields/{fieldCode}` | Get field definition        |
| PUT    | `/configuration/fields/{fieldId}`   | Update permitted settings   |
| POST   | `/configuration/custom-fields`      | Create custom field         |
| GET    | `/configuration/versions`           | Get configuration versions  |
| POST   | `/configuration/publish`            | Publish configuration       |

### **8.6 Lookup endpoints**

Use lookup APIs instead of hardcoding options in React.

Examples:

```
GET /api/v1/lookups/religions
GET /api/v1/lookups/communities?religionId={id}
GET /api/v1/lookups/sub-communities?communityId={id}
GET /api/v1/lookups/education-levels
GET /api/v1/lookups/occupations
GET /api/v1/lookups/industries
GET /api/v1/lookups/marital-statuses
GET /api/v1/lookups/locations
GET /api/v1/lookups/languages
```

The lookup service may be shared with Profile, but the Preferences module should consume its contracts rather than own duplicate lookup tables.

### **8.7 Example create request**

```
{
  "memberId": "member-guid",
  "profileId": "profile-guid",
  "name": "My Partner Preferences",
  "criteria": [
    {
      "fieldCode": "AGE",
      "matchMode": "MUST_HAVE",
      "operator": "BETWEEN",
      "value": {
        "minimum": 25,
        "maximum": 30
      },
      "priority": 1,
      "isNegotiable": false
    },
    {
      "fieldCode": "HEIGHT_CM",
      "matchMode": "PREFERRED",
      "operator": "BETWEEN",
      "value": {
        "minimum": 155,
        "maximum": 170
      },
      "priority": 2,
      "weight": 10,
      "isNegotiable": true
    },
    {
      "fieldCode": "EDUCATION_LEVEL",
      "matchMode": "PREFERRED",
      "operator": "IN",
      "values": [
        "MASTERS",
        "DOCTORATE"
      ],
      "priority": 3,
      "weight": 15,
      "isNegotiable": true
    }
  ]
}
```

The server must validate that:

- The Member owns the supplied Profile.
- Each field code exists.
- Every operator is allowed.
- Each value is compatible with its field.
- Each match mode is permitted.
- Weights are within configured bounds.
- The caller has permission to create preferences for the Member.

### **8.8 Example response**

```
{
  "preferenceSetId": "preference-guid",
  "preferenceNumber": "PREF-000123",
  "status": "DRAFT",
  "versionNumber": 1,
  "completionPercentage": 75,
  "criteriaCount": 3,
  "enabledCriteriaCount": 3,
  "createdAt": "2026-12-03T00:00:00Z"
}
```

Completion is server-calculated, not trusted from the request.

## **9. Permissions and authorization**

Recommended permission codes:

| Permission                    | Purpose                              |
| ----------------------------- | ------------------------------------ |
| `PREFERENCE.VIEW`             | View authorized preferences          |
| `PREFERENCE.CREATE`           | Create preference set                |
| `PREFERENCE.UPDATE`           | Edit preferences                     |
| `PREFERENCE.DELETE`           | Request deletion                     |
| `PREFERENCE.ACTIVATE`         | Activate a set                       |
| `PREFERENCE.PAUSE`            | Pause a set                          |
| `PREFERENCE.ARCHIVE`          | Archive a set                        |
| `PREFERENCE.HISTORY.VIEW`     | View preference history              |
| `PREFERENCE.VERSION.RESTORE`  | Restore a version into a draft       |
| `PREFERENCE.TEMPLATE.VIEW`    | View templates                       |
| `PREFERENCE.TEMPLATE.MANAGE`  | Manage templates                     |
| `PREFERENCE.CONFIG.VIEW`      | View configuration                   |
| `PREFERENCE.CONFIG.MANAGE`    | Manage field configuration           |
| `PREFERENCE.CONFIG.PUBLISH`   | Publish configuration                |
| `PREFERENCE.MATCHMAKER.VIEW`  | View assigned member preferences     |
| `PREFERENCE.MATCHMAKER.EDIT`  | Edit with delegated authority        |
| `PREFERENCE.OVERRIDE.REQUEST` | Request candidate-specific exception |
| `PREFERENCE.SENSITIVE.VIEW`   | View authorized sensitive criteria   |

Access rules:

- Members can manage their own preference sets.
- Parents/guardians require an active delegation grant.
- Matchmakers can view only assigned members and authorized preference fields.
- Matchmakers cannot change non-negotiable criteria without the member's explicit authorization.
- Branch users are limited to their tenant and branch scope.
- Admin access to sensitive preferences must be explicitly permission-controlled and audited.
- Tenant configuration permissions must not grant access to members' private preference values automatically.

## **10. Security and non-functional requirements**

### **10.1 Security**

1. Enforce tenant isolation.
2. Verify Member/Profile ownership on every write.
3. Validate every field and operator server-side.
4. Protect sensitive preference data.
5. Do not expose private criteria through public profile APIs.
6. Apply encryption in transit and at rest.
7. Audit changes by member, delegate, matchmaker and administrator.
8. Prevent unauthorized preference discovery across tenants.
9. Prevent custom-field values from executing SQL or scripts.
10. Protect APIs from mass assignment.
11. Apply rate limits to configuration and bulk-update endpoints.
12. Retain history according to applicable privacy and retention policies.

**Privacy distinction:** A member's partner preferences are not automatically public just because their profile is published. Preference visibility must be independently controlled.

### **10.2 Performance targets**

Initial engineering targets:

| Operation                   | Target                                             |
| --------------------------- | -------------------------------------------------- |
| Get active preferences      | P95 under 300 ms                                   |
| Get effective configuration | P95 under 300 ms                                   |
| Save a single criterion     | P95 under 500 ms                                   |
| Bulk-save criteria          | P95 under 700 ms for normal payload sizes          |
| Activate preference set     | P95 under 700 ms, excluding asynchronous consumers |
| Preference event processing | Retryable and observable                           |
| Concurrent edits            | No silent lost updates                             |

### **10.3 Database indexes and constraints**

Recommended indexes:

| Table                        | Index                                                    |
| ---------------------------- | -------------------------------------------------------- |
| PreferenceSet                | Unique MemberId for primary active set, where applicable |
| PreferenceSet                | MemberId, Status                                         |
| PreferenceSet                | ProfileId                                                |
| PreferenceVersion            | PreferenceSetId, VersionNumber unique                    |
| PreferenceCriterion          | PreferenceSetId, PreferenceVersionId                     |
| PreferenceCriterion          | PreferenceVersionId, FieldCode                           |
| PreferenceCriterionOption    | CriterionId, OptionCode unique                           |
| PreferenceFieldDefinition    | FieldCode unique                                         |
| PreferenceFieldConfiguration | FieldDefinitionId, ScopeType, ScopeId                    |
| PreferenceChangeAudit        | PreferenceSetId, ChangedAt                               |

Additional constraints:

- Validate version number uniqueness.
- Validate criterion ownership and version association.
- Prevent duplicate option selections.
- Validate non-negative weights and priority values.
- Validate effective date ranges.
- Enforce one active primary preference set per Member under the chosen business rule.

## **11. Acceptance criteria and test scenarios**

| ID     | Scenario                                       | Expected result                                   |
| ------ | ---------------------------------------------- | ------------------------------------------------- |
| PR-001 | Member creates preference set                  | Set created as DRAFT                              |
| PR-002 | Member creates duplicate primary active set    | Conflict returned                                 |
| PR-003 | Member adds age range                          | Range saved after validation                      |
| PR-004 | Member enters minimum age greater than maximum | Validation error                                  |
| PR-005 | Member selects multiple cities                 | All valid locations saved                         |
| PR-006 | Member selects invalid lookup option           | Request rejected                                  |
| PR-007 | Member configures MUST_HAVE criterion          | Criterion saved with hard-filter mode             |
| PR-008 | Member configures PREFERRED criterion          | Criterion saved for scoring                       |
| PR-009 | Member configures EXCLUDED criterion           | Explicit exclusion saved                          |
| PR-010 | Member enters conflicting criteria             | Activation blocked                                |
| PR-011 | Member saves incomplete optional sections      | Draft saved                                       |
| PR-012 | Member activates valid preferences             | New version becomes active                        |
| PR-013 | Member edits published preferences             | New draft/version created                         |
| PR-014 | Member pauses preferences                      | Search and Matching stop using them               |
| PR-015 | Member restores historical preferences         | New draft created from old snapshot               |
| PR-016 | Matchmaker edits assigned member preferences   | Only authorized operations permitted              |
| PR-017 | Matchmaker requests exception                  | Member approval required                          |
| PR-018 | Member rejects exception                       | Candidate exception remains rejected              |
| PR-019 | Candidate has undisclosed income               | Configured unknown-data policy applied            |
| PR-020 | Tenant changes a preference field label        | Effective UI displays the new label               |
| PR-021 | Branch overrides a protected platform rule     | Configuration rejected                            |
| PR-022 | Tenant disables an optional criterion          | Field no longer available for new selections      |
| PR-023 | Existing preferences contain a disabled field  | Existing value retained and compatibility handled |
| PR-024 | Member changes a criterion                     | Version and audit history recorded                |
| PR-025 | Unauthorized user reads private preferences    | Access denied                                     |
| PR-026 | Tenant A accesses Tenant B preferences         | Access denied                                     |
| PR-027 | Two users edit the same version                | Concurrency conflict returned                     |
| PR-028 | Preference version is activated                | Search and Matching receive event                 |
| PR-029 | Member's set expires                           | Set is no longer used                             |
| PR-030 | Member selects NO_PREFERENCE                   | Valid explicit preference state saved             |

### **Additional edge cases**

Test:

- Candidate has incomplete Profile.
- Candidate's date of birth changes.
- Candidate's education lookup is retired.
- Candidate changes location.
- Member changes preferences while matching is running.
- Member pauses preferences while Search is processing.
- Matchmaker's delegation expires during an edit.
- Tenant configuration changes while a user has an open form.
- An old preference version references a retired lookup.
- Event publishing fails after the database commit.
- A retry delivers the same preference event more than once.

The expected behavior should be deterministic, version-aware and idempotent.

## **12. Jira implementation breakdown**

For your Jira project `SCRUM`, create the following stories under the Preferences module.

| Story ID | Summary                                                | Priority |
| -------- | ------------------------------------------------------ | -------- |
| PREF-01  | Design Preference domain model and aggregate           | P0       |
| PREF-02  | Implement PreferenceSet lifecycle                      | P0       |
| PREF-03  | Implement PreferenceVersion and history                | P1       |
| PREF-04  | Implement Basic Partner Criteria                       | P0       |
| PREF-05  | Implement Religion and Community Criteria              | P1       |
| PREF-06  | Implement Education Criteria                           | P1       |
| PREF-07  | Implement Career and Income Criteria                   | P1       |
| PREF-08  | Implement Location and Relocation Criteria             | P1       |
| PREF-09  | Implement Lifestyle Criteria                           | P1       |
| PREF-10  | Implement Family Criteria                              | P2       |
| PREF-11  | Implement Horoscope Criteria                           | P2       |
| PREF-12  | Implement Custom Preference Criteria                   | P2       |
| PREF-13  | Implement Matching Modes and Operators                 | P0       |
| PREF-14  | Implement Preference Validation and Conflict Detection | P0       |
| PREF-15  | Implement Preference Completion Engine                 | P1       |
| PREF-16  | Implement Preference Activation and Expiry             | P0       |
| PREF-17  | Implement Preference Field Configuration               | P1       |
| PREF-18  | Implement Tenant and Branch Overrides                  | P1       |
| PREF-19  | Implement Preference Templates                         | P2       |
| PREF-20  | Implement Preference Audit and Version Restore         | P1       |
| PREF-21  | Integrate Preferences with Search                      | P0       |
| PREF-22  | Integrate Preferences with Matching                    | P0       |
| PREF-23  | Implement Matchmaker Preference Management             | P1       |
| PREF-24  | Implement Member Preference Wizard                     | P0       |
| PREF-25  | Implement Preference Administration UI                 | P2       |
| PREF-26  | Implement Preference Security and Authorization        | P0       |
| PREF-27  | Implement Preference Integration and Regression Tests  | P0       |

### **Suggested implementation tasks**

For example, `PREF-04 — Implement Basic Partner Criteria`:

1. Define age and height criterion models.
2. Define marital-status criterion model.
3. Implement supported operators.
4. Implement range validation.
5. Implement criterion persistence.
6. Implement criterion APIs.
7. Implement React forms.
8. Implement server-side validation.
9. Implement unit tests.
10. Implement integration tests.

Use Fibonacci story points: 1, 2, 3, 5, 8, 13. Split stories exceeding 13 points.

## **13. Definition of Done**

- Domain entities and relationships implemented.
- Database schema and migrations completed.
- Preference lifecycle implemented.
- All standard criteria supported.
- Matching modes and operators validated.
- Range and lookup validation implemented.
- Draft and published versions supported.
- Preference completion calculated by backend.
- Tenant and branch configuration implemented.
- Field-level permissions implemented.
- Matchmaker delegation enforced.
- Audit history implemented.
- Search integration completed.
- Matching integration completed.
- React preference wizard completed.
- Admin configuration UI completed.
- Unit and integration tests passed.
- Tenant isolation and security tests passed.
- API documentation completed.

## **14. Important architecture decisions to finalize**

These decisions affect Search, Matching and Matchmaker, so I recommend finalizing them before implementation.

## **Preferences architecture decisions**

Recommended defaults are preselected. You can change them before submitting.

**1. How many active preference sets can a member have?**

One active preference set per member (recommended)

Multiple active preference sets

One per matrimonial profile

**2. Should every preference have a Must-have / Preferred / Acceptable / Excluded mode?**

Yes, configurable per field (recommended)

Only Must-have and Preferred

Modes controlled only by the platform

**3. Can a matchmaker relax a member's preference?**

Only through a candidate-specific request and member approval (recommended)

Yes, with audit history

Never

**4. How should missing candidate information be treated?**

Configurable per criterion (recommended)

Always fail Must-have criteria

Always ignore missing values

**5. Who controls preference field configuration?**

Platform → Tenant → Branch (recommended)

Platform and Tenant only

Platform only

**6. Should members be able to choose custom criteria?**

Only platform/tenant-approved custom fields (recommended)

Any text field

No custom criteria

**7. Should horoscope preferences be enabled by default?**

Optional and disabled by default (recommended)

Enabled for every member

Required for selected tenants

**8. When should a new preference version become active?**

Only after explicit member/delegate activation (recommended)

Automatically after every save

After matchmaker approval

Submit decisions

## **15. How the four bricks connect**

This is the key separation to preserve as you continue building the system.


- **Profile:** Who is this person?
- **Preferences:** What kind of partner are they looking for?
- **Search:** Which candidates satisfy the selected search conditions?
- **Matching:** How compatible are these candidates with the member's criteria?

My architectural recommendation is to keep these four responsibilities separate. This will let you change the matching algorithm, add new preference fields, support assisted matchmaking and introduce premium matching features without redesigning your core Profile data.

Next module: `05.Search` — it should consume Profile and Preferences without owning or duplicating either one's data.
