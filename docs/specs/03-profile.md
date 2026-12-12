# 03. Profile

Source: the detailed requirements document supplied by the product owner on 05 December 2026. Where it differs from CLAUDE.md (.NET 8, PostgreSQL, `/api/v1`, React web), CLAUDE.md wins; see [00-platform-baseline.md](00-platform-baseline.md) for the project adaptations.

# **Brick 03 — Profile: Detailed Functional & Technical Requirements**

**Module:** `03.Profile`\
**Purpose:** To manage a member's complete matrimonial profile, including personal details, family background, education, career, lifestyle, religion/community, location, horoscope, photographs, documents, profile visibility and completeness.

The Profile brick is one of the most important parts of the platform. It supplies the data used by Search, Matching, Interest, Shortlist, Verification, Matchmaker and CRM.

The requirements below are designed for your **.NET 8 Web API + EF Core + React TypeScript + React Query + PostgreSQL** architecture, using a modular monolith initially.

## **1. Define the boundary of Profile**

First, maintain a strict distinction between Identity, Member and Profile.

| Brick            | Responsibility                               | Example                                              |
| ---------------- | -------------------------------------------- | ---------------------------------------------------- |
| Identity         | Authentication and login                     | Email, login phone, password, MFA                    |
| Member           | Membership and operational ownership         | Member number, status, tenant, branch, manager       |
| Profile          | Matrimonial information                      | Date of birth, height, education, family, occupation |
| Preferences      | Desired partner criteria                     | Preferred age, height, education, location           |
| Verification     | Evidence and verification decisions          | Verified education, phone, identity document         |
| Privacy & Safety | Consent, data protection and safety controls | Who can view photos or contact details               |

**Core relationship:**

- One Member has one current Profile.
- A Profile belongs to exactly one Member.
- A Profile may have multiple historical versions.
- A Profile contains multiple sections and collections of profile information.
- Profile must not store passwords, login credentials, payment details or membership lifecycle data.

Recommended design: keep a stable `Profile` record and store changes through versioned profile snapshots. This avoids changing the profile's identity every time a member edits their biodata.

## **2. Profile scope and functional sections**

## **Profile structure**

**Profile Core**

Profile identity, owner, status, completion, publication and current version.

01

**Personal**

Basic biodata

02

**Family**

Family background

03

**Education**

Qualifications

04

**Career**

Work and income

05

**Religion**

Community details

06

**Lifestyle**

Habits and interests

07

**Location**

Residence and origin

08

**Horoscope**

Birth and astrology

09

**Media**

Photos and documents

10

**Visibility**

Publishing and privacy

**Profile Quality**

Completion, validation, missing information, review status and profile quality indicators.

The ten sections should be independently editable, validated and configurable. A member should be able to save a draft without completing every section.

## **3. Entity model and relationships**

### **3.1 Core design decision**

Use a **stable Profile aggregate** with structured section entities and versioned snapshots.

Do not put every profile property into one large `Members` or `Profiles` table. Also, do not put all information into a single JSON column: that makes validation, filtering, reporting, relational integrity and search indexing harder.

Use relational columns and child tables for standard fields. Reserve JSON for genuinely tenant-defined custom attributes.

### **3.2 Entities**

#### **A. Profile core**

**1.&#x20;**`Profile`**&#x20;— aggregate root**

| Property             | Type              | Required | Rule                                                  |
| -------------------- | ----------------- | -------- | ----------------------------------------------------- |
| Id                   | UUID              | Yes      | Primary key                                           |
| MemberId             | UUID              | Yes      | FK to Member; unique                                  |
| ProfileNumber        | varchar(30)       | Yes      | System-generated; unique                              |
| ProfileFor           | enum              | Yes      | SELF, SON, DAUGHTER, BROTHER, SISTER, RELATIVE, OTHER |
| ManagedByType        | enum              | Yes      | MEMBER, FAMILY, MATCHMAKER, ADMIN                     |
| ProfileStatus        | enum              | Yes      | DRAFT, IN_REVIEW, PUBLISHED, UNPUBLISHED, ARCHIVED    |
| CurrentVersionId     | UUID              | No       | FK to current ProfileVersion                          |
| CompletionPercentage | smallint          | Yes      | 0–100; system-calculated                              |
| QualityScore         | decimal(5,2)      | No       | System-calculated; separate from completion           |
| PublishedAt          | timestamptz       | No       | Set on publication                                    |
| LastReviewedAt       | timestamptz       | No       | Set after review                                      |
| CreatedAt            | timestamptz       | Yes      | UTC                                                   |
| CreatedBy            | UUID              | Yes      | Actor identity                                        |
| UpdatedAt            | timestamptz       | Yes      | UTC                                                   |
| UpdatedBy            | UUID              | Yes      | Actor identity                                        |
| RowVersion           | concurrency token | Yes      | Prevent lost updates                                  |
| IsDeleted            | boolean           | Yes      | Soft-delete marker                                    |

Constraints:

- `MemberId` must be unique if the product allows only one active matrimonial profile per member.
- A member cannot publish a profile without satisfying the configured publication rules.
- `CompletionPercentage` and `QualityScore` must not be accepted as trusted client input.
- `CurrentVersionId` must point to a version belonging to the same Profile.

**2.&#x20;**`ProfileVersion`**&#x20;— version history**

| Property           | Type         | Rule                                                      |
| ------------------ | ------------ | --------------------------------------------------------- |
| Id                 | UUID         | PK                                                        |
| ProfileId          | UUID         | FK                                                        |
| VersionNumber      | integer      | Unique within Profile                                     |
| ChangeType         | enum         | CREATED, MEMBER_EDIT, MATCHMAKER_EDIT, ADMIN_EDIT, IMPORT |
| ChangeSummary      | varchar(500) | Optional                                                  |
| Snapshot           | jsonb        | Immutable version snapshot                                |
| ChangedBy          | UUID         | Actor                                                     |
| ChangedAt          | timestamptz  | UTC                                                       |
| IsPublishedVersion | boolean      | Indicates the version currently published                 |

Rules:

- Every accepted profile update creates a version.
- A draft edit must not overwrite an already published snapshot.
- Only authorized roles may restore a previous version.
- Restoring a version creates a new version; it does not delete intervening history.
- Snapshot data must respect data retention and deletion policies.

#### **B. Personal information**

**3.&#x20;**`ProfilePersonalDetails`

One-to-one with Profile.

| Property           | Type          | Validation / rule                       |
| ------------------ | ------------- | --------------------------------------- |
| ProfileId          | UUID          | PK and FK                               |
| FirstName          | varchar(100)  | Required before publication             |
| MiddleName         | varchar(100)  | Optional                                |
| LastName           | varchar(100)  | Required before publication             |
| DisplayName        | varchar(150)  | Optional; controlled display name       |
| Gender             | lookup/enum   | Required according to product policy    |
| DateOfBirth        | date          | Must be a valid past date               |
| HeightCm           | smallint      | Configurable allowed range              |
| MaritalStatusId    | UUID          | FK to lookup                            |
| NumberOfChildren   | smallint      | Non-negative; conditional               |
| ChildrenLivingWith | enum          | Conditional on children                 |
| PhysicalStatus     | lookup        | Optional; sensitive visibility controls |
| AboutMe            | varchar(3000) | Configurable maximum                    |
| ProfileHeadline    | varchar(160)  | Optional                                |
| MotherTongueId     | UUID          | FK to lookup                            |
| CreatedAt          | timestamptz   | UTC                                     |
| UpdatedAt          | timestamptz   | UTC                                     |

Important rules:

- Calculate age from DateOfBirth; never store age as the authoritative value.
- Use the configured timezone/date policy when displaying age, but store date of birth as a date, not a timestamp.
- Do not allow arbitrary gender or marital-status values from the browser.
- If marital status is `DIVORCED`, `WIDOWED` or `SEPARATED`, additional fields may become applicable based on business policy.
- Number of children and child-related details must be conditionally validated.
- Never expose DateOfBirth by default to other members; expose age or age range according to privacy configuration.

#### **C. Family information**

**4.&#x20;**`ProfileFamilyDetails`

One-to-one with Profile.

| Property                  | Type          | Rule                        |
| ------------------------- | ------------- | --------------------------- |
| ProfileId                 | UUID          | PK/FK                       |
| FamilyTypeId              | UUID          | Lookup                      |
| FamilyStatusId            | UUID          | Lookup                      |
| FamilyValuesId            | UUID          | Lookup                      |
| FatherOccupationId        | UUID          | Optional lookup             |
| MotherOccupationId        | UUID          | Optional lookup             |
| BrothersCount             | smallint      | Non-negative                |
| SistersCount              | smallint      | Non-negative                |
| MarriedBrothersCount      | smallint      | Cannot exceed BrothersCount |
| MarriedSistersCount       | smallint      | Cannot exceed SistersCount  |
| FamilyAnnualIncomeRangeId | UUID          | Optional lookup             |
| FamilyDescription         | varchar(2000) | Optional                    |
| NativePlaceId             | UUID          | Optional location reference |

**5.&#x20;**`ProfileFamilyMember`

One-to-many from ProfileFamilyDetails.

| Property         | Type         | Rule                                             |
| ---------------- | ------------ | ------------------------------------------------ |
| Id               | UUID         | PK                                               |
| ProfileId        | UUID         | FK                                               |
| RelationshipType | enum         | FATHER, MOTHER, BROTHER, SISTER, GUARDIAN, OTHER |
| Name             | varchar(150) | Optional                                         |
| OccupationId     | UUID         | Optional                                         |
| EducationId      | UUID         | Optional                                         |
| MaritalStatusId  | UUID         | Optional                                         |
| IsDeceased       | boolean      | Default false                                    |
| DisplayOrder     | smallint     | UI ordering                                      |
| VisibilityLevel  | enum         | PUBLIC, MATCHES, MATCHMAKER_ONLY, PRIVATE        |

Do not require a family member's name just because a family relationship exists. A user may provide only counts or general background.

#### **D. Education**

**6.&#x20;**`ProfileEducation`

One-to-many from Profile.

| Property            | Type         | Rule                              |
| ------------------- | ------------ | --------------------------------- |
| Id                  | UUID         | PK                                |
| ProfileId           | UUID         | FK                                |
| EducationLevelId    | UUID         | Lookup                            |
| Qualification       | varchar(150) | Optional                          |
| SpecializationId    | UUID         | Optional                          |
| InstitutionName     | varchar(200) | Optional                          |
| UniversityName      | varchar(200) | Optional                          |
| CountryId           | UUID         | Optional                          |
| CompletionYear      | smallint     | Valid year range                  |
| IsCurrentlyStudying | boolean      | Default false                     |
| DisplayOrder        | smallint     | Ordering                          |
| IsPrimary           | boolean      | Only one primary education record |

Rules:

- Allow multiple education records.
- Allow one primary education record.
- Do not treat a member-entered qualification as verified.
- Verification status belongs to the Verification brick and should be referenced, not independently managed here.

#### **E. Career and income**

**7.&#x20;**`ProfileCareer`

One-to-many from Profile.

| Property           | Type         | Rule                    |
| ------------------ | ------------ | ----------------------- |
| Id                 | UUID         | PK                      |
| ProfileId          | UUID         | FK                      |
| EmploymentTypeId   | UUID         | Lookup                  |
| OccupationId       | UUID         | Lookup                  |
| IndustryId         | UUID         | Optional lookup         |
| JobTitle           | varchar(150) | Optional                |
| EmployerName       | varchar(200) | Optional; sensitive     |
| WorkLocationId     | UUID         | Optional                |
| WorkCountryId      | UUID         | Optional                |
| IsCurrentlyWorking | boolean      | Default true            |
| IsPrimary          | boolean      | Only one primary record |
| DisplayOrder       | smallint     | Ordering                |

**8.&#x20;**`ProfileIncome`

One-to-one with Profile, unless you explicitly require multiple income sources.

| Property      | Type          | Rule                                        |
| ------------- | ------------- | ------------------------------------------- |
| ProfileId     | UUID          | PK/FK                                       |
| IncomeType    | enum          | ANNUAL, MONTHLY, RANGE_ONLY, NOT_DISCLOSED  |
| CurrencyCode  | char(3)       | ISO currency code                           |
| MinimumAmount | numeric(14,2) | Non-negative                                |
| MaximumAmount | numeric(14,2) | Must be >= minimum                          |
| IncomeRangeId | UUID          | Optional lookup                             |
| IsVisible     | boolean       | Default controlled by privacy configuration |

Important:

- Do not force exact income disclosure.
- Support ranges and `NOT_DISCLOSED`.
- Never expose employer name or exact income without the applicable visibility permission.
- Store currency explicitly. Do not assume all members use INR.

#### **F. Religion and community**

**9.&#x20;**`ProfileReligionDetails`

One-to-one with Profile.

| Property          | Type         | Rule                             |
| ----------------- | ------------ | -------------------------------- |
| ProfileId         | UUID         | PK/FK                            |
| ReligionId        | UUID         | Configurable lookup              |
| CommunityId       | UUID         | Optional; dependent on religion  |
| SubCommunityId    | UUID         | Optional; dependent on community |
| CasteId           | UUID         | Optional; tenant/product policy  |
| SubCaste          | varchar(100) | Optional if enabled              |
| Gotra             | varchar(100) | Optional                         |
| ReligiousBelief   | lookup       | Optional                         |
| ReligiousPractice | lookup       | Optional                         |

These are sensitive personal attributes. Make collection optional where possible, explicitly control who can see them, and do not expose them through public APIs by default.

#### **G. Lifestyle**

**10.&#x20;**`ProfileLifestyleDetails`

One-to-one with Profile.

| Property              | Type          | Rule                     |
| --------------------- | ------------- | ------------------------ |
| ProfileId             | UUID          | PK/FK                    |
| DietId                | UUID          | Lookup                   |
| SmokingId             | UUID          | Lookup                   |
| DrinkingId            | UUID          | Lookup                   |
| FitnessLevelId        | UUID          | Optional lookup          |
| HobbiesDescription    | varchar(1000) | Optional                 |
| InterestsDescription  | varchar(1000) | Optional                 |
| LanguagesKnown        | relation      | Multiple language values |
| OtherLifestyleDetails | varchar(1000) | Optional                 |

For multi-valued fields such as languages, hobbies and interests, use child entities or controlled lookup associations rather than comma-separated strings.

#### **H. Location**

**11.&#x20;**`ProfileLocation`

One-to-many from Profile.

| Property        | Type        | Rule                         |
| --------------- | ----------- | ---------------------------- |
| Id              | UUID        | PK                           |
| ProfileId       | UUID        | FK                           |
| LocationType    | enum        | CURRENT, NATIVE, BIRTH, WORK |
| CountryId       | UUID        | FK                           |
| StateId         | UUID        | FK                           |
| CityId          | UUID        | FK                           |
| PostalCode      | varchar(20) | Optional                     |
| IsPrimary       | boolean     | One primary current location |
| VisibilityLevel | enum        | Privacy-controlled           |

Never expose a precise residential address to other members. Use city, region or configured location granularity.

#### **I. Horoscope**

**12.&#x20;**`ProfileHoroscope`

One-to-one with Profile.

| Property             | Type          | Rule                                                                            |
| -------------------- | ------------- | ------------------------------------------------------------------------------- |
| ProfileId            | UUID          | PK/FK                                                                           |
| IsHoroscopeAvailable | boolean       | Default false                                                                   |
| BirthDate            | date          | Optional; may differ from entered personal date only with authorized correction |
| BirthTime            | time          | Optional                                                                        |
| BirthTimeAccuracy    | enum          | EXACT, APPROXIMATE, UNKNOWN                                                     |
| BirthPlaceId         | UUID          | Optional                                                                        |
| RashiId              | UUID          | Optional lookup                                                                 |
| NakshatraId          | UUID          | Optional lookup                                                                 |
| Pada                 | smallint      | Valid range defined by astrology rules                                          |
| ManglikStatus        | enum          | YES, NO, PARTIAL, UNKNOWN                                                       |
| HoroscopeNotes       | varchar(1000) | Optional                                                                        |
| HoroscopeDocumentId  | UUID          | Optional media reference                                                        |

Rules:

- Birth time and birth place are optional.
- Do not calculate horoscope attributes from incomplete or approximate birth details without clearly indicating uncertainty.
- Astrology calculations should be handled by a dedicated domain service or integration, not embedded in UI code.
- Store calculation engine/version and input accuracy if generated results are persisted.
- Horoscope visibility must be independently configurable.

#### **J. Media and documents**

**13.&#x20;**`ProfileMedia`

One-to-many from Profile.

| Property        | Type         | Rule                                                   |
| --------------- | ------------ | ------------------------------------------------------ |
| Id              | UUID         | PK                                                     |
| ProfileId       | UUID         | FK                                                     |
| MediaAssetId    | UUID         | Reference to media/file storage                        |
| MediaType       | enum         | PROFILE_PHOTO, GALLERY_PHOTO, HOROSCOPE                |
| IsPrimary       | boolean      | One primary photo                                      |
| DisplayOrder    | smallint     | Ordering                                               |
| ApprovalStatus  | enum         | PENDING, APPROVED, REJECTED                            |
| VisibilityLevel | enum         | PUBLIC, REGISTERED, MATCHES, APPROVED_REQUEST, PRIVATE |
| UploadedAt      | timestamptz  | UTC                                                    |
| ReviewedAt      | timestamptz  | Optional                                               |
| ReviewedBy      | UUID         | Optional                                               |
| RejectionReason | varchar(500) | Optional                                               |

**14.&#x20;**`ProfileDocument`

| Property        | Type         | Rule                                    |
| --------------- | ------------ | --------------------------------------- |
| Id              | UUID         | PK                                      |
| ProfileId       | UUID         | FK                                      |
| MediaAssetId    | UUID         | File reference                          |
| DocumentType    | enum         | EDUCATION, EMPLOYMENT, HOROSCOPE, OTHER |
| ApprovalStatus  | enum         | PENDING, APPROVED, REJECTED             |
| UploadedAt      | timestamptz  | UTC                                     |
| ReviewedAt      | timestamptz  | Optional                                |
| ReviewedBy      | UUID         | Optional                                |
| RejectionReason | varchar(500) | Optional                                |

Documents must be private by default. A document uploaded as evidence must not automatically become visible as a profile attachment.

#### **K. Configuration and custom properties**

**15.&#x20;**`ProfileFieldDefinition`

Defines the supported field catalog.

| Property            | Type         | Purpose                                                            |
| ------------------- | ------------ | ------------------------------------------------------------------ |
| Id                  | UUID         | PK                                                                 |
| FieldCode           | varchar(100) | Stable system identifier                                           |
| SectionCode         | varchar(50)  | PERSONAL, FAMILY, etc.                                             |
| DataType            | enum         | STRING, INTEGER, DECIMAL, DATE, BOOLEAN, LOOKUP, MULTI_LOOKUP      |
| ControlType         | enum         | TEXT, TEXTAREA, SELECT, MULTISELECT, DATE, NUMBER, RADIO, CHECKBOX |
| IsSystemField       | boolean      | Protected field                                                    |
| IsSearchable        | boolean      | Search integration                                                 |
| IsSensitive         | boolean      | Privacy classification                                             |
| IsCustomField       | boolean      | Tenant-defined field                                               |
| IsActive            | boolean      | Field availability                                                 |
| DefaultDisplayOrder | integer      | Default ordering                                                   |

**16.&#x20;**`ProfileFieldConfiguration`

Defines effective configuration at a scope.

| Property          | Type          | Purpose                                    |
| ----------------- | ------------- | ------------------------------------------ |
| Id                | UUID          | PK                                         |
| FieldDefinitionId | UUID          | FK                                         |
| ScopeType         | enum          | PLATFORM, TENANT, BRANCH                   |
| ScopeId           | UUID?         | Null for platform                          |
| Label             | varchar(150)  | Display label                              |
| Description       | varchar(500)  | Help text                                  |
| Placeholder       | varchar(150)  | Input hint                                 |
| IsVisible         | boolean       | Display control                            |
| IsEditable        | boolean       | Edit control                               |
| IsRequired        | boolean       | Required rule                              |
| IsSearchable      | boolean       | Search setting; subject to platform policy |
| IsFilterable      | boolean       | Filter setting                             |
| IsPubliclyVisible | boolean       | Public profile display                     |
| MinLength         | integer?      | String validation                          |
| MaxLength         | integer?      | String validation                          |
| MinValue          | numeric?      | Numeric validation                         |
| MaxValue          | numeric?      | Numeric validation                         |
| RegexPattern      | varchar(500)? | Server-validated pattern                   |
| OptionsSource     | varchar(200)? | Lookup source                              |
| DisplayOrder      | integer       | Ordering                                   |
| EffectiveFrom     | timestamptz   | Configuration start                        |
| EffectiveTo       | timestamptz?  | Optional end                               |
| IsActive          | boolean       | Configuration state                        |

**17.&#x20;**`ProfileCustomFieldValue`

For tenant-defined fields only.

| Property          | Type        | Rule                               |
| ----------------- | ----------- | ---------------------------------- |
| Id                | UUID        | PK                                 |
| ProfileId         | UUID        | FK                                 |
| FieldDefinitionId | UUID        | FK                                 |
| ValueJson         | jsonb       | Validated against field definition |
| CreatedAt         | timestamptz | UTC                                |
| UpdatedAt         | timestamptz | UTC                                |

Unique constraint: `(ProfileId, FieldDefinitionId)`.

Do not use custom fields to replace standard profile properties such as date of birth, gender, marital status or primary location. Standard fields must retain typed storage and domain validation.

### **3.3 Relationship diagram**


This diagram shows logical relationships. In implementation, keep section entities within the Profile module's ownership and expose other modules through application contracts rather than allowing them to update Profile tables directly.

Pasted text.txt

## **4. Business logic and rules**

### **4.1 Profile creation**

Supported creation scenarios:

1. Member creates their own profile.
2. Parent or guardian creates a profile for a family member.
3. Bureau staff creates a profile during assisted registration.
4. Matchmaker creates or edits a profile when explicitly authorized.

Rules:

- A Member must exist before a Profile is created.
- The caller must have permission to create a profile for that Member.
- A profile cannot be created twice for the same Member under the single-current-profile model.
- Initial status is `DRAFT`.
- The system creates required default section records or creates them lazily; choose one consistent strategy.
- The system creates an initial ProfileVersion.
- Profile creation emits `ProfileCreated` after the database transaction commits.

### **4.2 Profile update**

Every update must:

1. Authenticate the actor.
2. Resolve Member ownership and tenant context.
3. Check field-level permissions.
4. Load the effective field configuration.
5. Validate the submitted values on the server.
6. Check optimistic concurrency.
7. Persist the changed section.
8. Recalculate completion and quality.
9. Create a version/history record.
10. Publish an outbox event.

Rules:

- Do not allow an API client to update protected fields such as `ProfileId`, `MemberId`, calculated completion or approval state.
- Reject fields that are not editable under the effective configuration.
- Partial section updates must not overwrite unrelated sections.
- Use a `RowVersion` or ETag to detect concurrent changes.
- Record who changed the field and through which channel.

### **4.3 Profile lifecycle**

| Status      | Meaning                              | Editable?               | Visible in member search?  |
| ----------- | ------------------------------------ | ----------------------- | -------------------------- |
| DRAFT       | Profile being created                | Yes                     | No                         |
| IN_REVIEW   | Submitted for review                 | Policy-based            | No                         |
| PUBLISHED   | Approved/eligible for discovery      | Policy-based            | Yes, subject to visibility |
| UNPUBLISHED | Hidden by member or authorized staff | Yes                     | No                         |
| ARCHIVED    | Retained but no longer active        | No, except restore flow | No                         |

Additional rules:

- A draft may be saved at any time.
- Submission for review requires configured mandatory fields.
- Publishing requires all hard publication checks to pass.
- A member may unpublish their profile subject to platform policy.
- An admin may unpublish a profile for safety, moderation or policy reasons.
- A profile with rejected media may remain published if the media is not mandatory; the primary photo rule is configurable.
- A profile must not become searchable merely because its Member is active.

### **4.4 Completion calculation**

Do not calculate completion as a simple count of filled fields.

Use a weighted section model.

Example default weights:

| Section                | Weight   |
| ---------------------- | -------- |
| Personal               | 20%      |
| Family                 | 10%      |
| Education              | 10%      |
| Career and income      | 15%      |
| Religion and community | 10%      |
| Lifestyle              | 10%      |
| Location               | 10%      |
| Horoscope              | 5%       |
| Photos                 | 10%      |
| **Total**              | **100%** |

Formula:

\\[ Completion = \sum\_{i=1}^{n} (SectionWeight_i \times SectionCompletion_i) \\]

Each section completion is based on configured fields and their requiredness/weight.

Important:

- Optional fields must not lower completion simply because they are empty.
- A required field is complete only if it passes validation.
- A photo rejected by moderation must not count as an approved photo.
- Completion is informational; publication eligibility is a separate rule engine.
- Tenant-specific completion weights must not weaken platform-required safety checks.

### **4.5 Profile quality score**

Keep quality score separate from completion.

Possible quality inputs:

- Mandatory fields are valid.
- No contradictory values.
- Profile photo approved.
- Education and career information is internally consistent.
- Duplicate or suspicious content flags.
- Verification signals from the Verification brick.

Do not use sensitive attributes to score a member's worth or rank their desirability. Quality is about data completeness, validity and trust signals, not the person's value.

### **4.6 Duplicate and conflicting information**

- Detect possible duplicate profiles using controlled matching signals.
- Do not auto-merge profiles based on names or similar biodata.
- If the same Member has an existing Profile, return a conflict and direct the caller to update it.
- If date of birth, gender or other high-impact fields change after publication, require additional review based on policy.
- Maintain old values in version history.
- Send changes to Search and Matching for re-indexing/recalculation.

### **4.7 Cross-brick ownership**

| Event / requirement             | Profile responsibility                 | Other brick responsibility              |
| ------------------------------- | -------------------------------------- | --------------------------------------- |
| Member becomes inactive         | Apply configured visibility rule       | Member owns lifecycle                   |
| Phone/email verified            | Display verification status if needed  | Identity/Verification owns verification |
| Document verified               | Reference verification result          | Verification owns decision              |
| User changes visibility         | Enforce profile read projection        | Privacy & Safety owns policy/consent    |
| Member changes partner criteria | No responsibility                      | Preferences owns criteria               |
| Profile published               | Emit event and expose eligible profile | Search owns index                       |
| New profile information         | Emit change event                      | Matching recalculates matches           |
| User sends interest             | No responsibility                      | Interest owns workflow                  |

### **4.8 Domain events**

At minimum:

- `ProfileCreated`
- `ProfileSectionUpdated`
- `ProfileUpdated`
- `ProfileSubmittedForReview`
- `ProfileApproved`
- `ProfileRejected`
- `ProfilePublished`
- `ProfileUnpublished`
- `ProfileArchived`
- `ProfileRestored`
- `ProfilePhotoUploaded`
- `ProfilePhotoApproved`
- `ProfilePhotoRejected`
- `ProfileCompletionChanged`
- `ProfileVisibilityChanged`

Events should contain identifiers, changed section codes, version numbers and correlation IDs—not unnecessary personal data. Use a transactional outbox to ensure reliable delivery.

## **5. Frontend requirements — React + TypeScript**

The frontend should be section-based, configuration-driven and reusable across Member, Matchmaker and Admin portals.

### **5.1 Recommended frontend folder structure**

```
03.Profile/
├── api/
│   ├── profile.api.ts
│   ├── profile-media.api.ts
│   ├── profile-config.api.ts
│   └── profile-version.api.ts
│
├── components/
│   ├── ProfileHeader/
│   ├── ProfileCompletion/
│   ├── ProfileSectionCard/
│   ├── ProfileFieldRenderer/
│   ├── ProfileVisibilityBadge/
│   ├── ProfileStatusBadge/
│   ├── ProfilePhotoGallery/
│   ├── ProfileTimeline/
│   └── ProfilePreview/
│
├── pages/
│   ├── MyProfile/
│   │   ├── ProfileOverview/
│   │   ├── PersonalDetails/
│   │   ├── FamilyDetails/
│   │   ├── EducationDetails/
│   │   ├── CareerDetails/
│   │   ├── ReligionCommunity/
│   │   ├── LifestyleDetails/
│   │   ├── LocationDetails/
│   │   ├── HoroscopeDetails/
│   │   ├── PhotosDocuments/
│   │   ├── ProfilePreview/
│   │   └── ProfileSettings/
│   │
│   ├── ProfileManagement/
│   │   ├── ProfileList/
│   │   ├── ProfileDetails/
│   │   ├── ProfileReview/
│   │   ├── ProfileApproval/
│   │   └── ProfileHistory/
│   │
│   └── ProfileConfiguration/
│       ├── FieldDefinitions/
│       ├── FieldConfiguration/
│       ├── SectionConfiguration/
│       ├── CompletionConfiguration/
│       └── ProfileRules/
│
├── hooks/
│   ├── useProfile.ts
│   ├── useProfileSection.ts
│   ├── useProfileConfiguration.ts
│   ├── useProfileCompletion.ts
│   └── useProfilePermissions.ts
│
├── schemas/
│   ├── personal.schema.ts
│   ├── family.schema.ts
│   ├── education.schema.ts
│   └── career.schema.ts
│
├── types/
│   ├── profile.types.ts
│   ├── profile-config.types.ts
│   └── profile-section.types.ts
│
└── utils/
    ├── profile-field-renderer.ts
    ├── profile-validation.ts
    └── profile-completion.ts
```

### **5.2 Member-facing screens**

| Screen               | Required functionality                                   |
| -------------------- | -------------------------------------------------------- |
| Profile Overview     | Completion, status, missing sections, preview            |
| Personal Details     | Basic biodata, date of birth, marital status             |
| Family Details       | Family background and family members                     |
| Education            | Add, edit, remove, reorder qualifications                |
| Career               | Employment, occupation, employer, work location          |
| Income               | Income range, currency, disclosure setting               |
| Religion & Community | Religion, community, sub-community and related fields    |
| Lifestyle            | Diet, habits, languages, hobbies                         |
| Location             | Current location, native place                           |
| Horoscope            | Birth details, astrology attributes, document            |
| Photos               | Upload, reorder, set primary, remove, visibility         |
| Documents            | Upload and view private supporting documents             |
| Preview              | See the profile as another permitted viewer would see it |
| Profile Settings     | Publish, unpublish, archive, visibility preferences      |

### **5.3 Profile Overview screen**

**Required page components**

**My Matrimonial Profile**

Draft

**Profile information**

Profile number · system generated

Last updated · date and time

**Profile completion**

## **72%**

Example preview only — actual percentage is calculated by the backend.

**Profile sections**

Personal details

Complete

Family details

Complete

Education

Incomplete

Career and income

Incomplete

Religion and community

Complete

Photos

Incomplete

Preview profile

The overview should show:

- Completion percentage.
- Section-wise completion.
- Fields requiring attention.
- Profile status and review status.
- Last saved time.
- Preview action.
- Publish/unpublish action when authorized.

### **5.4 Section editing behavior**

Each section should support:

- Edit mode and read-only mode.
- Save and Cancel.
- Autosave only if explicitly enabled; otherwise use clear Save actions.
- Unsaved-change warning when navigating away.
- Server validation errors displayed beside the corresponding field.
- Field visibility and editability based on effective configuration.
- Conditional fields based on other field values.
- Multi-value add/remove/reorder functionality.
- Responsive mobile layout.
- Keyboard navigation and accessible labels.

For example, when the member selects `DIVORCED` as marital status, the UI may reveal additional fields such as marriage duration or children information if those fields are enabled by configuration. The backend must apply the same conditional rules.

### **5.5 Media upload requirements**

Photos:

- Multiple photo upload.
- Supported file types configured by platform.
- Maximum file size configured by platform.
- Server-side MIME and file signature validation.
- Image malware scanning where supported.
- Image resizing and thumbnail generation.
- EXIF metadata removal, especially GPS coordinates.
- Primary photo selection.
- Drag-and-drop ordering.
- Moderation status display.
- Private, signed access URLs.
- No direct permanent public storage URLs for private photos.

Documents:

- Separate document upload interface.
- Private by default.
- Allowed file types and size limits configurable.
- Malware scanning.
- Download access controlled by permissions.
- Document approval/rejection reason displayed to the uploader.

### **5.6 Matchmaker and admin screens**

**Matchmaker portal**

- Assigned member profile list.
- Profile preview with restricted fields.
- Edit profile only with delegated permission.
- Change tracking showing matchmaker edits.
- Missing-information checklist.
- Profile submission for review.
- No unrestricted access to private documents.

**Admin portal**

- Profile search and filters.
- Review queue.
- Approve/reject profile or media where authorized.
- View version history.
- View field-change audit.
- Configure field definitions and effective settings.
- View profile completion and validation errors.
- Unpublish profiles under authorized moderation workflow.

## **6. Property-level configuration — critical requirement**

This is a core requirement for a multi-tenant bureau platform. Different tenants may want different profile fields, labels, mandatory fields and display ordering.

However, configuration must not become arbitrary control over the database or security model.

### **6.1 Configuration hierarchy**

**Platform configuration**

Defines supported fields and security guardrails

**Tenant configuration**

Overrides permitted labels, visibility, requirements and order

**Branch configuration**

Applies branch-level overrides within tenant and platform rules

**Effective profile configuration**

Resolved configuration used by frontend and backend

### **6.2 Property-level configuration matrix**

| Configuration            | Example                                | Configurable?                  |
| ------------------------ | -------------------------------------- | ------------------------------ |
| Label                    | Height → Height (cm)                   | Yes                            |
| Description              | Explain the field                      | Yes                            |
| Placeholder              | Enter height                           | Yes                            |
| Visibility               | Show/hide field                        | Yes, within policy             |
| Editability              | Member can edit                        | Yes, within permissions        |
| Required                 | Required before publish                | Yes, within policy             |
| Display order            | Show height before weight              | Yes                            |
| Input type               | Dropdown, text, date                   | Only compatible types          |
| Minimum length           | 2 characters                           | Yes                            |
| Maximum length           | 100 characters                         | Yes                            |
| Minimum value            | 120 cm                                 | Yes, within allowed range      |
| Maximum value            | 220 cm                                 | Yes, within allowed range      |
| Lookup options           | Marital status options                 | Platform-managed lookup        |
| Conditional rule         | Show children fields when applicable   | Yes, from approved rule types  |
| Searchable               | Include in search filters              | Yes, subject to privacy        |
| Filterable               | Include in filter panel                | Yes, subject to privacy        |
| Public visibility        | Display to other members               | Yes, subject to privacy policy |
| Sensitive classification | Religion/community                     | Platform-controlled            |
| Database data type       | Change varchar to date                 | No                             |
| Primary key              | Change ProfileId                       | No                             |
| Foreign key              | Change MemberId relation               | No                             |
| System field code        | Change `DateOfBirth` to arbitrary code | No                             |
| Authorization rules      | Bypass privacy permissions             | No                             |

### **6.3 Example property configuration**

A tenant wants to make the height field mandatory and display it near the top of the Personal section.

```
{
  "fieldCode": "HEIGHT_CM",
  "scope": {
    "type": "TENANT",
    "id": "tenant-guid"
  },
  "label": "Height",
  "description": "Enter your height in centimetres",
  "placeholder": "Example: 175",
  "visible": true,
  "editable": true,
  "required": true,
  "displayOrder": 3,
  "controlType": "NUMBER",
  "minValue": 100,
  "maxValue": 230,
  "searchable": true,
  "filterable": true,
  "publiclyVisible": true
}
```

This is illustrative configuration. The backend must validate the actual field code, allowed range, tenant scope and platform guardrails.

### **6.4 Effective configuration resolution**

Use the following precedence:

1. Platform default.
2. Tenant override.
3. Branch override.

But precedence alone is not enough. Each setting must be checked against platform restrictions.

Example:

- Platform says religion is sensitive.
- Tenant may choose to hide the field.
- Tenant cannot make the field publicly visible if platform policy prohibits it.
- Branch cannot make a field editable if the tenant has disabled editing.
- A branch cannot turn a platform-protected field into a custom field.

Recommended backend service:

```
public interface IProfileConfigurationService
{
    Task<EffectiveProfileConfiguration> GetEffectiveConfigurationAsync(
        Guid? tenantId,
        Guid? branchId,
        CancellationToken cancellationToken);

    Task UpdateConfigurationAsync(
        UpdateProfileFieldConfigurationCommand command,
        CancellationToken cancellationToken);
}
```

### **6.5 Configuration validation**

Before saving a configuration:

- Field code must exist and be active.
- Control type must be compatible with data type.
- Required fields must have a valid storage and validation rule.
- Lookup fields must reference an allowed lookup source.
- Numeric minimum must not exceed maximum.
- String minimum length must not exceed maximum length.
- Regex must be safe and server-side validated.
- Conditional rules must reference valid field codes.
- Tenant and branch overrides must not weaken platform restrictions.
- Configuration changes must be audited and versioned.
- Existing profile data must not be silently deleted when a field is hidden or disabled.

### **6.6 Configuration management UI**

Admin should be able to:

- Select a section.
- Select a field.
- Change label and help text.
- Configure visibility, requiredness and order.
- Configure permitted validation ranges.
- Select lookup options.
- Configure approved conditional rules.
- Set search/filter participation.
- Preview the member form.
- Compare tenant settings with platform defaults.
- Reset an override.
- Publish a configuration version.

Configuration changes should have effective dates and an audit trail. A change to a mandatory field should not automatically invalidate all previously published profiles without an explicit migration/revalidation policy.

## **7. Backend API requirements**

Base route:

`/api/v1/profiles`

Use REST endpoints with DTOs separated from EF Core entities. Use FluentValidation or an equivalent validation layer.

### **7.1 Profile endpoints**

| Method | Endpoint                                    | Purpose                                     |
| ------ | ------------------------------------------- | ------------------------------------------- |
| POST   | `/`                                         | Create profile                              |
| GET    | `/{profileId}`                              | Get profile                                 |
| GET    | `/by-member/{memberId}`                     | Get member's profile                        |
| PUT    | `/{profileId}`                              | Update profile core                         |
| GET    | `/{profileId}/overview`                     | Get profile summary and completion          |
| GET    | `/{profileId}/preview`                      | Get privacy-filtered preview                |
| POST   | `/{profileId}/submit`                       | Submit for review                           |
| POST   | `/{profileId}/publish`                      | Publish profile                             |
| POST   | `/{profileId}/unpublish`                    | Unpublish profile                           |
| POST   | `/{profileId}/archive`                      | Archive profile                             |
| POST   | `/{profileId}/restore`                      | Restore archived profile                    |
| GET    | `/{profileId}/versions`                     | Get version history                         |
| POST   | `/{profileId}/versions/{versionId}/restore` | Restore historical content as a new version |

### **7.2 Section endpoints**

Use a consistent pattern for section-specific endpoints.

| Method | Endpoint                        | Purpose                   |
| ------ | ------------------------------- | ------------------------- |
| GET    | `/{id}/personal`                | Get personal details      |
| PUT    | `/{id}/personal`                | Update personal details   |
| GET    | `/{id}/family`                  | Get family details        |
| PUT    | `/{id}/family`                  | Update family details     |
| GET    | `/{id}/education`               | Get education             |
| POST   | `/{id}/education`               | Add education             |
| PUT    | `/{id}/education/{educationId}` | Update education          |
| DELETE | `/{id}/education/{educationId}` | Remove education          |
| GET    | `/{id}/career`                  | Get career                |
| POST   | `/{id}/career`                  | Add career                |
| PUT    | `/{id}/career/{careerId}`       | Update career             |
| DELETE | `/{id}/career/{careerId}`       | Remove career             |
| GET    | `/{id}/religion`                | Get religion/community    |
| PUT    | `/{id}/religion`                | Update religion/community |
| GET    | `/{id}/lifestyle`               | Get lifestyle             |
| PUT    | `/{id}/lifestyle`               | Update lifestyle          |
| GET    | `/{id}/locations`               | Get locations             |
| PUT    | `/{id}/locations`               | Update locations          |
| GET    | `/{id}/horoscope`               | Get horoscope             |
| PUT    | `/{id}/horoscope`               | Update horoscope          |

For family members, media and documents, provide separate collection endpoints with ownership checks.

### **7.3 Media endpoints**

| Method | Endpoint                        | Purpose                          |
| ------ | ------------------------------- | -------------------------------- |
| POST   | `/{id}/media/upload`            | Request or perform secure upload |
| GET    | `/{id}/media`                   | List permitted media             |
| PUT    | `/{id}/media/{mediaId}`         | Update media metadata            |
| POST   | `/{id}/media/{mediaId}/primary` | Set primary photo                |
| POST   | `/{id}/media/reorder`           | Reorder photos                   |
| DELETE | `/{id}/media/{mediaId}`         | Remove media                     |
| POST   | `/{id}/documents/upload`        | Upload private document          |
| GET    | `/{id}/documents`               | List authorized documents        |
| DELETE | `/{id}/documents/{documentId}`  | Remove document                  |

For large files, consider signed upload URLs with a completion callback. Do not expose storage credentials or permanent private-file URLs.

### **7.4 Configuration endpoints**

| Method | Endpoint                          | Purpose                           |
| ------ | --------------------------------- | --------------------------------- |
| GET    | `/configuration/effective`        | Get effective field configuration |
| GET    | `/configuration/sections`         | Get configured sections           |
| GET    | `/configuration/fields`           | Get field definitions             |
| PUT    | `/configuration/fields/{fieldId}` | Update permitted field settings   |
| POST   | `/configuration/fields`           | Create approved custom field      |
| GET    | `/configuration/versions`         | Configuration history             |
| POST   | `/configuration/publish`          | Publish configuration version     |
| POST   | `/configuration/reset/{fieldId}`  | Reset override                    |

### **7.5 API design requirements**

- Pagination for collection endpoints.
- Sorting and filtering only on approved fields.
- Consistent error response format.
- Validation errors must include field codes.
- Idempotency for upload-completion and publication requests where appropriate.
- ETag or row-version concurrency control.
- API must not return private fields just because the caller requested them.
- Use explicit projection DTOs for profile previews and search cards.
- Never serialize EF entities directly.
- Avoid returning full profile documents and private media references in ordinary profile responses.

Example update request:

```
{
  "firstName": "Rahul",
  "lastName": "Kumar",
  "dateOfBirth": "1998-07-16",
  "heightCm": 175,
  "maritalStatusId": "lookup-guid",
  "aboutMe": "I value family, personal growth and a balanced lifestyle."
}
```

Example response:

```
{
  "profileId": "profile-guid",
  "profileNumber": "PRF-000123",
  "profileStatus": "DRAFT",
  "versionNumber": 4,
  "completionPercentage": 72,
  "updatedAt": "2026-12-02T16:00:00Z"
}
```

## **8. Permissions and access control**

Do not rely only on frontend visibility. Every operation must be authorized on the backend.

Recommended permission codes:

| Permission                     | Purpose                                        |
| ------------------------------ | ---------------------------------------------- |
| `PROFILE.VIEW`                 | View permitted profile fields                  |
| `PROFILE.CREATE`               | Create profile                                 |
| `PROFILE.UPDATE`               | Update permitted fields                        |
| `PROFILE.DELETE`               | Request or execute permitted deletion workflow |
| `PROFILE.PUBLISH`              | Publish profile                                |
| `PROFILE.UNPUBLISH`            | Unpublish profile                              |
| `PROFILE.ARCHIVE`              | Archive profile                                |
| `PROFILE.RESTORE`              | Restore archived profile                       |
| `PROFILE.PREVIEW`              | View profile preview                           |
| `PROFILE.HISTORY.VIEW`         | View version history                           |
| `PROFILE.VERSION.RESTORE`      | Restore a version                              |
| `PROFILE.MEDIA.VIEW`           | View permitted media                           |
| `PROFILE.MEDIA.UPLOAD`         | Upload media                                   |
| `PROFILE.MEDIA.DELETE`         | Delete media                                   |
| `PROFILE.MEDIA.MODERATE`       | Approve/reject media                           |
| `PROFILE.DOCUMENT.VIEW`        | View permitted documents                       |
| `PROFILE.DOCUMENT.UPLOAD`      | Upload documents                               |
| `PROFILE.DOCUMENT.MODERATE`    | Approve/reject documents                       |
| `PROFILE.CONFIG.VIEW`          | View field configuration                       |
| `PROFILE.CONFIG.MANAGE`        | Manage field configuration                     |
| `PROFILE.REVIEW`               | Review submitted profiles                      |
| `PROFILE.FIELD.SENSITIVE.VIEW` | View specifically authorized sensitive fields  |

Also implement resource-level access:

- A member may edit their own profile.
- A family manager may edit only profiles for which they have a valid delegated grant.
- A matchmaker may edit only assigned profiles and permitted fields.
- Branch staff may access only profiles within their authorized tenant/branch scope.
- Platform administrators may access profile data only under explicit operational permissions and audit requirements.

## **9. Security, privacy and non-functional requirements**

Profile data includes sensitive personal information. Build privacy into the data model and API from the beginning.

### **9.1 Privacy and security**

1. Enforce tenant isolation in every query and command.
2. Use field-level authorization for sensitive data.
3. Do not expose exact birth dates, private addresses, contact details, employer names or private documents by default.
4. Use encryption in transit and appropriate encryption at rest.
5. Consider field-level encryption for especially sensitive data where the threat model requires it.
6. Store private documents outside public web-accessible storage.
7. Use short-lived signed URLs for protected media.
8. Remove GPS metadata from profile images.
9. Record access to sensitive profile data where appropriate.
10. Log changes without copying sensitive field values into ordinary application logs.
11. Apply retention and deletion policies through the appropriate Privacy & Safety workflow.
12. Prevent insecure direct object references by checking profile ownership and scope on every request.

### **9.2 Performance and reliability**

Recommended initial targets; validate them with load testing:

| Requirement                     | Initial target                              |
| ------------------------------- | ------------------------------------------- |
| Profile overview API            | P95 under 500 ms                            |
| Single-section read             | P95 under 500 ms                            |
| Single-section update           | P95 under 700 ms, excluding file processing |
| Profile preview                 | P95 under 700 ms                            |
| Profile configuration retrieval | P95 under 300 ms                            |
| Profile update data loss        | Zero silent lost updates                    |
| Event delivery                  | Reliable, retryable outbox processing       |
| Profile media access            | Authorized, time-limited access             |

Other requirements:

- Use indexes for MemberId, ProfileNumber, ProfileStatus and frequently queried section fields.
- Avoid N+1 queries when loading profile sections.
- Do not load every document and media binary when rendering the profile overview.
- Cache effective configuration with version-based invalidation.
- Use background jobs for image processing, thumbnails, moderation integrations and search indexing.
- Make background operations retry-safe and observable.

## **10. Acceptance criteria**

These should become the basis for functional tests and Jira story acceptance criteria.

| ID     | Scenario                                         | Expected result                                             |
| ------ | ------------------------------------------------ | ----------------------------------------------------------- |
| PF-001 | Member creates profile                           | Profile created in DRAFT                                    |
| PF-002 | Member tries to create a second current profile  | Request rejected with a conflict                            |
| PF-003 | Unauthorized user edits another member's profile | Request denied                                              |
| PF-004 | Member updates personal details                  | Data saved and version incremented                          |
| PF-005 | Member updates one section                       | Other sections remain unchanged                             |
| PF-006 | Member submits invalid date of birth             | Server rejects update                                       |
| PF-007 | Member saves incomplete profile                  | Draft is saved                                              |
| PF-008 | Member publishes incomplete profile              | Publication blocked with missing-field details              |
| PF-009 | Member publishes valid profile                   | Profile status becomes PUBLISHED                            |
| PF-010 | Member unpublishes profile                       | Profile removed from discovery eligibility                  |
| PF-011 | Member uploads unsupported file                  | Upload rejected                                             |
| PF-012 | Member uploads valid photo                       | Photo stored as pending moderation if required              |
| PF-013 | Admin approves photo                             | Photo becomes eligible under visibility policy              |
| PF-014 | User requests private document                   | Access denied without permission                            |
| PF-015 | Member changes a sensitive field                 | Change is versioned and audited                             |
| PF-016 | Matchmaker edits assigned profile                | Only authorized fields are editable                         |
| PF-017 | Tenant changes field label                       | Effective UI displays tenant label                          |
| PF-018 | Branch overrides a prohibited platform rule      | Configuration rejected                                      |
| PF-019 | Configuration hides a field                      | Existing stored value is retained                           |
| PF-020 | Two users update the same version                | Concurrency conflict is returned                            |
| PF-021 | Profile data changes                             | Search/Matching receive the appropriate event               |
| PF-022 | Member previews profile                          | Only fields visible to that viewer are returned             |
| PF-023 | Member restores an old version                   | New version is created from the selected historical version |
| PF-024 | Member changes date of birth                     | Age is recalculated from the saved date                     |
| PF-025 | Tenant A attempts to access Tenant B profile     | Access denied                                               |
| PF-026 | Profile is archived                              | It is no longer eligible for discovery                      |

## **11. Database and implementation guidelines**

Recommended PostgreSQL schema:

```
profile
profile_version
profile_personal_details
profile_family_details
profile_family_member
profile_education
profile_career
profile_income
profile_religion_details
profile_lifestyle_details
profile_location
profile_horoscope
profile_media
profile_document
profile_custom_field_value

profile_field_definition
profile_field_configuration
profile_section_configuration
profile_configuration_version
```

Use:

- UUID primary keys.
- Foreign keys and unique constraints.
- UTC timestamps (`timestamptz`).
- Check constraints for numeric ranges and valid counts.
- Lookup tables for business-maintained values.
- Soft deletion only where retention policy permits it.
- Audit records for sensitive changes.
- Indexes on common filtering and joining columns.
- Database migrations for schema changes; field configuration must not dynamically alter the schema.

### **Suggested Clean Architecture structure**

```
Profile.Domain/
├── Entities/
├── ValueObjects/
├── Enums/
├── Events/
├── Rules/
└── Exceptions/

Profile.Application/
├── Commands/
│   ├── CreateProfile/
│   ├── UpdatePersonalDetails/
│   ├── UpdateFamilyDetails/
│   ├── PublishProfile/
│   └── UploadProfileMedia/
├── Queries/
│   ├── GetProfile/
│   ├── GetProfileOverview/
│   ├── GetProfilePreview/
│   └── GetProfileHistory/
├── Interfaces/
├── DTOs/
├── Validators/
└── Services/

Profile.Infrastructure/
├── Persistence/
│   ├── Configurations/
│   ├── Repositories/
│   └── Migrations/
├── MediaStorage/
├── EventPublishing/
└── BackgroundJobs/

Profile.Presentation/
├── Controllers/
├── Contracts/
├── Filters/
└── Mapping/
```

Keep Profile as the owner of its own data. Other bricks should use application interfaces or events instead of writing directly to Profile tables.

## **12. Jira implementation breakdown**

For your Jira project `SCRUM`, use the following as the initial Profile story breakdown.

| Story | Summary                                             | Priority |
| ----- | --------------------------------------------------- | -------- |
| PF-01 | Create Profile aggregate and lifecycle              | P0       |
| PF-02 | Create Personal Details management                  | P0       |
| PF-03 | Create Family Details management                    | P1       |
| PF-04 | Create Education management                         | P1       |
| PF-05 | Create Career and Income management                 | P1       |
| PF-06 | Create Religion and Community management            | P1       |
| PF-07 | Create Lifestyle management                         | P1       |
| PF-08 | Create Location management                          | P1       |
| PF-09 | Create Horoscope management                         | P2       |
| PF-10 | Implement Profile Media and Document management     | P0       |
| PF-11 | Implement Profile Versioning and History            | P1       |
| PF-12 | Implement Profile Completion Engine                 | P1       |
| PF-13 | Implement Profile Quality and Validation Rules      | P2       |
| PF-14 | Implement Profile Publishing Lifecycle              | P0       |
| PF-15 | Implement Profile Preview and Visibility Projection | P0       |
| PF-16 | Implement Profile Field Configuration               | P1       |
| PF-17 | Implement Tenant and Branch Configuration Overrides | P1       |
| PF-18 | Implement Custom Profile Fields                     | P2       |
| PF-19 | Implement Profile Permissions and Audit             | P0       |
| PF-20 | Integrate Profile Events with Search and Matching   | P1       |
| PF-21 | Implement Member Profile Frontend                   | P0       |
| PF-22 | Implement Matchmaker Profile Management             | P1       |
| PF-23 | Implement Admin Profile Review                      | P1       |
| PF-24 | Implement Profile Configuration UI                  | P2       |
| PF-25 | Implement Profile Integration and Security Tests    | P0       |

A story larger than 13 points should be split into smaller stories or tasks. Each story should contain Given/When/Then acceptance criteria, dependencies, API contract, validation rules, test cases and Definition of Done.

## **13. Definition of Done**

A Profile feature is not complete just because its API and UI work.

- Domain entities and relationships implemented.
- Database constraints and migrations created.
- Application commands and queries implemented.
- Server-side validation implemented.
- Resource and field-level authorization tested.
- Tenant isolation tested.
- Audit and version history implemented.
- Frontend forms and validation integrated.
- Loading, error, empty and permission states implemented.
- Responsive behavior and accessibility checked.
- Unit tests passed.
- Integration tests passed.
- API contract documented.
- Search and Matching integration tested where applicable.
- Privacy and security tests passed.
- Logging and monitoring implemented.

## **14. Important architecture decisions to finalize**

Before implementing the database, these decisions should be agreed upon. My recommended defaults are included.

## **Profile architecture decisions**

The recommended choice is preselected for each decision. You can change any answer.

**1. How many matrimonial profiles can one Member own?**

Exactly one current profile (recommended)

Multiple current profiles

One current profile plus archived historical profiles

**2. Can a parent create a profile for an adult child?**

Yes, with the child's consent or delegated access (recommended)

Yes, without consent

No, only the profile subject

**3. Should a profile require admin approval before publication?**

Configurable per tenant (recommended)

Always required

Never required

**4. Should profile fields be configurable by tenants and branches?**

Yes, within platform guardrails (recommended)

Tenant only

Platform only

**5. How should profile history work?**

Every accepted update creates a version (recommended)

Only published changes create versions

Keep only audit logs, no snapshots

**6. Should exact income be visible to other members?**

No, ranges by default (recommended)

Yes, if member chooses

Always visible

**7. Should horoscope details be mandatory?**

Optional (recommended)

Mandatory for every profile

Mandatory only for selected tenants

**8. Who can edit a published profile?**

Member and explicitly authorized delegates (recommended)

Member only

Member, matchmaker and admin

Submit architecture decisions

**My strongest recommendation:** finalize the entity ownership, privacy model and property-configuration rules before building the Profile forms. Those decisions affect nearly every later brick—especially Preferences, Search, Matching, Verification and Privacy & Safety.

The next brick after Profile is `04.Preferences`, which should own the member's desired partner criteria rather than mixing those criteria into their own Profile.

## Project additions: cycle 1 (2026-12-12)

Added by lifecycle step 3 for cycle 1 ([cycle-1.md](../process/cycles/cycle-1.md)). Stories are in `jira/plan/backlog/07-profile.json`.

Photo visibility by relationship (`MediaVisibility`):

| Visibility | Stranger (allowed to view the profile) | Connected (active Interest connection) | Approved photo request | Owner, delegate, staff in scope |
|------------|------|------|------|------|
| Public, Registered | yes | yes | yes | yes |
| Matches | no | yes | no | yes |
| OnRequest | no | no | yes | yes |
| Private | no | no | no | yes |

| Rule code | Rule | Story |
|-----------|------|-------|
| `profile.photo_matches_connected` | Matches photos are shown only while `IInterestConnectionReader.AreConnectedAsync` is true and `profile.view` is allowed. | PRF-40 |
| `profile.photo_same_rule_everywhere` | The view, the photo list and `/content` use one rule (`ProfilePhotoVisibilityRules`). | PRF-40 |
| `profile.photo_private_never_shared` | Private photos are never shown to other members. | PRF-40 |
| `profile.photo_approved_only` | Only approved photos of a discoverable profile are revealed. | PRF-40 |
| `profile.photo_request_one_open` | One Pending or Approved `PhotoAccessRequest` per requester and owner; a repeat returns it. | PRF-41 |
| `profile.photo_request_states` | Pending → Approved, Declined or Withdrawn; Approved → Revoked. | PRF-41 |
| `profile.photo_request_decider` | Owner, delegate (Profile access) or staff with `PROFILE.MEDIA.MODERATE` in scope decide; the requester may only withdraw. | PRF-41 |
| `profile.photo_request_reveals_on_request_only` | An approved request reveals OnRequest photos only, to that requester only. | PRF-41 |
| `profile.photo_request_cooldown` | 30 days after Declined or Revoked before the same requester asks again. | PRF-41 |
| `profile.photo_request_daily_limit` | 10 requests per requester per UTC day. | PRF-41 |
| `profile.photo_request_privacy_first` | `profile.view` must be allowed; `MemberBlocked` revokes open requests in both directions. | PRF-41 |
| `profile.photo_state_from_server` | The UI shows the server's `photoAccess` state only. | PRF-42 |

Error codes: `profile.photo_request_unavailable` (404), `profile.photo_request_not_found` (404), `profile.photo_request_cooldown` (409), `profile.photo_request_limit` (429), `profile.photo_request_invalid_transition` (409).
