# 05. Search

Source: the detailed requirements document supplied by the product owner on 05 December 2026. Where it differs from CLAUDE.md (.NET 8, PostgreSQL, `/api/v1`, React web), CLAUDE.md wins; see [00-platform-baseline.md](00-platform-baseline.md) for the project adaptations.

# **05. Search — Detailed Functional & Technical Requirements**

The **Search brick** is responsible for discovering and retrieving eligible matrimonial profiles based on search criteria. It converts a member's preferences or manually entered filters into a secure, efficient, paginated list of candidate profiles.

For your .NET 8 Clean Architecture + React TypeScript platform, I recommend implementing Search as an independent module within the modular monolith.

**Search brick — responsibility**

A member should be able to:

- Search for suitable matrimonial candidates.
- Apply filters such as age, height, education, profession, income, religion, community and location.
- Sort, filter and paginate results.
- View only profiles they are authorized to discover.
- Save searches and revisit them.
- See compatibility information supplied by the Matching brick.
- Receive new candidate alerts through Notification.

## **1. Scope and ownership**

The most important design decision is to avoid mixing Search with Profile, Preferences or Matching.

| Brick            | Responsibility                                       |
| ---------------- | ---------------------------------------------------- |
| Profile          | Stores candidate biodata.                            |
| Preferences      | Stores the partner criteria a member wants.          |
| Search           | Executes queries and returns eligible candidates.    |
| Matching         | Calculates compatibility scores.                     |
| Privacy & Safety | Determines who can discover and view a profile.      |
| Subscription     | Determines search-related entitlements and limits.   |
| Notification     | Delivers saved-search alerts and notifications.      |
| Member           | Provides member status and ownership information.    |
| Tenant / Branch  | Provides organizational scope and access boundaries. |

**Example:**

A member has these preferences:

- Age: 25–30 (Must Have)
- Height: 155–170 cm (Preferred)
- Education: Master's degree (Preferred)
- Location: Hyderabad (Preferred)

Search reads the active PreferenceVersion, applies the eligible hard filters, and returns candidates. Matching can then calculate compatibility scores for those candidates.

Search must not modify the member's preferences or implement its own compatibility-scoring algorithm.

## **2. Search capabilities**

### **2.1 Search modes**

Support the following search modes.

| Mode                    | Description                                                                             |
| ----------------------- | --------------------------------------------------------------------------------------- |
| Basic Search            | Common filters such as age, height, marital status and location.                        |
| Advanced Search         | Additional education, career, family and lifestyle filters.                             |
| Preference-Based Search | Automatically uses the member's active preferences.                                     |
| Quick Search            | Small set of commonly used filters.                                                     |
| Saved Search            | Executes a previously saved search definition.                                          |
| Matchmaker Search       | Searches on behalf of an assigned member, within permissions.                           |
| Tenant Search           | Allows authorized bureau staff to search members within permitted organizational scope. |
| Global Admin Search     | Platform-level operational search with explicit privileged access and auditing.         |

A search mode is a user experience or query preset, not a separate search engine.

### **2.2 Search filters**

Search filters must be metadata-driven rather than hardcoded independently in the frontend and backend.

**A. Basic filters**

| Field           | Filter type       | Example                    |
| --------------- | ----------------- | -------------------------- |
| Gender          | Single select     | Female                     |
| Age             | Range             | 25–30                      |
| Height          | Range             | 155–170 cm                 |
| Marital status  | Multi-select      | Never married              |
| Children status | Multi-select      | No children                |
| Mother tongue   | Multi-select      | Telugu                     |
| Profile status  | System-controlled | Published and discoverable |

**B. Religion and community**

- Religion
- Community
- Sub-community
- Caste
- Sub-caste
- Gotra
- Religious practices

These are sensitive attributes. Their use must follow platform policy, tenant configuration, applicable law and the member's privacy settings. Do not enable every sensitive filter by default.

**C. Education**

- Education level
- Qualification
- Specialization
- University type
- University or institution
- Education country

**D. Career and income**

- Employment type
- Occupation
- Industry
- Job level
- Annual income range
- Currency
- Working country
- Working state/city
- Work location

**E. Location**

- Country
- State
- City
- Multiple preferred cities
- Distance radius
- Native place
- NRI status
- Relocation willingness

Use approximate or generalized location information. Search must not reveal a candidate's private address or exact coordinates.

**F. Lifestyle**

- Diet
- Smoking
- Drinking
- Fitness
- Hobbies
- Languages
- Lifestyle values

**G. Family**

- Family type
- Family status
- Family values
- Family location

Free-text family descriptions should not be treated as structured filters.

**H. Horoscope**

- Rashi
- Nakshatra
- Manglik status
- Horoscope availability

Horoscope compatibility scoring belongs to Matching, not Search.

**Important:** The above catalogue is a proposed Search filter catalogue. The actual available fields, values, privacy rules and permitted operators must be controlled by configuration and the corresponding source brick.

## **3. Search filter behaviour and query rules**

A filter must have a defined operator, value type and execution behaviour.

### **3.1 Supported operators**

| Operator      | Example                       | Behaviour                          |
| ------------- | ----------------------------- | ---------------------------------- |
| EQUALS        | Gender = Female               | Exact equality                     |
| NOT_EQUALS    | Status ≠ Divorced             | Exclude exact value                |
| BETWEEN       | Age 25–30                     | Inclusive range                    |
| GREATER_THAN  | Height > 160                  | Numeric comparison                 |
| LESS_THAN     | Income < 20 lakh              | Numeric comparison                 |
| IN            | City in Hyderabad, Karimnagar | Match any selected value           |
| NOT_IN        | Exclude selected communities  | Exclude selected values            |
| CONTAINS      | Language contains Telugu      | Match a supported collection value |
| EXISTS        | Horoscope exists              | Field has a value                  |
| NOT_EXISTS    | Horoscope not available       | Field has no value                 |
| WITHIN_RADIUS | Within 50 km                  | Geographic distance query          |

Only operators compatible with a field's data type may be enabled. For example, `BETWEEN` is valid for age and income ranges, but not for a Boolean field.

### **3.2 Combining filters**

Define the query semantics consistently:

- Different filter fields are combined with **AND** by default.
- Multiple values within one multi-select filter are combined with **OR**.
- Explicit exclusions are applied after positive eligibility filters.
- A filter can be omitted; omission means no restriction on that field.
- An empty selection must not silently become an exclusion.
- Contradictory filters must be rejected with a validation message.

Example:

```
Age: 25–30
Gender: Female
Education: Masters OR Doctorate
City: Hyderabad OR Bengaluru
Smoking: Non-smoker

Final query:

Gender = Female
AND Age BETWEEN 25 AND 30
AND Education IN (Masters, Doctorate)
AND City IN (Hyderabad, Bengaluru)
AND Smoking = Non-smoker
```

### **3.3 Preference-based versus manual search**

These are two different sources of query criteria.

**Preference-based search**

- Loads the active published PreferenceVersion.
- Applies its `MUST_HAVE` criteria as hard eligibility conditions.
- Uses the appropriate permitted treatment for `EXCLUDED` criteria.
- Does not turn `PREFERRED` criteria into hard filters by default.
- Sends preferred criteria to Matching for scoring.
- Records the preference version used.

**Manual search**

- Uses filters entered by the user.
- Does not modify the saved PreferenceSet.
- Can narrow the result set.
- Cannot bypass privacy, block, subscription or tenant restrictions.
- Must not silently override platform-level safety restrictions.

**Combined search**

When a member starts with their preferences and adds manual filters:

```
Final Search =
    Active Preference Hard Filters
    AND Manual Search Filters
    AND Privacy Eligibility
    AND Subscription Eligibility
    AND Tenant/Access Eligibility
```

Manual filters can narrow the eligible candidates; they cannot weaken mandatory safety restrictions.

### **3.4 Missing candidate information**

Missing data requires an explicit policy.

Examples:

- Candidate's income is undisclosed.
- Candidate has not entered height.
- Candidate has no horoscope information.
- Candidate's education is incomplete.

Search must distinguish:

1. Value not supplied.
2. Value explicitly marked undisclosed.
3. Value unavailable because the source data is incomplete.
4. Value not applicable.

Do not treat missing values as zero, false or an automatic mismatch.

For hard filters, the Search engine must use the configured unknown-data policy. For preferred criteria, missing values should normally remain eligible unless another rule excludes the candidate. Matching independently decides how missing data affects its score.

## **4. Search lifecycle and execution workflow**

1. **Receive search request**

   Identify the requesting member, user, tenant, branch, search mode and supplied filters.
2. **Authorize the request**

   Verify membership status, delegated access, matchmaker assignment, tenant scope and subscription entitlement.
3. **Resolve search configuration**

   Load effective field configuration, permitted filters, operators, visibility rules and limits.
4. **Load criteria**

   If preference-based, load the active published PreferenceVersion. Merge additional manual filters if requested.
5. **Validate query**

   Validate field codes, values, operators, ranges, dependencies and contradictory filters.
6. **Apply eligibility rules**

   Exclude the requesting member, unpublished profiles, inactive members, blocked relationships and profiles not discoverable by the requester.
7. **Execute search**

   Apply filters, sorting, pagination and any permitted geographic conditions.
8. **Enrich results**

   Retrieve only authorized profile summary fields. Request compatibility scores from Matching where applicable.
9. **Return results**

   Return the result page, permitted facets, pagination information and query metadata.
10. **Record search activity**

    Store search history and update saved-search execution metadata. Emit events for downstream processing.

### **4.1 Search result ordering**

Support these sorting options:

- Recently updated profile.
- Recently joined member.
- Age ascending / descending.
- Height ascending / descending.
- Location distance, when the user supplies a permitted reference location.
- Compatibility score, when Matching has supplied a valid score.
- Recommended order, when the recommendation strategy is configured.

Do not calculate compatibility inside Search to implement compatibility sorting. If Matching is unavailable, compatibility sorting should return a clear unavailable response or use a documented fallback selected by product policy.

Use a stable secondary sort, such as `MemberId`, so pagination does not randomly reorder equal results.

### **4.2 Pagination**

Support:

- Page size limits.
- Default page size.
- Maximum page size.
- Total count where permitted.
- Next/previous navigation.
- Stable cursor-based pagination for large result sets.

Recommended initial defaults:

| Setting                   | Proposed value        |
| ------------------------- | --------------------- |
| Default page size         | 20                    |
| Maximum page size         | 50                    |
| Search timeout            | 5 seconds             |
| Search history retention  | 90 days, configurable |
| Saved searches per member | 20, configurable      |

These are initial product defaults, not fixed technical requirements. Subscription and tenant configuration may impose stricter limits.

## **5. Search data model**

Search should own its search definitions, saved queries, execution history and search projections. It should not own copies of complete Profile or Preference aggregates.

### **5.1 Core entities**

**1.&#x20;**`SearchRequest`

Represents a single submitted search command.

| Property            | Type      | Purpose                                        |
| ------------------- | --------- | ---------------------------------------------- |
| Id                  | UUID      | Request identifier                             |
| SearchSessionId     | UUID?     | Related search session                         |
| RequestedByUserId   | UUID      | User executing search                          |
| MemberId            | UUID?     | Member whose search context is used            |
| TenantId            | UUID?     | Tenant scope                                   |
| BranchId            | UUID?     | Branch scope                                   |
| SearchMode          | Enum      | BASIC, ADVANCED, PREFERENCE, MATCHMAKER        |
| SearchSource        | Enum      | MANUAL, PREFERENCE, SAVED_SEARCH               |
| PreferenceVersionId | UUID?     | Exact preference version used                  |
| QuerySnapshot       | JSONB     | Validated query snapshot                       |
| Status              | Enum      | PENDING, RUNNING, COMPLETED, FAILED, CANCELLED |
| StartedAt           | DateTime? | Execution start                                |
| CompletedAt         | DateTime? | Execution completion                           |
| ResultCount         | Integer?  | Total eligible count, if calculated            |
| ErrorCode           | String?   | Stable error code                              |
| CreatedAt           | DateTime  | Creation time                                  |

`QuerySnapshot` stores the normalized query, not sensitive candidate profile data. Apply appropriate retention and access controls.

**2.&#x20;**`SavedSearch`

Stores a reusable search definition.

| Property              | Type      | Purpose                               |
| --------------------- | --------- | ------------------------------------- |
| Id                    | UUID      | Identifier                            |
| OwnerMemberId         | UUID      | Owner                                 |
| Name                  | String    | User-defined name                     |
| Description           | String?   | Optional description                  |
| SearchMode            | Enum      | Search mode                           |
| QueryDefinition       | JSONB     | Filter definition                     |
| IsPreferenceBased     | Boolean   | Whether it references preferences     |
| PreferenceVersionId   | UUID?     | Optional pinned version               |
| AlertEnabled          | Boolean   | Whether new-result alerts are enabled |
| AlertFrequency        | Enum      | IMMEDIATE, DAILY, WEEKLY, NONE        |
| LastExecutedAt        | DateTime? | Last execution                        |
| LastResultCount       | Integer?  | Last count                            |
| Status                | Enum      | ACTIVE, PAUSED, ARCHIVED              |
| CreatedAt / UpdatedAt | DateTime  | Audit                                 |

A saved preference-based search must explicitly define whether it follows the latest active PreferenceVersion or remains pinned to the version selected at creation. Recommended default: follow the latest active version, while recording the version used for each execution.

**3.&#x20;**`SearchHistory`

Stores the user's previous searches.

| Property        | Type     | Purpose                  |
| --------------- | -------- | ------------------------ |
| Id              | UUID     | Identifier               |
| SearchRequestId | UUID     | Request reference        |
| MemberId        | UUID     | Search owner/context     |
| SearchMode      | Enum     | Search mode              |
| QuerySummary    | JSONB    | Safe summary of criteria |
| ResultCount     | Integer  | Result count             |
| ExecutedAt      | DateTime | Execution time           |
| DurationMs      | Integer  | Execution duration       |

History must not expose sensitive filter values to unauthorized matchmakers or tenant users.

**4.&#x20;**`SearchResultSnapshot`

Stores a result snapshot when a stable historical result list is required.

| Property            | Type     | Purpose                   |
| ------------------- | -------- | ------------------------- |
| Id                  | UUID     | Identifier                |
| SearchRequestId     | UUID     | Search request            |
| CandidateMemberId   | UUID     | Candidate                 |
| Position            | Integer  | Result position           |
| MatchScoreReference | String?  | Matching result reference |
| IndexedAt           | DateTime | Index freshness timestamp |
| CreatedAt           | DateTime | Snapshot creation         |

Do not persist every search result by default. Store snapshots only when needed for audit, reporting, a specific product workflow or reproducibility. Recheck privacy and discoverability before displaying a historical result.

**5.&#x20;**`SearchFieldDefinition`

Defines fields that Search supports.

| Property         | Type    | Purpose                                                            |
| ---------------- | ------- | ------------------------------------------------------------------ |
| Id               | UUID    | Identifier                                                         |
| FieldCode        | String  | Stable code                                                        |
| SectionCode      | String  | Filter section                                                     |
| DisplayName      | String  | UI label                                                           |
| DataType         | Enum    | STRING, INTEGER, DECIMAL, DATE, BOOLEAN, LOOKUP, MULTI_LOOKUP, GEO |
| AllowedOperators | JSONB   | Supported operators                                                |
| IsSearchable     | Boolean | Search availability                                                |
| IsSensitive      | Boolean | Privacy classification                                             |
| IsActive         | Boolean | Enabled state                                                      |
| SourceBrick      | String  | Owning data module                                                 |
| SourceField      | String  | Source field mapping                                               |

**6.&#x20;**`SearchFieldConfiguration`

Controls effective Search UI and execution configuration.

- FieldDefinitionId
- ScopeType
- ScopeId
- Label
- HelpText
- Placeholder
- IsVisible
- IsEnabled
- IsRequired
- IsSearchable
- AllowedOperators
- DefaultOperator
- MinimumValue
- MaximumValue
- DisplayOrder
- EffectiveFrom
- EffectiveTo
- ConfigurationVersion

**7.&#x20;**`SearchIndexDocument`**&#x20;(logical projection)**

A denormalized, privacy-filtered projection of candidate data optimized for querying.

Possible fields:

- CandidateMemberId
- ProfileId
- Tenant visibility references, if relevant
- Gender
- DateOfBirth or a privacy-safe age representation
- Height
- Marital status
- Education codes
- Occupation codes
- Income band, if authorized and policy permits
- Location region/city codes
- Lifestyle lookup codes
- Discoverability status
- Profile publication status
- Source profile version
- IndexedAt
- ProjectionVersion

This is a Search-owned read model, not a replacement for Profile.

**8.&#x20;**`SearchAlertSubscription`

Stores alert preferences for saved searches.

- Id
- SavedSearchId
- MemberId
- Frequency
- IsEnabled
- LastEvaluatedAt
- LastAlertedAt
- CreatedAt
- UpdatedAt

Notification owns delivery and delivery history. Search determines which new candidates qualify and sends an event to Notification.

**9.&#x20;**`SearchExecutionMetric`**&#x20;(optional operational entity)**

Use this only if database-backed operational metrics are required. Otherwise, emit metrics to your monitoring system.

- SearchRequestId
- QueryType
- ExecutionDurationMs
- CandidateCount
- IndexVersion
- FailureCode
- CreatedAt

### **5.2 Entity relationship diagram**


`SearchIndexDocument` may be stored in a relational table initially or in a dedicated search index later. The diagram represents logical ownership, not a requirement to create all these tables in PostgreSQL.

### **5.3 Data ownership rules**

- Profile publishes profile changes; Search consumes them.
- Preferences publishes version and activation changes; Search consumes them.
- Member publishes membership status changes; Search consumes them.
- Privacy & Safety provides access and discoverability decisions.
- Matching provides score results.
- Search never writes directly to another brick's tables.
- Search may store denormalized read-model fields, but must retain source IDs and source version information.

## **6. Search index and synchronization architecture**

This is one of the most important technical aspects of this brick. Searching directly across every Profile table, every time a user searches, will become expensive as your platform grows.

### **6.1 Recommended architecture**

For the MVP, start with PostgreSQL and a dedicated Search read model. You can move to OpenSearch when search complexity and data volume justify it.

**MVP search technology**

Start with

**PostgreSQL**

- Indexed relational columns for structured filters.
- PostgreSQL full-text search for supported text-search requirements.
- PostGIS when geographic radius queries become necessary.
- Dedicated Search projection tables.

  Future scale

  **OpenSearch**
- More advanced text search and relevance.
- Complex facets and aggregations.
- Large-scale candidate discovery.
- Flexible indexing and search analyzers.

Do not introduce OpenSearch, Redis and several additional infrastructure services on day one unless there is a demonstrated need.

### **6.2 Data synchronization**

Profile, Member and Preferences are source-of-truth modules. Search maintains a read projection.


Recommended events:

| Event                      | Search action                                    |
| -------------------------- | ------------------------------------------------ |
| ProfilePublished           | Create or update candidate projection            |
| ProfileUpdated             | Update affected indexed fields                   |
| ProfileUnpublished         | Remove from discoverable index                   |
| ProfileArchived            | Remove from discoverable index                   |
| MemberActivated            | Re-evaluate eligibility                          |
| MemberSuspended            | Remove from discoverable index                   |
| MemberClosed               | Remove from discoverable index                   |
| PreferenceVersionPublished | Make new version available for preference search |
| PreferenceSetActivated     | Update preference search availability            |
| PreferenceSetPaused        | Stop using paused preferences                    |
| PrivacyVisibilityChanged   | Re-evaluate discoverability                      |
| MemberBlocked              | Enforce block relationship in search             |
| TenantMembershipChanged    | Re-evaluate tenant/branch visibility             |

### **6.3 Reliable indexing requirements**

Implement:

- Transactional outbox in each source brick.
- Idempotent event consumers.
- Retry with exponential backoff.
- Dead-letter handling.
- Event version and schema version.
- Source aggregate ID and source version.
- Duplicate event detection.
- Periodic reconciliation.
- Full reindex capability.
- Index health monitoring.
- Last successfully indexed timestamp.

**Important privacy rule:** Eventual consistency must not result in unauthorized profile disclosure.

For example, when a member blocks another member, the block must take effect in the authorization path immediately. You must not rely only on asynchronous index removal.

For high-risk changes such as account suspension, deletion or privacy withdrawal, use a synchronous authorization check or a strongly consistent eligibility mechanism before returning results.

### **6.4 Age and date handling**

Store date of birth in Profile. Do not treat an indexed age number as permanent.

Age changes over time, even if the profile has not changed.

Recommended approach:

- Store the date of birth in the protected source.
- Derive age at query time or maintain a date-aware derived representation.
- Do not expose exact DOB through Search result DTOs.
- Test birthdays, leap years and timezone boundaries.
- Use a defined business timezone for age calculation.
- Avoid exposing the exact DOB through filters, facets or error messages.

### **6.5 Result privacy**

Search must authorize both discovery and result details.

For each candidate, consider:

- Published and discoverable profile.
- Active Member status.
- Requester-candidate block relationships in both directions.
- Profile visibility rules.
- Field-level visibility rules.
- Tenant and branch permissions.
- Subscription entitlements.
- Candidate consent and applicable privacy restrictions.
- Any safety restriction or account moderation decision.

Use a two-stage model:

1. **Eligibility:** determine whether the candidate may appear.
2. **Projection:** determine which candidate fields may be shown to this requester.

Never assume that because a candidate appears in search, every field in the Search index can be returned to the frontend.

## **7. API requirements**

Base route:

```
/api/v1/search
```

Use request/response DTOs. Never expose EF Core entities or Search index documents directly.

### **7.1 Search execution APIs**

| Method | Endpoint                        | Purpose                               |
| ------ | ------------------------------- | ------------------------------------- |
| POST   | `/execute`                      | Execute manual search                 |
| POST   | `/basic`                        | Execute basic search                  |
| POST   | `/advanced`                     | Execute advanced search               |
| POST   | `/preferences`                  | Execute using active preferences      |
| POST   | `/combined`                     | Preferences plus manual filters       |
| GET    | `/requests/{requestId}`         | Retrieve request status/metadata      |
| GET    | `/requests/{requestId}/results` | Retrieve a result page                |
| POST   | `/validate`                     | Validate filters without executing    |
| GET    | `/filters`                      | Retrieve effective filter definitions |
| GET    | `/filters/{fieldCode}/options`  | Retrieve permitted field options      |
| GET    | `/facets`                       | Retrieve permitted facet definitions  |

A simple MVP could use only `/execute` with a `SearchMode` and `SearchSource`. The separate routes above are an API organization option, not a requirement to duplicate business logic.

### **7.2 Saved-search APIs**

| Method | Endpoint              | Purpose                            |
| ------ | --------------------- | ---------------------------------- |
| POST   | `/saved`              | Create saved search                |
| GET    | `/saved`              | List current user's saved searches |
| GET    | `/saved/{id}`         | Get saved search                   |
| PUT    | `/saved/{id}`         | Update saved search                |
| DELETE | `/saved/{id}`         | Archive/delete saved search        |
| POST   | `/saved/{id}/execute` | Execute saved search               |
| POST   | `/saved/{id}/pause`   | Pause saved search                 |
| POST   | `/saved/{id}/resume`  | Resume saved search                |

### **7.3 History APIs**

| Method | Endpoint        | Purpose                       |
| ------ | --------------- | ----------------------------- |
| GET    | `/history`      | Get search history            |
| GET    | `/history/{id}` | Get history entry             |
| DELETE | `/history/{id}` | Delete eligible history entry |
| DELETE | `/history`      | Clear eligible history        |

History deletion must respect audit, retention and legal requirements. Do not delete records that must be retained for a legitimate security or compliance purpose.

### **7.4 Configuration APIs**

| Method | Endpoint                     | Purpose                            |
| ------ | ---------------------------- | ---------------------------------- |
| GET    | `/configuration/effective`   | Get effective Search configuration |
| GET    | `/configuration/fields`      | List searchable fields             |
| POST   | `/configuration/fields`      | Create approved field definition   |
| PUT    | `/configuration/fields/{id}` | Update field definition            |
| POST   | `/configuration/publish`     | Publish configuration              |
| GET    | `/configuration/versions`    | List configuration versions        |
| GET    | `/configuration/preview`     | Preview effective configuration    |

### **7.5 Example: execute advanced search**

**Request**

```
{
  "searchMode": "ADVANCED",
  "searchSource": "MANUAL",
  "filters": [
    {
      "fieldCode": "GENDER",
      "operator": "EQUALS",
      "value": "FEMALE"
    },
    {
      "fieldCode": "AGE",
      "operator": "BETWEEN",
      "value": {
        "from": 25,
        "to": 30
      }
    },
    {
      "fieldCode": "EDUCATION_LEVEL",
      "operator": "IN",
      "value": ["MASTERS", "DOCTORATE"]
    },
    {
      "fieldCode": "PREFERRED_CITY",
      "operator": "IN",
      "value": ["HYDERABAD", "BENGALURU"]
    }
  ],
  "sort": {
    "field": "PROFILE_UPDATED_AT",
    "direction": "DESC"
  },
  "pagination": {
    "page": 1,
    "pageSize": 20
  }
}
```

**Response**

```
{
  "searchRequestId": "d0f9b90b-8a20-4bc3-a5e5-9d51a3b9c010",
  "status": "COMPLETED",
  "searchMode": "ADVANCED",
  "totalCount": 125,
  "page": 1,
  "pageSize": 20,
  "totalPages": 7,
  "results": [
    {
      "memberId": "candidate-member-id",
      "profileId": "candidate-profile-id",
      "displayName": "Candidate A",
      "age": 27,
      "heightCm": 165,
      "education": "Masters",
      "occupation": "Software Engineer",
      "city": "Hyderabad",
      "profilePhoto": {
        "url": "authorized-temporary-url",
        "visibility": "DISCOVERABLE"
      },
      "compatibilityScore": null,
      "lastUpdatedAt": "2026-12-04T10:30:00Z"
    }
  ],
  "metadata": {
    "indexVersion": "search-index-v1",
    "executedAt": "2026-12-05T00:00:00Z",
    "durationMs": 240
  }
}
```

This is illustrative. Actual fields depend on the requester's authorization and the effective Profile visibility configuration. Use short-lived authorized media URLs; never expose private storage paths.

### **7.6 API validation and error handling**

Use consistent error responses.

| Error code                       | Meaning                                     |
| -------------------------------- | ------------------------------------------- |
| SEARCH_INVALID_FILTER            | Unsupported filter                          |
| SEARCH_INVALID_OPERATOR          | Operator not allowed for field              |
| SEARCH_INVALID_VALUE             | Invalid filter value                        |
| SEARCH_INVALID_RANGE             | Invalid range                               |
| SEARCH_FIELD_DISABLED            | Field is disabled                           |
| SEARCH_ACCESS_DENIED             | Requester is not authorized                 |
| SEARCH_SUBSCRIPTION_LIMIT        | Entitlement limit exceeded                  |
| SEARCH_PREFERENCE_NOT_ACTIVE     | No active preference set                    |
| SEARCH_CONFIGURATION_UNAVAILABLE | Effective configuration unavailable         |
| SEARCH_TIMEOUT                   | Search execution exceeded allowed duration  |
| SEARCH_REQUEST_NOT_FOUND         | Request does not exist or is not accessible |

Return validation errors with field codes and safe messages. Do not disclose internal database names, private candidate details or the existence of restricted profiles.

## **8. Frontend requirements — React + TypeScript**

Suggested structure:

```
05.Search/
├── api/
│   ├── searchApi.ts
│   ├── savedSearchApi.ts
│   ├── searchHistoryApi.ts
│   └── searchConfigurationApi.ts
│
├── components/
│   ├── SearchBuilder/
│   ├── SearchFilter/
│   ├── FilterSection/
│   ├── FilterRenderer/
│   ├── SearchSummary/
│   ├── SearchResults/
│   ├── CandidateCard/
│   ├── SearchSort/
│   ├── SearchPagination/
│   ├── SearchFacets/
│   └── SaveSearchDialog/
│
├── hooks/
│   ├── useSearch.ts
│   ├── useSearchFilters.ts
│   ├── useSavedSearches.ts
│   └── useSearchHistory.ts
│
├── pages/
│   ├── BasicSearchPage.tsx
│   ├── AdvancedSearchPage.tsx
│   ├── PreferenceSearchPage.tsx
│   ├── SearchResultsPage.tsx
│   ├── SavedSearchesPage.tsx
│   └── SearchHistoryPage.tsx
│
├── types/
│   ├── search.types.ts
│   ├── filter.types.ts
│   └── searchResult.types.ts
│
└── utils/
    ├── filterSerializer.ts
    └── searchValidation.ts
```

### **8.1 Member search screens**

**Illustrative search screen layout**

**Find your partner**

Basic filters

Age from

25

Age to

30

Height from

155 cm

Height to

170 cm

Education

Masters, Doctorate

Preferred cities

Hyderabad, Bengaluru

Illustrative fields and values

Advanced search

**Search results**

Example candidate card

(illustration: Indian Smiling Faces Images | Free Photos, PNG Stickers, Wallpapers & Backgrounds - rawpixel)

**Candidate A**

27 years · 165 cm · Hyderabad

Masters · Software Engineer

Profile fields shown according to visibility permissions.

Illustration only; not an actual member record or final UI design.

Member-facing screens:

1. Basic search.
2. Advanced search.
3. Search using preferences.
4. Search results.
5. Saved searches.
6. Search history.
7. Search alert settings.

### **8.2 Candidate result card**

Each card should support:

- Authorized profile photo.
- Display name or privacy-safe display label.
- Age, if permitted.
- Height, if permitted.
- Education and occupation, if permitted.
- Generalized location.
- Profile completeness or quality indicator, if approved by product policy.
- Compatibility score, only when returned by Matching.
- Last updated or joined information, if permitted.
- View profile.
- Shortlist action, integrated with Shortlist.
- Send interest action, integrated with Interest.
- Report/block action, integrated with Privacy & Safety.

Search does not own the shortlist, interest or report actions. It invokes their APIs or integration contracts.

### **8.3 Frontend behaviour**

- Render filters from effective Search configuration.
- Use reusable filter components.
- Use React Query for server state.
- Debounce lookup/autocomplete requests.
- Validate ranges before execution.
- Persist filter state in the URL only where it is safe and appropriate.
- Support loading, empty, error and timeout states.
- Keep pagination and sorting synchronized with the current query.
- Provide clear/reset filters.
- Save and restore searches.
- Display when preference-based search is using an older or newer preference version.
- Handle expired sessions and authorization changes.
- Do not expose sensitive filter values in browser logs or analytics.

## **9. Property-level configuration**

Search must support dynamic configuration so platform administrators can enable or disable search fields without deploying frontend code for every change.

### **9.1 Configuration hierarchy**

```
Platform Configuration
        |
        v
Tenant Configuration
        |
        v
Branch Configuration
        |
        v
Effective Search Configuration
        |
        v
Member / Matchmaker Search UI
```

Recommended precedence:

1. Platform defaults.
2. Tenant override.
3. Branch override.

Platform-level security and privacy restrictions cannot be weakened by tenant or branch overrides.

### **9.2 Field configuration properties**

| Property             | Purpose                                      |
| -------------------- | -------------------------------------------- |
| FieldCode            | Stable identifier                            |
| DisplayName          | Label displayed in UI                        |
| SectionCode          | Filter section                               |
| HelpText             | Explanation                                  |
| Placeholder          | Input placeholder                            |
| IsVisible            | Display field                                |
| IsEnabled            | Allow interaction                            |
| IsSearchable         | Permit query execution                       |
| IsRequired           | Require a value for a particular search mode |
| DataType             | Control type                                 |
| AllowedOperators     | Permitted operations                         |
| DefaultOperator      | Initial operator                             |
| MinimumValue         | Lower bound                                  |
| MaximumValue         | Upper bound                                  |
| LookupSource         | Option provider                              |
| DisplayOrder         | UI ordering                                  |
| IsSensitive          | Privacy classification                       |
| EffectiveFrom / To   | Configuration validity                       |
| ConfigurationVersion | Published version                            |

### **9.3 Important configuration rules**

- A hidden field must not be available through the API just because the frontend hides it.
- A disabled field cannot be used in a new search.
- Existing saved searches using retired fields must be handled through migration or an explicit incompatibility message.
- Configuration changes must be versioned.
- Do not reinterpret historical search requests using new configuration without recording the new version.
- Only approved fields from source bricks can be indexed.
- Sensitive fields require platform-level approval and explicit access policy.
- Do not allow tenant custom fields to inject SQL, scripts or arbitrary expressions into Search queries.

### **9.4 Search configuration is different from Preferences configuration**

This distinction is important:

| Preferences configuration                         | Search configuration                       |
| ------------------------------------------------- | ------------------------------------------ |
| Defines what partner criteria members can express | Defines which criteria users can search by |
| Defines preference modes                          | Defines search operators                   |
| Owns preference form behaviour                    | Owns search form behaviour                 |
| Supplies preferred and mandatory criteria         | Executes the query                         |

For example, a member may save an income preference, but the platform may not permit income to be used as a direct search filter for a particular user or tenant. Search must enforce its own effective configuration and authorization.

## **10. Permissions and authorization**

Use permission-based authorization in addition to ownership, tenant and branch scope.

| Permission                | Purpose                                  |
| ------------------------- | ---------------------------------------- |
| SEARCH.BASIC              | Execute basic search                     |
| SEARCH.ADVANCED           | Execute advanced search                  |
| SEARCH.PREFERENCE         | Search using active preferences          |
| SEARCH.VIEW_RESULTS       | View authorized search results           |
| SEARCH.SAVED.CREATE       | Create saved search                      |
| SEARCH.SAVED.VIEW         | View saved searches                      |
| SEARCH.SAVED.UPDATE       | Update saved search                      |
| SEARCH.SAVED.DELETE       | Delete/archive saved search              |
| SEARCH.HISTORY.VIEW       | View search history                      |
| SEARCH.HISTORY.DELETE     | Delete eligible history                  |
| SEARCH.ALERT.MANAGE       | Manage saved-search alerts               |
| SEARCH.CONFIG.VIEW        | View Search configuration                |
| SEARCH.CONFIG.MANAGE      | Manage Search configuration              |
| SEARCH.CONFIG.PUBLISH     | Publish configuration                    |
| SEARCH.INDEX.REBUILD      | Trigger reindexing                       |
| SEARCH.AUDIT.VIEW         | View authorized search audit information |
| SEARCH.MATCHMAKER.EXECUTE | Search for an assigned member            |
| SEARCH.TENANT.EXECUTE     | Search within tenant scope               |

### **10.1 Access rules by actor**

**Member**

- Search using their own account.
- Access only their own saved searches and history.
- Search only discoverable candidates.
- Cannot bypass blocks or privacy restrictions.

**Parent / Guardian**

- Search on behalf of a member only when an appropriate delegation is active.
- Access only the actions and fields covered by the delegation.
- Delegation expiry must immediately restrict further access.

**Matchmaker**

- Search on behalf of assigned members.
- Only within assigned tenant/branch scope.
- Cannot view unassigned members unless explicitly authorized.
- Must not bypass member preferences or privacy settings.
- Must not silently change the member's preferences.

**Tenant Administrator**

- Manage permitted tenant-level Search configuration.
- Search only within authorized tenant scope.
- Cannot access another tenant's member data.

**Branch User**

- Search within authorized branch scope and permitted shared-candidate rules.
- Cannot assume all tenant members are visible.

**Platform Administrator**

- Can manage global Search configuration and operational indexing.
- Elevated access to member search data must be separately permissioned, justified and audited.

## **11. Security and privacy requirements**

Search is a sensitive part of a matrimonial platform because it exposes information about members to other members.

Mandatory controls:

1. Enforce tenant isolation on every query.
2. Verify member ownership and delegated access.
3. Exclude the requester from candidate results.
4. Apply blocks in both directions.
5. Respect profile publication and discoverability.
6. Enforce field-level visibility before building result DTOs.
7. Never expose private phone numbers, email addresses or exact addresses through Search.
8. Never expose private documents or unrestricted media storage URLs.
9. Prevent unauthorized candidate enumeration.
10. Rate-limit search requests.
11. Validate all filter codes, operators and values server-side.
12. Protect against SQL injection and unsafe dynamic expressions.
13. Avoid logging sensitive filter values and candidate data.
14. Audit privileged searches and administrative access.
15. Recheck candidate eligibility when opening a profile.
16. Handle consent withdrawal and account deletion in accordance with the applicable retention policy.

**Critical design rule:** Search result count and facets are also sensitive. A count of candidates in a restricted community, location or other sensitive category can reveal information even when no profile is returned. Apply the same authorization rules to counts and aggregations as to individual results.

## **12. .NET 8 Clean Architecture implementation**

Recommended backend structure:

```
src/
├── BuildingBlocks/
│   ├── Application/
│   ├── Domain/
│   ├── Infrastructure/
│   └── Contracts/
│
├── Modules/
│   └── Search/
│       ├── Domain/
│       │   ├── Entities/
│       │   ├── Enums/
│       │   ├── ValueObjects/
│       │   ├── Events/
│       │   ├── Rules/
│       │   └── Repositories/
│       │
│       ├── Application/
│       │   ├── Commands/
│       │   ├── Queries/
│       │   ├── DTOs/
│       │   ├── Validators/
│       │   ├── Interfaces/
│       │   └── Services/
│       │
│       ├── Infrastructure/
│       │   ├── Persistence/
│       │   ├── Repositories/
│       │   ├── SearchEngine/
│       │   ├── Indexing/
│       │   ├── EventHandlers/
│       │   └── Configurations/
│       │
│       └── Presentation/
│           ├── Controllers/
│           ├── Requests/
│           └── Responses/
│
└── Api/
```

### **12.1 Important application interfaces**

```
public interface ISearchService
{
    Task<SearchResponse> ExecuteAsync(
        SearchRequest request,
        CancellationToken cancellationToken);
}

public interface ISearchIndex
{
    Task<SearchPage> SearchAsync(
        NormalizedSearchQuery query,
        CancellationToken cancellationToken);
}

public interface ISearchQueryValidator
{
    Task<ValidationResult> ValidateAsync(
        SearchRequest request,
        CancellationToken cancellationToken);
}

public interface ISearchProjectionBuilder
{
    Task BuildAsync(
        Guid memberId,
        CancellationToken cancellationToken);
}

public interface ICandidateEligibilityService
{
    Task<EligibilityResult> CheckAsync(
        Guid requesterMemberId,
        Guid candidateMemberId,
        CancellationToken cancellationToken);
}

public interface IMatchingScoreProvider
{
    Task<IReadOnlyDictionary<Guid, decimal>> GetScoresAsync(
        Guid requesterMemberId,
        IReadOnlyCollection<Guid> candidateMemberIds,
        CancellationToken cancellationToken);
}
```

These are illustrative contracts. The actual interfaces should be aligned with your BuildingBlocks and cross-module integration standards.

### **12.2 Query execution design**

Use a controlled pipeline:

```
SearchRequest
    |
    v
Authentication & Authorization
    |
    v
Configuration Resolution
    |
    v
Preference Resolution (if applicable)
    |
    v
Query Validation
    |
    v
Query Normalization
    |
    v
Eligibility Constraints
    |
    v
Search Index Execution
    |
    v
Authorized Result Projection
    |
    v
Matching Enrichment (optional)
    |
    v
SearchResponse
```

Do not build SQL from arbitrary field names received from the browser. Map approved `FieldCode` values to known query expressions. Use parameterized queries and a controlled operator registry.

### **12.3 Suggested database indexes**

For PostgreSQL relational projections, consider:

| Table / Projection       | Index                                                     |
| ------------------------ | --------------------------------------------------------- |
| SearchIndexDocument      | `(DiscoverabilityStatus, ProfileStatus)`                  |
| SearchIndexDocument      | `(Gender, MaritalStatus)`                                 |
| SearchIndexDocument      | `(DateOfBirth)` or appropriate derived age query strategy |
| SearchIndexDocument      | `(CityCode)`                                              |
| SearchIndexDocument      | `(EducationLevelCode)`                                    |
| SearchIndexDocument      | `(TenantId, BranchId)` where scoped filtering is required |
| SavedSearch              | `(OwnerMemberId, Status)`                                 |
| SearchHistory            | `(MemberId, ExecutedAt DESC)`                             |
| SearchRequest            | `(RequestedByUserId, CreatedAt DESC)`                     |
| SearchResultSnapshot     | `(SearchRequestId, Position)`                             |
| SearchFieldDefinition    | Unique `(FieldCode)`                                      |
| SearchFieldConfiguration | Scope and field lookup index                              |

Do not create every possible compound index automatically. Use actual query patterns and `EXPLAIN ANALYZE` to select and refine indexes. If you use JSONB, add targeted indexes only for the JSON paths you query frequently.

## **13. Performance and reliability requirements**

| Requirement                   | Proposed target                         |
| ----------------------------- | --------------------------------------- |
| Basic search response         | P95 under 1 second                      |
| Advanced search response      | P95 under 2 seconds                     |
| Filter configuration response | P95 under 300 ms                        |
| Saved search retrieval        | P95 under 300 ms                        |
| Search validation             | P95 under 300 ms                        |
| Search API availability       | 99.9% monthly target                    |
| Index update delay            | P95 under 60 seconds for normal changes |
| Reindexing                    | Background, resumable and observable    |

Targets are initial engineering objectives and should be measured against a representative data volume and hardware profile.

Additional requirements:

- Cancellation support for long-running searches.
- Query timeouts and resource limits.
- Avoid unbounded result retrieval.
- Avoid N+1 profile queries.
- Batch Matching enrichment rather than requesting a score for each candidate individually.
- Cache stable lookup definitions and configuration.
- Do not cache personalized results without including requester identity and relevant permission context in the cache key.
- Invalidate or bypass caches for critical privacy changes.
- Make background indexing resumable.
- Monitor failed events, index lag and query latency.

## **14. Business rules and edge cases**

These rules should be treated as part of the Search domain, not just frontend behaviour.

| Scenario                                                      | Expected behaviour                                         |
| ------------------------------------------------------------- | ---------------------------------------------------------- |
| Member searches their own profile                             | Exclude their own profile                                  |
| Candidate has unpublished profile                             | Exclude                                                    |
| Candidate is suspended                                        | Exclude immediately                                        |
| Candidate blocks requester                                    | Exclude                                                    |
| Requester blocks candidate                                    | Exclude                                                    |
| Candidate has hidden income                                   | Do not expose income; apply configured filter policy       |
| Candidate has incomplete profile                              | Include only if eligibility and filter rules permit        |
| No active preferences                                         | Return a clear preference-not-active error                 |
| Preference changes during search                              | Use the version resolved at the start of execution         |
| Saved search references retired field                         | Return a migration/incompatibility message                 |
| Candidate changes city                                        | Update index through event processing                      |
| Candidate changes privacy settings                            | Enforce new visibility rules immediately                   |
| Candidate is deleted                                          | Remove from discoverable index and apply retention rules   |
| Matching service unavailable                                  | Return results without scores if compatibility is optional |
| Search index is stale                                         | Apply freshness policy and report operational health       |
| Tenant user searches another tenant                           | Deny or return no accessible results                       |
| Matchmaker loses assignment                                   | Deny subsequent searches for that member                   |
| Subscription expires during session                           | Enforce the entitlement on the next authorized request     |
| Two searches have identical sort values                       | Use stable secondary sorting                               |
| User submits invalid range                                    | Reject before execution                                    |
| User requests excessive page size                             | Reject or enforce configured maximum                       |
| User searches a blocked candidate through a saved search      | Candidate remains excluded                                 |
| Search alert identifies a candidate who later becomes private | Do not send the candidate alert                            |

### **14.1 Important product decisions**

I recommend these defaults for the first implementation:

1. Search results contain only published and discoverable profiles.
2. Preference-based search uses active published preferences.
3. Manual filters narrow preferences; they do not modify preferences.
4. Search returns candidates, while Matching supplies compatibility scores.
5. Saved searches follow the latest active preference version by default.
6. Search history retention is configurable.
7. PostgreSQL is the initial search engine.
8. Search projections are updated through events and an outbox.
9. Privacy restrictions are checked at result time, not only during indexing.
10. Search is tenant-aware but does not automatically restrict every member to their own branch; candidate-sharing policy must be explicitly configured.

## **15. Acceptance criteria**

These are proposed functional acceptance tests for the Search brick.

| ID     | Acceptance criterion                                                                  |
| ------ | ------------------------------------------------------------------------------------- |
| SR-001 | Authorized members can execute basic search.                                          |
| SR-002 | Members can execute advanced search using supported filters.                          |
| SR-003 | Age range filtering returns only candidates within the configured range.              |
| SR-004 | Height range filtering works correctly.                                               |
| SR-005 | Multi-select filters use OR semantics within the field.                               |
| SR-006 | Different filter fields use AND semantics by default.                                 |
| SR-007 | Unsupported operators are rejected.                                                   |
| SR-008 | Invalid lookup values are rejected.                                                   |
| SR-009 | Contradictory ranges are rejected.                                                    |
| SR-010 | Preference-based search uses the active published PreferenceVersion.                  |
| SR-011 | Preference-based search does not treat preferred criteria as hard filters by default. |
| SR-012 | Combined search preserves mandatory preference restrictions.                          |
| SR-013 | Manual search does not modify stored preferences.                                     |
| SR-014 | Unpublished profiles are not discoverable.                                            |
| SR-015 | Suspended members are excluded from search.                                           |
| SR-016 | Blocked relationships are enforced in both directions.                                |
| SR-017 | Search does not return the requester's own profile.                                   |
| SR-018 | Field-level visibility is respected in candidate cards.                               |
| SR-019 | Exact addresses and private contact information are never exposed.                    |
| SR-020 | Pagination and sorting return stable results.                                         |
| SR-021 | Authorized members can create and update saved searches.                              |
| SR-022 | Saved searches can be executed again.                                                 |
| SR-023 | Members can view their own search history.                                            |
| SR-024 | Unauthorized users cannot access another member's search history.                     |
| SR-025 | Matchmakers can search only for assigned members.                                     |
| SR-026 | Tenant and branch restrictions are enforced.                                          |
| SR-027 | Effective field configuration controls the available filters.                         |
| SR-028 | Disabled fields cannot be used through direct API requests.                           |
| SR-029 | Profile changes update the Search projection idempotently.                            |
| SR-030 | Privacy changes take effect without waiting for asynchronous indexing.                |
| SR-031 | Duplicate events do not create duplicate index records.                               |
| SR-032 | Failed indexing events can be retried.                                                |
| SR-033 | Search works when Matching is unavailable, if scores are optional.                    |
| SR-034 | Search alerts only identify newly eligible, discoverable candidates.                  |
| SR-035 | Search counts and facets do not disclose restricted candidate information.            |
| SR-036 | Subscription limits are enforced server-side.                                         |
| SR-037 | Concurrent searches do not interfere with one another.                                |
| SR-038 | Historical search records identify the query and preference version used.             |

### **15.1 Additional edge-case tests**

Do not overlook these during development:

- Candidate's date of birth changes after indexing.
- Candidate's profile is unpublished while a search is running.
- A block is created between result retrieval and profile opening.
- A tenant configuration changes while the search form is open.
- A lookup value becomes inactive after a saved search is created.
- The candidate becomes undiscoverable between alert evaluation and notification delivery.
- A user changes branches while a saved search is active.
- A profile photo is deleted while its URL is cached.
- Search is retried after a network timeout.
- The same outbox event is delivered multiple times.
- A large number of candidates share identical sort values.
- A user attempts to enumerate candidate IDs or manipulate pagination.
- Search index rebuilding occurs while normal searches continue.

## **16. Jira implementation breakdown**

I recommend splitting the Search brick into the following development stories. These can be created under your existing Jira project `SCRUM`.

| Story ID | Summary                               | Scope                                          |
| -------- | ------------------------------------- | ---------------------------------------------- |
| SRCH-01  | Create Search Domain Model            | Core entities, enums and value objects         |
| SRCH-02  | Implement Search Database             | EF Core configurations, migrations and indexes |
| SRCH-03  | Implement Search Field Catalogue      | Search field definitions                       |
| SRCH-04  | Implement Search Configuration        | Platform, tenant and branch configuration      |
| SRCH-05  | Implement Filter Validation           | Operators, data types, ranges and lookups      |
| SRCH-06  | Implement Search Query Normalization  | Convert requests to validated internal queries |
| SRCH-07  | Implement Search Index Projection     | Candidate read model                           |
| SRCH-08  | Implement Profile Indexing            | Profile event handlers and projection updates  |
| SRCH-09  | Implement Member Eligibility Indexing | Membership lifecycle synchronization           |
| SRCH-10  | Implement Basic Search                | Common filter execution                        |
| SRCH-11  | Implement Advanced Search             | Extended filter execution                      |
| SRCH-12  | Implement Preference-Based Search     | Preferences integration                        |
| SRCH-13  | Implement Combined Search             | Preference criteria plus manual filters        |
| SRCH-14  | Implement Privacy Eligibility         | Discoverability and block integration          |
| SRCH-15  | Implement Tenant Search Scope         | Tenant and branch restrictions                 |
| SRCH-16  | Implement Search Sorting              | Supported sorting strategies                   |
| SRCH-17  | Implement Search Pagination           | Page and cursor pagination                     |
| SRCH-18  | Implement Search Result DTO           | Privacy-filtered candidate summaries           |
| SRCH-19  | Implement Matching Integration        | Compatibility score enrichment                 |
| SRCH-20  | Implement Saved Searches              | Saved query management                         |
| SRCH-21  | Implement Search History              | Search execution history                       |
| SRCH-22  | Implement Search Alerts Integration   | New candidate evaluation and events            |
| SRCH-23  | Implement Search API                  | REST endpoints                                 |
| SRCH-24  | Implement Member Search UI            | Basic and advanced search screens              |
| SRCH-25  | Implement Search Results UI           | Cards, filters, sorting and pagination         |
| SRCH-26  | Implement Saved Search UI             | Saved searches and execution                   |
| SRCH-27  | Implement Search History UI           | History screens                                |
| SRCH-28  | Implement Matchmaker Search UI        | Assigned-member search                         |
| SRCH-29  | Implement Search Administration UI    | Field and configuration management             |
| SRCH-30  | Implement Search Index Reliability    | Retry, reindexing and reconciliation           |
| SRCH-31  | Implement Search Security Tests       | Privacy, tenant and authorization testing      |
| SRCH-32  | Implement Search Performance Tests    | Query performance and load testing             |
| SRCH-33  | Implement Search Integration Tests    | Cross-brick and end-to-end testing             |

**Implementation advice:** Do not attempt all 33 stories in one development sprint. Split stories exceeding 8–13 story points and implement the MVP in dependency order.

## **17. Recommended MVP delivery phases**

**Phase 1 — Core Search**

MVP foundation

- Search domain and database.
- Search field catalogue.
- Basic and advanced filters.
- PostgreSQL search projection.
- Search API and result cards.
- Basic pagination and sorting.

**Phase 2 — Matrimonial Search**

- Preference-based search.
- Combined search.
- Privacy and block enforcement.
- Tenant/branch authorization.
- Matching score integration.
- Saved searches and history.

**Phase 3 — Assisted Search**

- Matchmaker search.
- Tenant-specific configuration.
- Search alerts.
- Advanced facets.
- Search analytics.

**Phase 4 — Scale and Optimization**

- OpenSearch migration if justified.
- Advanced relevance tuning.
- Geographic search optimization.
- Index reconciliation and operational dashboards.

## **18. Definition of Done**

A Search feature is complete only when:

- Domain rules are implemented in the Search module.
- EF Core entities, configurations and migrations are completed.
- APIs have request validation and consistent error responses.
- Search fields are configuration-driven.
- Query construction uses approved fields and parameterized values.
- Tenant, branch and member authorization is enforced.
- Privacy and discoverability rules are tested.
- Profile and Member synchronization is reliable.
- Preference integration uses versioned preferences.
- Matching integration does not duplicate scoring logic.
- React UI handles loading, empty, error and success states.
- Saved searches and history are protected by ownership checks.
- Unit, integration and authorization tests pass.
- Performance is measured using representative data.
- Logs, metrics and indexing failure monitoring are available.
- API and integration documentation is updated.

## **19. Architecture decisions to finalize**

Before implementation, these are the main decisions worth locking down. I recommend the defaults below.

| Decision                | Recommended default                                 |
| ----------------------- | --------------------------------------------------- |
| Initial search engine   | PostgreSQL                                          |
| Search execution        | Synchronous for normal MVP searches                 |
| Search index            | Dedicated denormalized projection                   |
| Search synchronization  | Transactional outbox + background consumer          |
| Pagination              | Offset initially, cursor for large result sets      |
| Search result snapshot  | Only when needed for audit/reproducibility          |
| Saved preference search | Follow latest active preference version             |
| Manual filters          | Narrow preference search, never modify preferences  |
| Compatibility           | Matching brick owns calculation                     |
| Privacy enforcement     | Immediate eligibility check                         |
| Tenant visibility       | Explicit configurable sharing policy                |
| Search alerts           | Search identifies candidates; Notification delivers |

**One important architectural recommendation:** Search should be a query-oriented brick, not another owner of member biodata. Its central responsibility is to turn authorized, validated search criteria into an efficient candidate list. Keep that boundary strict and the module will remain maintainable as the platform expands.

Next, I can prepare the **05.Search Jira stories individually with detailed descriptions, technical tasks, API contracts and acceptance criteria**, following the same structure you can use directly in your `SCRUM` project.

## Project additions: cycle 1 (2026-12-12)

Added by lifecycle step 3 for cycle 1 ([cycle-1.md](../process/cycles/cycle-1.md)). Stories are in `jira/plan/backlog/11-search.json`.

Gender (section 2.2 lists Gender as a basic single-select filter). Project decision: in every search with a member context, the system sets the gender filter, and members cannot change it.

| Rule code | Rule | Story |
|-----------|------|-------|
| `search.gender_default_all_modes` | Member, Delegate, Matchmaker and System contexts get `GENDER = opposite of the member's published gender` in every mode, including saved-search alerts. | SRCH-34 |
| `search.gender_no_member_override` | A manual GENDER filter that differs is refused with `search.gender_locked`; the same value is accepted. Owner decision R-17 may allow an override later. | SRCH-34 |
| `search.gender_matchmaker_follows_member` | A matchmaker or system search for a member uses that member's gender. | SRCH-34 |
| `search.gender_staff_free` | Staff tenant searches (no member context) have no gender default. | SRCH-34 |
| `search.gender_required` | A member context without a Male or Female published gender is refused with `search.gender_required`. | SRCH-34 |
| `search.gender_filter_hidden_for_members` | The filters endpoint marks GENDER as locked for member contexts. | SRCH-34 |
| `search.activity_filter` | `ACTIVITY_LAST_ACTIVE`: active within 7, 30 or 90 days. | SRCH-35 |
| `search.activity_privacy` | For member contexts only Everyone or Members last-seen audiences count; other audiences are unknown and never match. | SRCH-35 |
| `search.activity_band_only` | Cards carry `activityBand` (ActiveThisWeek, ActiveThisMonth), never a timestamp; the Connections audience shows the band only to connected viewers. | SRCH-35 |
| `search.activity_refresh` | `LastActiveOn` and `ActivityAudience` in the projection are refreshed hourly, on `PrivacyPreferencesChanged` and nightly. | SRCH-35 |
| `search.activity_staff` | Staff tenant searches ignore the audience for the filter. | SRCH-35 |
| `search.exclude_contacted_default` | `excludeContacted` defaults to on for Member and Delegate contexts and off for Matchmaker contexts. | SRCH-36 |
| `search.exclude_contacted_statuses` | Contacted means open, accepted or declined interests in either direction, from `IInterestHistoryReader`. | SRCH-36 |
| `search.exclude_contacted_in_query` | Excluded ids are applied before paging. | SRCH-36 |
| `search.exclude_contacted_saved` | Saved searches store the option. | SRCH-36 |

New error codes: `search.gender_locked` (400), `search.gender_required` (400).
