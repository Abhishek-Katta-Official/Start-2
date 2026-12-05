# 08. Shortlist

Source: the detailed requirements document supplied by the product owner on 05 December 2026. Where it differs from CLAUDE.md (.NET 8, PostgreSQL, `/api/v1`, React web), CLAUDE.md wins; see [00-platform-baseline.md](00-platform-baseline.md) for the project adaptations.

# **08. Shortlist — Detailed System Requirements**

## **1. Purpose and scope**

The **Shortlist System** allows members to save and organize profiles they are interested in reviewing for potential marriage.

It acts as a private collection of potential matches, helping members remember, compare, categorize, and revisit candidates before deciding whether to express formal interest.

A shortlist is a personal decision-making tool. Adding a candidate to a shortlist must **not** automatically send an interest request, notify the candidate, or initiate a chat.

### **1.1 Position in the platform**

| Brick            | Responsibility                                                   |
| ---------------- | ---------------------------------------------------------------- |
| Member           | Owns the membership record                                       |
| Profile          | Owns matrimonial biodata                                         |
| Preferences      | Defines desired partner criteria                                 |
| Search           | Discovers candidate profiles                                     |
| Matching         | Calculates compatibility                                         |
| Interest         | Manages formal interest and responses                            |
| **Shortlist**    | Saves and organizes candidates privately                         |
| Chat             | Manages authorized conversations                                 |
| Privacy & Safety | Enforces blocks, consent, visibility and access restrictions     |
| Matchmaker       | Supports assigned members and assisted matchmaking               |
| Notification     | Delivers notifications when an authorized workflow requires them |

### **1.2 Example user journey**

1. A member searches for candidates.
2. The member finds a profile they want to review later.
3. They select **Add to Shortlist**.
4. They optionally choose a list, add a note, assign a priority, or add tags.
5. They revisit the shortlist later.
6. They compare candidates.
7. They may independently send an Interest Request through the Interest System.

## **Shortlist workflow**

**Search / Recommendations**

Discover candidate profiles

**Add to Shortlist**

Save privately without notifying the candidate

**Organize and Review**

Notes, tags, priorities, comparison and reminders

**Interest**

Send a formal request

**Archive**

Keep for reference

## **2. Core functional requirements**

### **2.1 Shortlist management**

A member should be able to:

- Create multiple named shortlists.
- Maintain one default shortlist called `My Shortlist`.
- Rename a shortlist.
- Add a description.
- Change its display order.
- Archive a shortlist.
- Restore an archived shortlist.
- Delete a shortlist subject to the configured deletion policy.
- View the number of candidates in each shortlist.
- View the last activity date.

Example:

| Shortlist             | Purpose                                |
| --------------------- | -------------------------------------- |
| My Shortlist          | Default saved candidates               |
| Priority Profiles     | Candidates to review first             |
| Family Review         | Candidates to discuss with family      |
| Need More Information | Candidates requiring further review    |
| Final Consideration   | Candidates under serious consideration |

These are examples, not mandatory predefined lists.

### **2.2 Add candidate to shortlist**

A member should be able to save a candidate from:

- Search results.
- Matching recommendations.
- Candidate profile details.
- Interest history.
- Matchmaker-assisted candidate discovery.

Required behaviour:

1. Verify that the candidate exists and is eligible for discovery.
2. Verify that the current user can manage the target shortlist.
3. Check that the candidate is not already present in that shortlist.
4. Create a shortlist item.
5. Store the source of the addition.
6. Record the actor and timestamp.
7. Return the updated shortlist item.

Possible addition sources:

- `SEARCH`
- `MATCHING`
- `PROFILE_VIEW`
- `INTEREST`
- `MATCHMAKER`
- `MANUAL`
- `IMPORT`

**Important:** Adding the same candidate to two different lists should be allowed. Adding the same candidate twice to the same list should be prevented.

### **2.3 Remove candidate**

The member should be able to remove a candidate from a shortlist.

Requirements:

- Removal must not affect the candidate's Profile.
- Removal must not withdraw an Interest Request.
- Removal must not close an Interest Connection.
- Removal must not block the candidate.
- The system should preserve activity history according to retention policy.
- The operation must be idempotent.

### **2.4 Candidate notes**

A member may add private notes to a shortlist item.

Examples:

- Family background looks suitable.
- Need to discuss education details with parents.
- Interested in checking horoscope compatibility.
- Need more information about current employment.

Requirements:

- Notes are private by default.
- Support create, edit and delete.
- Track author and modification timestamps.
- Support configurable maximum length.
- Do not expose notes to the shortlisted candidate.
- Do not expose notes to another member, family user or matchmaker unless explicit access is granted.
- Maintain audit history for note changes where required.

A note must not become part of the candidate's Profile or be used as a public profile field.

### **2.5 Tags and categories**

Members should be able to organize candidates using tags.

Example tags:

- `Family Approved`
- `Education`
- `Career`
- `Location`
- `Horoscope`
- `High Priority`
- `Review Later`

Requirements:

- Create custom tags.
- Rename tags.
- Delete tags.
- Assign multiple tags to a candidate.
- Remove individual tag assignments.
- Filter candidates by tags.
- Prevent duplicate tag names within the applicable owner scope, ignoring case.
- Support system-defined tags and member-created tags separately.

### **2.6 Priority and review status**

A member should be able to assign a priority to each shortlist item.

Suggested priority values:

| Priority | Meaning                    |
| -------- | -------------------------- |
| LOW      | Review later               |
| NORMAL   | Standard consideration     |
| HIGH     | Important candidate        |
| URGENT   | Review as soon as possible |

Suggested review statuses:

- `SAVED`
- `UNDER_REVIEW`
- `FAMILY_REVIEW`
- `NEED_MORE_INFORMATION`
- `IN_CONSIDERATION`
- `DECISION_PENDING`
- `NOT_INTERESTED`
- `ARCHIVED`

These are internal shortlist statuses. They must not be confused with Interest Request statuses such as `PENDING`, `ACCEPTED` or `DECLINED`.

### **2.7 Candidate comparison**

Members should be able to select multiple shortlisted candidates and compare their permitted profile information.

Suggested comparison fields:

- Age.
- Height.
- Education.
- Occupation.
- Employment type.
- Income range, if visible.
- Location.
- Family background.
- Religion/community, if visible and authorized.
- Lifestyle.
- Horoscope information, if visible and authorized.
- Profile completeness.
- Compatibility score, if provided by Matching.
- Interest status, if provided by Interest.

Rules:

1. Comparison supports a configurable maximum number of candidates.
2. All displayed values must respect Profile and Privacy & Safety permissions.
3. Missing or undisclosed information should display as `Not provided` or `Not available`, not be inferred.
4. Shortlist must not calculate compatibility.
5. Matching provides compatibility information through its API.
6. Comparison must not expose private information simply because the candidate is shortlisted.

### **2.8 Reminders**

Members may set reminders to review a candidate.

Examples:

- Review this profile tomorrow.
- Discuss with family this weekend.
- Revisit this candidate after receiving additional information.

Requirements:

- Create, update and cancel reminders.
- Support date, time and timezone.
- Support reminder reason.
- Track reminder status.
- Trigger Notification through the Notification System.
- Prevent duplicate reminder delivery.
- Mark reminders as completed or dismissed.
- Do not send reminders to the shortlisted candidate.

### **2.9 Shortlist sharing and delegated access**

Sharing must be an explicit feature, not an automatic consequence of family membership.

Potential use cases:

- A member shares a shortlist with a parent.
- A member grants a family representative access.
- A matchmaker reviews candidates for an assigned member.
- A member revokes previously granted access.

Access should be configurable by action:

| Permission      | Example                      |
| --------------- | ---------------------------- |
| VIEW            | See shortlist candidates     |
| ADD             | Add candidates               |
| REMOVE          | Remove candidates            |
| NOTE.VIEW       | Read private notes           |
| NOTE.MANAGE     | Create and edit notes        |
| TAG.MANAGE      | Manage tags                  |
| PRIORITY.MANAGE | Change priority              |
| REMINDER.MANAGE | Manage reminders             |
| SHARE           | Grant access to another user |

**Recommended default:** A family representative or matchmaker should not automatically see a member's shortlist or notes. Access requires explicit authorization or a valid, scoped delegation.

## **3. Data model and entities**

The Shortlist brick owns shortlist organization and candidate references. It must not copy complete candidate biodata into its own database.

### **3.1 Entity relationship overview**


### **3.2 Entity specifications**

#### **Entity 1:&#x20;**`Shortlist`

Represents a named collection owned by a member.

| Property        | Type              | Description                   |
| --------------- | ----------------- | ----------------------------- |
| Id              | UUID              | Primary key                   |
| OwnerMemberId   | UUID              | Member who owns the shortlist |
| Name            | string            | Shortlist name                |
| Description     | string?           | Optional description          |
| IsDefault       | bool              | Default shortlist indicator   |
| Status          | enum              | ACTIVE, ARCHIVED, DELETED     |
| DisplayOrder    | int               | User-defined order            |
| CreatedAt       | datetime          | Creation time                 |
| CreatedByUserId | UUID              | Actual creating user          |
| UpdatedAt       | datetime          | Last update                   |
| UpdatedByUserId | UUID              | Last modifying user           |
| RowVersion      | concurrency token | Optimistic concurrency        |

Constraints:

- One default active shortlist per owner.
- Shortlist name uniqueness within the owner, ignoring case, if configured.
- A member cannot own another member's shortlist.
- Deleting the default shortlist should either be prohibited or require designation of a replacement.
- Archiving a shortlist must not automatically delete its items.

#### **Entity 2:&#x20;**`ShortlistItem`

Represents one candidate saved in a particular shortlist.

| Property          | Type              | Description                                |
| ----------------- | ----------------- | ------------------------------------------ |
| Id                | UUID              | Primary key                                |
| ShortlistId       | UUID              | Parent shortlist                           |
| CandidateMemberId | UUID              | Reference to candidate Member              |
| Source            | enum              | Where the candidate was added from         |
| Priority          | enum              | LOW, NORMAL, HIGH, URGENT                  |
| ReviewStatus      | enum              | Internal review lifecycle                  |
| DisplayOrder      | int               | Candidate ordering                         |
| AddedAt           | datetime          | Addition time                              |
| AddedByUserId     | UUID              | Actual actor                               |
| UpdatedAt         | datetime          | Last update                                |
| RemovedAt         | datetime?         | Removal timestamp, if soft removal is used |
| RowVersion        | concurrency token | Concurrency control                        |

Constraints:

- Unique active `(ShortlistId, CandidateMemberId)`.
- Owner and candidate must be different members.
- Candidate must be valid and discoverable at the time of addition.
- Candidate information is fetched from Profile, not duplicated here.
- The same candidate can exist in different shortlists.

#### **Entity 3:&#x20;**`ShortlistNote`

Stores private notes against a shortlist item.

| Property        | Type     | Description                    |
| --------------- | -------- | ------------------------------ |
| Id              | UUID     | Primary key                    |
| ShortlistItemId | UUID     | Related item                   |
| AuthorUserId    | UUID     | User who wrote the note        |
| AuthorMemberId  | UUID?    | Member represented by the user |
| NoteText        | text     | Note content                   |
| CreatedAt       | datetime | Creation time                  |
| UpdatedAt       | datetime | Last update                    |
| IsDeleted       | bool     | Soft-delete indicator          |

A note must be accessible only to the owner and explicitly authorized users with `NOTE.VIEW`.

For an MVP, use one or multiple notes per shortlist item. I recommend multiple notes so that family discussions and later updates do not overwrite earlier observations.

#### **Entity 4:&#x20;**`ShortlistTag`

Stores reusable tags belonging to a member.

| Property        | Type     | Description            |
| --------------- | -------- | ---------------------- |
| Id              | UUID     | Primary key            |
| OwnerMemberId   | UUID     | Tag owner              |
| Name            | string   | Tag name               |
| Description     | string?  | Optional explanation   |
| Color           | string?  | UI display color       |
| IsSystemDefined | bool     | System or user-created |
| CreatedAt       | datetime | Creation time          |

#### **Entity 5:&#x20;**`ShortlistItemTag`

Many-to-many association between a shortlist item and a tag.

| Property         | Type     |
| ---------------- | -------- |
| ShortlistItemId  | UUID     |
| TagId            | UUID     |
| AssignedAt       | datetime |
| AssignedByUserId | UUID     |

Unique constraint: `(ShortlistItemId, TagId)`.

#### **Entity 6:&#x20;**`ShortlistReminder`

| Property                | Type      | Description                                              |
| ----------------------- | --------- | -------------------------------------------------------- |
| Id                      | UUID      | Primary key                                              |
| ShortlistItemId         | UUID      | Related candidate                                        |
| OwnerMemberId           | UUID      | Reminder owner                                           |
| ReminderType            | enum      | REVIEW, FAMILY_DISCUSSION, FOLLOW_UP, CUSTOM             |
| Title                   | string    | Reminder title                                           |
| Description             | string?   | Optional details                                         |
| RemindAtUtc             | datetime  | Scheduled time                                           |
| TimeZoneId              | string    | Owner's timezone                                         |
| Status                  | enum      | SCHEDULED, SENT, COMPLETED, DISMISSED, CANCELLED, FAILED |
| NotificationReferenceId | UUID?     | Notification integration reference                       |
| CreatedAt               | datetime  | Creation time                                            |
| CompletedAt             | datetime? | Completion time                                          |

#### **Entity 7:&#x20;**`ShortlistAccessGrant`

Controls explicit access to a shortlist.

| Property        | Type              | Description              |
| --------------- | ----------------- | ------------------------ |
| Id              | UUID              | Primary key              |
| ShortlistId     | UUID              | Shared shortlist         |
| GranteeUserId   | UUID              | User receiving access    |
| GranteeMemberId | UUID?             | Member represented       |
| Permissions     | JSON/relationship | Granted actions          |
| GrantedByUserId | UUID              | Granting actor           |
| GrantedAt       | datetime          | Grant time               |
| ExpiresAt       | datetime?         | Optional expiry          |
| RevokedAt       | datetime?         | Revocation time          |
| Status          | enum              | ACTIVE, EXPIRED, REVOKED |

Store permissions as structured values, not arbitrary executable JSON.

#### **Entity 8:&#x20;**`ShortlistActivity`

Append-only activity history.

Possible actions:

- `SHORTLIST_CREATED`
- `SHORTLIST_UPDATED`
- `SHORTLIST_ARCHIVED`
- `SHORTLIST_RESTORED`
- `CANDIDATE_ADDED`
- `CANDIDATE_REMOVED`
- `PRIORITY_CHANGED`
- `REVIEW_STATUS_CHANGED`
- `NOTE_CREATED`
- `NOTE_UPDATED`
- `NOTE_DELETED`
- `TAG_ASSIGNED`
- `TAG_REMOVED`
- `REMINDER_CREATED`
- `REMINDER_COMPLETED`
- `ACCESS_GRANTED`
- `ACCESS_REVOKED`

Suggested fields:

`Id`, `ShortlistId`, `ShortlistItemId`, `ActorUserId`, `ActorMemberId`, `Action`, `OldValueJson`, `NewValueJson`, `Reason`, `CorrelationId`, `CreatedAt`.

### **3.3 Additional configuration entities**

| Entity                          | Responsibility                                    |
| ------------------------------- | ------------------------------------------------- |
| `ShortlistConfiguration`        | Platform, tenant and branch settings              |
| `ShortlistConfigurationVersion` | Configuration history and publishing              |
| `ShortlistTagDefinition`        | Optional system-wide tag definitions              |
| `ShortlistAudit`                | Security and administrative audit records         |
| `ShortlistImportJob`            | Optional bulk import tracking for future versions |

Avoid creating a separate copy of candidate profile data, preferences or matching results. Store references and retrieve authorized data through the owning bricks.

## **4. Business rules and validation**

### **4.1 Create shortlist**

1. Validate member status and ownership.
2. Validate permission to create a shortlist.
3. Check maximum shortlist count.
4. Validate name and description.
5. Create the shortlist.
6. Record actor and timestamp.
7. Return the new shortlist.

If the member has no shortlist, the system should create a default shortlist during onboarding or on first use.

### **4.2 Add candidate**

```
AddCandidate(ownerMemberId, shortlistId, candidateMemberId)

1. Validate owner membership.
2. Validate shortlist ownership/access.
3. Validate candidate exists.
4. Reject if ownerMemberId == candidateMemberId.
5. Validate candidate discoverability.
6. Check Privacy & Safety restrictions.
7. Check duplicate item in the same shortlist.
8. Check subscription or product limits.
9. Create ShortlistItem.
10. Record source and actor.
11. Write activity and outbox event.
12. Return the saved item.
```

If the candidate is already saved in the selected shortlist, return the existing item or a stable `CANDIDATE_ALREADY_SHORTLISTED` response. Do not create duplicates.

### **4.3 Candidate visibility changes**

A candidate may later:

- Deactivate their membership.
- Suspend their account.
- Hide their profile.
- Change profile visibility.
- Block the shortlist owner.
- Request deletion of their account.
- Become unavailable under platform policy.

The shortlist item should not override those restrictions.

Recommended behaviour:

- Retain the internal reference as permitted by retention policy.
- Display a generic unavailable state.
- Do not reveal whether a block, deletion, suspension or privacy change caused the restriction.
- Do not include restricted candidate details in comparison or exports.
- Allow removal of the unavailable item.

### **4.4 Candidate already in another shortlist**

A candidate can be saved in multiple lists.

Example:

```
My Shortlist
    Candidate A
    Candidate B

Family Review
    Candidate A
    Candidate C

Final Consideration
    Candidate A
```

The candidate is stored once per shortlist, not once globally per owner.

### **4.5 Removing a candidate**

When a candidate is removed:

- Verify item ownership or delegated `REMOVE` permission.
- Mark the item removed or delete it according to the retention policy.
- Cancel pending reminders for that item.
- Preserve permitted activity history.
- Do not change Interest or Chat data.
- Do not notify the candidate.

### **4.6 Archiving and deleting a shortlist**

**Archive:**

- Prevent ordinary additions and modifications.
- Retain items and permitted notes.
- Allow restoration by the owner.
- Define whether reminders remain active; recommended behaviour is to cancel them when archived.

**Delete:**

- Require owner authorization.
- Apply retention policy to items, notes and activity.
- Revoke all access grants.
- Cancel reminders.
- Preserve required audit records.
- Ensure no other brick's data is deleted.

### **4.7 Notes and privacy**

- Notes are never part of public Profile data.
- Notes must not be indexed by Search.
- Notes must not be passed to Matching.
- Notes must not appear in candidate-facing APIs.
- Access must be checked on every read and update.
- Audit records should avoid storing unnecessary sensitive note content.

### **4.8 Reminder execution**

Use a background worker:

```
Scheduled reminder
       |
       v
Check reminder status
       |
       v
Check owner and shortlist access
       |
       v
Check reminder time and timezone
       |
       v
Create Notification command
       |
       v
Record delivery result
       |
       v
Mark reminder SENT
```

The worker must be idempotent. If it retries, it must not send duplicate notifications.

### **4.9 Candidate comparison**

The backend should accept candidate item IDs, resolve their Member references, and retrieve permitted profile data.

It should:

- Enforce maximum candidate count.
- Check access for every candidate.
- Return only permitted fields.
- Return missing values explicitly.
- Include Matching score only when the Matching System has supplied an authorized result.
- Include Interest status only when authorized and relevant.
- Avoid returning private notes unless the requesting user has note access.

## **5. APIs — ASP.NET Core Web API**

Base route:

`/api/v1/shortlists`

### **5.1 Shortlist management**

| Method | Endpoint                 | Purpose                         |
| ------ | ------------------------ | ------------------------------- |
| POST   | `/`                      | Create shortlist                |
| GET    | `/`                      | Get current member's shortlists |
| GET    | `/{shortlistId}`         | Get shortlist details           |
| PUT    | `/{shortlistId}`         | Update shortlist                |
| DELETE | `/{shortlistId}`         | Delete shortlist                |
| POST   | `/{shortlistId}/archive` | Archive                         |
| POST   | `/{shortlistId}/restore` | Restore                         |
| PUT    | `/reorder`               | Reorder shortlists              |

### **5.2 Candidate management**

| Method | Endpoint                   | Purpose                      |
| ------ | -------------------------- | ---------------------------- |
| POST   | `/{shortlistId}/items`     | Add candidate                |
| GET    | `/{shortlistId}/items`     | Get shortlist candidates     |
| GET    | `/items/{itemId}`          | Get shortlist item           |
| PUT    | `/items/{itemId}`          | Update priority/status/order |
| DELETE | `/items/{itemId}`          | Remove candidate             |
| POST   | `/items/reorder`           | Reorder candidates           |
| GET    | `/items/{itemId}/activity` | Get item history             |

### **5.3 Notes**

| Method | Endpoint                | Purpose     |
| ------ | ----------------------- | ----------- |
| POST   | `/items/{itemId}/notes` | Create note |
| GET    | `/items/{itemId}/notes` | List notes  |
| PUT    | `/notes/{noteId}`       | Update note |
| DELETE | `/notes/{noteId}`       | Delete note |

### **5.4 Tags**

| Method | Endpoint                       | Purpose         |
| ------ | ------------------------------ | --------------- |
| POST   | `/tags`                        | Create tag      |
| GET    | `/tags`                        | Get member tags |
| PUT    | `/tags/{tagId}`                | Update tag      |
| DELETE | `/tags/{tagId}`                | Delete tag      |
| POST   | `/items/{itemId}/tags/{tagId}` | Assign tag      |
| DELETE | `/items/{itemId}/tags/{tagId}` | Remove tag      |

### **5.5 Comparison**

| Method | Endpoint          | Purpose                         |
| ------ | ----------------- | ------------------------------- |
| POST   | `/compare`        | Compare selected candidates     |
| GET    | `/compare/fields` | Get available comparison fields |

Example request:

```
{
  "shortlistItemIds": [
    "item-id-1",
    "item-id-2",
    "item-id-3"
  ]
}
```

The response should contain a permitted field matrix and the corresponding values, not unrestricted Profile records.

### **5.6 Reminders**

| Method | Endpoint                           | Purpose           |
| ------ | ---------------------------------- | ----------------- |
| POST   | `/items/{itemId}/reminders`        | Create reminder   |
| GET    | `/reminders`                       | Get reminders     |
| PUT    | `/reminders/{reminderId}`          | Update reminder   |
| POST   | `/reminders/{reminderId}/complete` | Complete reminder |
| POST   | `/reminders/{reminderId}/dismiss`  | Dismiss reminder  |
| DELETE | `/reminders/{reminderId}`          | Cancel reminder   |

### **5.7 Sharing and access**

| Method | Endpoint                       | Purpose                |
| ------ | ------------------------------ | ---------------------- |
| POST   | `/{shortlistId}/access-grants` | Grant access           |
| GET    | `/{shortlistId}/access-grants` | List grants            |
| PUT    | `/access-grants/{grantId}`     | Update permissions     |
| DELETE | `/access-grants/{grantId}`     | Revoke access          |
| GET    | `/shared-with-me`              | List shared shortlists |

### **5.8 Example add-candidate payload**

```
{
  "candidateMemberId": "candidate-member-id",
  "source": "SEARCH",
  "priority": "HIGH",
  "reviewStatus": "SAVED"
}
```

The owner member ID should normally be derived from the authenticated and authorized context rather than trusted from the request body.

### **5.9 Example response**

```
{
  "id": "shortlist-item-id",
  "shortlistId": "shortlist-id",
  "candidateMemberId": "candidate-member-id",
  "source": "SEARCH",
  "priority": "HIGH",
  "reviewStatus": "SAVED",
  "addedAt": "2026-12-05T10:00:00Z",
  "isAlreadySaved": false
}
```

### **5.10 Error codes**

| Code                            | Meaning                                     |
| ------------------------------- | ------------------------------------------- |
| `SHORTLIST_NOT_FOUND`           | Shortlist does not exist or is inaccessible |
| `SHORTLIST_LIMIT_REACHED`       | Maximum shortlist count reached             |
| `SHORTLIST_ITEM_LIMIT_REACHED`  | Maximum candidates reached                  |
| `CANDIDATE_NOT_FOUND`           | Candidate unavailable                       |
| `CANNOT_SHORTLIST_SELF`         | Owner cannot shortlist themselves           |
| `CANDIDATE_ALREADY_SHORTLISTED` | Candidate already exists in this list       |
| `CANDIDATE_NOT_DISCOVERABLE`    | Candidate cannot be added                   |
| `SHORTLIST_ACCESS_DENIED`       | Insufficient permission                     |
| `SHORTLIST_ARCHIVED`            | Shortlist is archived                       |
| `NOTE_LIMIT_EXCEEDED`           | Note length or count exceeded               |
| `INVALID_REMINDER_DATE`         | Invalid reminder date                       |
| `INVALID_COMPARISON_COUNT`      | Too many candidates selected                |
| `CONCURRENCY_CONFLICT`          | Concurrent modification conflict            |

## **6. Frontend requirements — React + TypeScript**

Suggested folder structure:

```
08.Shortlist/
├── api/
│   ├── shortlistApi.ts
│   ├── shortlistItemApi.ts
│   ├── shortlistNoteApi.ts
│   ├── shortlistTagApi.ts
│   └── shortlistReminderApi.ts
├── components/
│   ├── ShortlistCard.tsx
│   ├── ShortlistSelector.tsx
│   ├── ShortlistCandidateCard.tsx
│   ├── ShortlistFilters.tsx
│   ├── ShortlistNotes.tsx
│   ├── ShortlistTags.tsx
│   ├── ShortlistPriority.tsx
│   ├── ShortlistStatus.tsx
│   ├── CandidateCompareTable.tsx
│   └── ShortlistReminderDialog.tsx
├── hooks/
│   ├── useShortlists.ts
│   ├── useShortlistItems.ts
│   ├── useShortlistNotes.ts
│   ├── useShortlistTags.ts
│   └── useShortlistReminders.ts
├── pages/
│   ├── ShortlistDashboardPage.tsx
│   ├── ShortlistDetailsPage.tsx
│   ├── ShortlistCandidateDetailsPage.tsx
│   ├── ShortlistComparePage.tsx
│   ├── ShortlistSharedPage.tsx
│   └── ShortlistSettingsPage.tsx
├── types/
│   ├── shortlist.types.ts
│   └── shortlist.enums.ts
└── utils/
    ├── shortlistPermissions.ts
    └── shortlistMappers.ts
```

### **6.1 Shortlist dashboard**

(illustration: Buy PHP Lite Matrimonial Script | Narjis Infotech)

[narjisinfotech.com](https://www.narjisinfotech.com/matrimonial-script?utm_source=chatgpt.com)

The dashboard should show:

- All active shortlists.
- Candidate count per shortlist.
- Last activity.
- Shortlist name and description.
- Create shortlist action.
- Archive and restore actions.
- Shared shortlists, where applicable.

### **6.2 Shortlist details page**

(illustration: HoneyBee | AI-enabled Software for Matchmakers)

[withhoneybee.com](https://withhoneybee.com/?utm_source=chatgpt.com)

Each candidate card should support:

- Permitted profile photo and basic profile details.
- Profile completion indicator, if available.
- Compatibility score, if available and authorized.
- Priority.
- Review status.
- Tags.
- Add/edit notes.
- Remove from shortlist.
- View profile.
- Select for comparison.
- View relevant Interest status, if authorized.

Use pagination or infinite scrolling. Do not load every candidate and every profile detail at once.

### **6.3 Add to shortlist interaction**

When a member selects the bookmark icon:

1. Show the available active shortlists.
2. Allow selection of one shortlist.
3. Offer an optional priority.
4. Save through the API.
5. Update the candidate card's saved state.
6. Show a success or duplicate-state message.

Do not send an Interest Request from this interaction.

### **6.4 Filters and sorting**

Filters:

- Tags.
- Priority.
- Review status.
- Added date range.
- Candidate age range, subject to permitted profile data.
- Location, subject to permitted profile data.
- Compatibility score, if provided.
- Interest status, if authorized.

Sorting:

- Recently added.
- Oldest added.
- Recently updated.
- Priority.
- Name or member number, only where permitted.
- Compatibility score, if supplied.

### **6.5 Candidate comparison page**

Display a comparison table with candidates as columns and fields as rows.

Include:

- A configurable selection limit.
- Clear treatment of missing information.
- Privacy-aware fields.
- Links to the original profiles.
- A way to remove a candidate from the comparison selection.
- No private notes visible to unauthorized users.

### **6.6 State management**

Use React Query for server state.

Recommended query keys:

```
["shortlists"]
["shortlist", shortlistId]
["shortlist-items", shortlistId, filters]
["shortlist-item", itemId]
["shortlist-notes", itemId]
["shortlist-tags"]
["shortlist-reminders"]
["shared-shortlists"]
```

Implementation rules:

- Use optimistic updates only where rollback is safe.
- Invalidate relevant queries after mutations.
- Handle duplicate submissions.
- Respect server-returned permissions.
- Never treat hidden frontend buttons as a substitute for backend authorization.
- Handle loading, empty, error and unavailable-profile states.
- Provide accessible controls and confirmation for destructive actions.

## **7. Property-level configuration**

This is important because the platform will support multiple tenants, branches and different service packages.

Shortlist behaviour should be configurable without changing application code.

### **7.1 Configuration hierarchy**

```
Platform Configuration
        |
        v
Tenant Configuration
        |
        v
Branch Configuration
```

A lower level can override permitted business settings but cannot weaken platform security, privacy or authorization rules.

### **7.2 Configuration properties**

| Property                     | Type     | Description                              |
| ---------------------------- | -------- | ---------------------------------------- |
| `EnableShortlist`            | bool     | Enable/disable the feature               |
| `MaxShortlistsPerMember`     | int      | Maximum active lists                     |
| `MaxCandidatesPerShortlist`  | int      | Maximum items per list                   |
| `AllowCustomShortlistName`   | bool     | Allow custom names                       |
| `AllowShortlistDescription`  | bool     | Enable descriptions                      |
| `MaxShortlistNameLength`     | int      | Name length                              |
| `MaxDescriptionLength`       | int      | Description length                       |
| `AllowNotes`                 | bool     | Enable private notes                     |
| `MaxNotesPerCandidate`       | int      | Maximum notes                            |
| `MaxNoteLength`              | int      | Maximum note length                      |
| `AllowCustomTags`            | bool     | Allow member-created tags                |
| `MaxTagsPerMember`           | int      | Maximum tags                             |
| `MaxTagsPerCandidate`        | int      | Maximum assigned tags                    |
| `AllowPriority`              | bool     | Enable priorities                        |
| `AllowReviewStatus`          | bool     | Enable review statuses                   |
| `AllowCandidateComparison`   | bool     | Enable comparison                        |
| `MaxCandidatesForComparison` | int      | Comparison limit                         |
| `AllowReminders`             | bool     | Enable reminders                         |
| `MaxRemindersPerCandidate`   | int      | Reminder limit                           |
| `AllowShortlistSharing`      | bool     | Enable sharing                           |
| `AllowMatchmakerAccess`      | bool     | Allow scoped matchmaker access           |
| `MaxSharedUsers`             | int      | Sharing limit                            |
| `AllowCandidateExport`       | bool     | Enable export, if privacy policy permits |
| `ShortlistRetentionDays`     | int?     | Optional retention policy                |
| `ConfigurationVersion`       | int      | Published configuration version          |
| `EffectiveFrom`              | datetime | Effective date                           |

### **7.3 Example tenant configurations**

| Configuration            | Basic package | Premium package |
| ------------------------ | ------------- | --------------- |
| Active shortlists        | 3             | 20              |
| Candidates per shortlist | 50            | 500             |
| Notes                    | Yes           | Yes             |
| Custom tags              | Limited       | Yes             |
| Comparison               | Up to 3       | Up to 10        |
| Reminders                | Limited       | Yes             |
| Sharing                  | No            | Configurable    |

These are illustrative package settings, not final commercial limits. Subscription entitlements should remain owned by the Subscription brick. Shortlist should ask Subscription whether a requested operation is allowed rather than maintain its own subscription rules.

### **7.4 Configuration administration**

Admin screens should support:

- View effective configuration.
- Compare platform, tenant and branch values.
- Override permitted properties.
- Preview member-facing behaviour.
- Validate configuration.
- Publish a configuration version.
- Schedule future effective dates.
- Roll back by publishing a new version.

Do not silently change existing member data when a configuration is reduced. For example, reducing the maximum number of shortlists from 10 to 5 should not delete the other five lists. Prevent additional creation and provide an appropriate migration or archival workflow.

## **8. Permissions and authorization**

Use permission-based authorization, combined with resource ownership and tenant/branch scope.

### **8.1 Suggested permissions**

| Permission                    | Purpose                           |
| ----------------------------- | --------------------------------- |
| `SHORTLIST.VIEW.OWN`          | View own shortlists               |
| `SHORTLIST.CREATE`            | Create shortlist                  |
| `SHORTLIST.UPDATE`            | Update shortlist                  |
| `SHORTLIST.DELETE`            | Delete shortlist                  |
| `SHORTLIST.ARCHIVE`           | Archive shortlist                 |
| `SHORTLIST.RESTORE`           | Restore shortlist                 |
| `SHORTLIST.ITEM.ADD`          | Add candidate                     |
| `SHORTLIST.ITEM.REMOVE`       | Remove candidate                  |
| `SHORTLIST.ITEM.UPDATE`       | Update priority/status/order      |
| `SHORTLIST.NOTE.VIEW`         | View notes                        |
| `SHORTLIST.NOTE.CREATE`       | Create notes                      |
| `SHORTLIST.NOTE.UPDATE`       | Update notes                      |
| `SHORTLIST.NOTE.DELETE`       | Delete notes                      |
| `SHORTLIST.TAG.MANAGE`        | Manage tags                       |
| `SHORTLIST.COMPARE`           | Compare candidates                |
| `SHORTLIST.REMINDER.MANAGE`   | Manage reminders                  |
| `SHORTLIST.SHARE`             | Share shortlist                   |
| `SHORTLIST.SHARED.VIEW`       | View shared shortlist             |
| `SHORTLIST.ACCESS.MANAGE`     | Manage access grants              |
| `SHORTLIST.MATCHMAKER.VIEW`   | View assigned member's shortlist  |
| `SHORTLIST.MATCHMAKER.MANAGE` | Manage shortlist under delegation |
| `SHORTLIST.CONFIG.VIEW`       | View configuration                |
| `SHORTLIST.CONFIG.MANAGE`     | Manage configuration              |
| `SHORTLIST.CONFIG.PUBLISH`    | Publish configuration             |
| `SHORTLIST.AUDIT.VIEW`        | View audit information            |

### **8.2 Role examples**

| Role            | Expected access                                       |
| --------------- | ----------------------------------------------------- |
| Member          | Own shortlist                                         |
| Parent/Guardian | Only explicitly delegated actions                     |
| Matchmaker      | Assigned member's explicitly authorized shortlist     |
| Branch Admin    | Operationally scoped access only when authorized      |
| Tenant Admin    | Tenant configuration and permitted operational access |
| Platform Admin  | Platform-level configuration and authorized audit     |

A tenant administrator should not automatically receive access to private notes just because the member belongs to that tenant.

## **9. Integration with other bricks**

Shortlist should communicate through application interfaces and integration events. It should not directly modify another brick's tables.

| Brick            | Integration                                  | Responsibility                       |
| ---------------- | -------------------------------------------- | ------------------------------------ |
| Member           | Read membership status and ownership         | Validate owner and candidate         |
| Profile          | Read permitted profile summary               | Display candidate information        |
| Search           | Receive candidate reference and source       | Save discovered candidates           |
| Matching         | Retrieve authorized compatibility results    | Display scores, never calculate them |
| Preferences      | No direct write integration                  | Preferences remain independent       |
| Interest         | Read relevant interest status                | Display relationship context         |
| Chat             | No direct write integration                  | Shortlisting does not authorize chat |
| Privacy & Safety | Validate blocks, visibility and restrictions | Enforce access rules                 |
| Subscription     | Check feature entitlements and limits        | Enforce purchased package            |
| Notification     | Schedule reminder delivery                   | Deliver owner reminders              |
| Matchmaker       | Validate assignments and delegation          | Authorized assisted workflows        |
| Reporting        | Publish approved activity events             | Operational analytics                |
| Admin            | Read published configurations                | Configuration management             |

### **9.1 Integration events**

Recommended events:

```
ShortlistCreated
ShortlistUpdated
ShortlistArchived
ShortlistRestored

CandidateAddedToShortlist
CandidateRemovedFromShortlist

ShortlistPriorityChanged
ShortlistReviewStatusChanged

ShortlistNoteCreated
ShortlistNoteUpdated
ShortlistNoteDeleted

ShortlistReminderScheduled
ShortlistReminderDue
ShortlistReminderCompleted

ShortlistAccessGranted
ShortlistAccessRevoked
```

Events should contain minimal information.

Example:

```
{
  "eventId": "event-id",
  "eventType": "CandidateAddedToShortlist",
  "occurredAt": "2026-12-05T10:00:00Z",
  "ownerMemberId": "owner-member-id",
  "shortlistId": "shortlist-id",
  "shortlistItemId": "item-id",
  "candidateMemberId": "candidate-member-id",
  "source": "SEARCH",
  "actorUserId": "user-id",
  "tenantId": "tenant-id",
  "correlationId": "correlation-id"
}
```

Do not include private notes, sensitive Profile fields or private candidate information in integration events.

Use the transactional outbox pattern so database changes and event publication remain reliable.

### **9.2 Important integration scenarios**

**Scenario A — Candidate added from Search**

```
Search
  |
  | Candidate reference
  v
Shortlist API
  |
  | Validate access and visibility
  v
Shortlist database
  |
  | Save item + activity + outbox
  v
Shortlist response
```

**Scenario B — Candidate becomes unavailable**

```
Privacy & Safety / Member
  |
  | Visibility or membership change event
  v
Shortlist integration handler
  |
  | Update availability projection or invalidate cache
  v
Member sees generic unavailable candidate
```

**Scenario C — Member sends an Interest Request**

```
Shortlist
  |
  | Member opens candidate profile
  v
Interest
  |
  | Send formal Interest Request
  v
Interest lifecycle
```

The candidate's shortlist item remains independent. Sending an Interest Request must not automatically remove the candidate from the shortlist.

**Scenario D — Reminder delivery**

```
Shortlist reminder worker
  |
  | Reminder due
  v
Notification
  |
  | Deliver reminder to shortlist owner
  v
Reminder status updated
```

## **10. Security, privacy and data protection**

Shortlist contains information about a member's private matrimonial decision-making. Notes, tags and candidate selections may reveal personal preferences and should be treated as private data.

### **10.1 Required controls**

1. Enforce owner-level authorization on every request.
2. Enforce delegated access at action level.
3. Validate tenant and branch context where applicable.
4. Never expose private shortlist notes through public APIs.
5. Never expose shortlist membership to the candidate.
6. Respect candidate blocks and profile visibility restrictions.
7. Avoid exposing the reason a candidate is unavailable.
8. Encrypt data in transit and at rest.
9. Apply appropriate access logging and audit retention.
10. Rate-limit bulk operations and repeated candidate additions.
11. Prevent IDOR vulnerabilities by validating every referenced resource.
12. Use secure session and token handling.

### **10.2 Sensitive-data treatment**

| Data                       | Recommended classification |
| -------------------------- | -------------------------- |
| Shortlist name             | Private user data          |
| Candidate reference        | Private relationship data  |
| Private notes              | Confidential user data     |
| Tags                       | Private user data          |
| Priority and review status | Private user data          |
| Reminder details           | Private user data          |
| Sharing grants             | Access-control data        |
| Activity history           | Audit data                 |

### **10.3 Data deletion**

When an owner requests deletion:

- Apply the platform's deletion and retention policies.
- Remove or anonymize shortlist records where required.
- Revoke sharing permissions.
- Cancel pending reminders.
- Handle notes and tags according to the same retention policy.
- Preserve legally required audit information where applicable.

When a candidate requests deletion, Shortlist must follow the Member and Privacy & Safety deletion workflow. It must not retain identifiable candidate information indefinitely simply because another member previously shortlisted them.

## **11. Non-functional requirements**

| Area            | Requirement                                                        |
| --------------- | ------------------------------------------------------------------ |
| Performance     | Shortlist list retrieval P95 under 300 ms under normal target load |
| Performance     | Add/remove candidate P95 under 500 ms                              |
| Performance     | Notes and tag operations P95 under 400 ms                          |
| Performance     | Comparison P95 under 1.5 seconds for configured maximum candidates |
| Scalability     | Support increasing tenant and member volumes                       |
| Reliability     | Idempotent add/remove and reminder processing                      |
| Availability    | Target 99.9% monthly availability                                  |
| Security        | Resource ownership and permission checks on every operation        |
| Privacy         | No unauthorized disclosure through search, comparison or exports   |
| Audit           | Track important state changes                                      |
| Concurrency     | Optimistic concurrency for shortlist updates                       |
| Maintainability | Keep business rules inside the Shortlist application layer         |
| Observability   | Correlation IDs, structured logs and operational metrics           |
| Accessibility   | Keyboard navigation and accessible controls                        |
| Localization    | Support timezone-aware reminders and localized labels              |

### **11.1 Database indexing**

Recommended indexes:

```
CREATE INDEX IX_Shortlist_Owner_Status
ON Shortlists (OwnerMemberId, Status);

CREATE UNIQUE INDEX UX_Shortlist_Default
ON Shortlists (OwnerMemberId)
WHERE IsDefault = TRUE AND Status = 'ACTIVE';

CREATE UNIQUE INDEX UX_ShortlistItem_ActiveCandidate
ON ShortlistItems (ShortlistId, CandidateMemberId)
WHERE RemovedAt IS NULL;

CREATE INDEX IX_ShortlistItem_Shortlist_Order
ON ShortlistItems (ShortlistId, DisplayOrder);

CREATE INDEX IX_ShortlistItem_Candidate
ON ShortlistItems (CandidateMemberId);

CREATE INDEX IX_ShortlistReminder_Due
ON ShortlistReminders (Status, RemindAtUtc);

CREATE INDEX IX_ShortlistAccessGrant_Grantee
ON ShortlistAccessGrants (GranteeUserId, Status);

CREATE INDEX IX_ShortlistActivity_Owner_Time
ON ShortlistActivities (ShortlistId, CreatedAt);
```

Use indexes that match the actual database and query patterns. For PostgreSQL, partial indexes are particularly useful for active records. Confirm the exact migration syntax and enum mapping during implementation.

## **12. Acceptance criteria and test scenarios**

The following are proposed acceptance criteria for the Shortlist MVP and subsequent capabilities.

| ID     | Scenario                          | Expected result                                   |
| ------ | --------------------------------- | ------------------------------------------------- |
| SH-001 | Create a shortlist                | Active shortlist is created                       |
| SH-002 | Create default shortlist          | Only one active default exists per owner          |
| SH-003 | Create duplicate name             | Enforce configured name policy                    |
| SH-004 | Exceed shortlist limit            | Request rejected with stable error                |
| SH-005 | Add valid candidate               | Candidate is saved                                |
| SH-006 | Add same candidate twice          | Duplicate prevented                               |
| SH-007 | Add candidate to another list     | Allowed                                           |
| SH-008 | Add own member profile            | Rejected                                          |
| SH-009 | Add unavailable candidate         | Rejected or marked unavailable per policy         |
| SH-010 | Add candidate from Search         | Source recorded correctly                         |
| SH-011 | Remove candidate                  | Item removed without affecting Interest           |
| SH-012 | Archive shortlist                 | List becomes read-only                            |
| SH-013 | Restore shortlist                 | List becomes active                               |
| SH-014 | Delete shortlist                  | Retention and access policies applied             |
| SH-015 | Create private note               | Authorized owner can view it                      |
| SH-016 | Another member reads note         | Access denied                                     |
| SH-017 | Update note                       | Authorized update succeeds and is audited         |
| SH-018 | Delete note                       | Note is removed according to policy               |
| SH-019 | Create custom tag                 | Tag is created                                    |
| SH-020 | Assign duplicate tag              | Duplicate assignment prevented                    |
| SH-021 | Filter by tag                     | Correct candidates returned                       |
| SH-022 | Update priority                   | New priority is persisted                         |
| SH-023 | Update review status              | Valid transition is persisted                     |
| SH-024 | Compare candidates                | Only authorized fields returned                   |
| SH-025 | Compare too many candidates       | Request rejected                                  |
| SH-026 | Candidate field is undisclosed    | No value is inferred                              |
| SH-027 | Create reminder                   | Reminder is scheduled                             |
| SH-028 | Reminder worker retries           | Duplicate notification is prevented               |
| SH-029 | Archive list with reminders       | Reminders cancelled according to policy           |
| SH-030 | Grant sharing access              | Only granted actions are permitted                |
| SH-031 | Revoke sharing access             | Access is immediately denied                      |
| SH-032 | Matchmaker access                 | Only assigned and authorized shortlist is visible |
| SH-033 | Tenant isolation                  | Cross-tenant access prevented                     |
| SH-034 | Candidate blocks owner            | Restricted candidate information is hidden        |
| SH-035 | Member loses entitlement          | New restricted operations are prevented           |
| SH-036 | Concurrent item updates           | Conflicts handled safely                          |
| SH-037 | Notification failure              | Reminder delivery can retry                       |
| SH-038 | Candidate sends Interest response | Shortlist remains independent                     |
| SH-039 | Candidate becomes unavailable     | Generic unavailable state displayed               |
| SH-040 | Owner requests deletion           | Data handled according to retention policy        |

### **12.1 Important edge cases**

These should have explicit tests:

- Candidate added while another request is adding the same candidate.
- Shortlist archived while a reminder is due.
- Shortlist deleted while another user has a sharing grant.
- Matchmaker assignment expires while a shortlist page is open.
- Parent's delegated permission is revoked during an update.
- Candidate blocks the owner after being shortlisted.
- Candidate changes profile visibility after being shortlisted.
- Owner's subscription expires with more items than the new limit.
- Reminder worker publishes an event but fails before marking it sent.
- Owner removes a candidate while a note is being updated.
- Two users reorder the same shortlist simultaneously.
- Member deletion begins while shortlist reminders are pending.
- An archived shortlist is accessed through an old browser URL.
- Candidate's Interest Request is declined while the candidate remains shortlisted.

## **13. Jira implementation breakdown**

Suggested Jira Epic:

**Epic: Implement Shortlist Management System**

Epic description:

> Build a private candidate shortlist management system that enables members to save, organize, review, compare and revisit matrimonial profiles. Support multiple shortlists, notes, tags, priority, reminders and delegated access while respecting Profile visibility, Privacy & Safety restrictions, tenant boundaries and Subscription entitlements.

### **13.1 Jira stories**

| Story ID | Summary                                                        | Priority |
| -------- | -------------------------------------------------------------- | -------- |
| SH-01    | Define Shortlist domain entities and enums                     | High     |
| SH-02    | Implement Shortlist database schema and EF Core configurations | High     |
| SH-03    | Implement shortlist creation and default shortlist             | High     |
| SH-04    | Implement shortlist listing and details                        | High     |
| SH-05    | Implement shortlist update, archive and restore                | High     |
| SH-06    | Implement shortlist deletion and retention workflow            | High     |
| SH-07    | Implement add candidate to shortlist                           | Critical |
| SH-08    | Implement duplicate candidate prevention                       | Critical |
| SH-09    | Implement candidate removal                                    | High     |
| SH-10    | Implement candidate ordering                                   | Medium   |
| SH-11    | Implement priority management                                  | Medium   |
| SH-12    | Implement review status management                             | Medium   |
| SH-13    | Implement private candidate notes                              | High     |
| SH-14    | Implement shortlist tags                                       | Medium   |
| SH-15    | Implement candidate tag assignments                            | Medium   |
| SH-16    | Implement shortlist activity history                           | High     |
| SH-17    | Implement candidate comparison API                             | Medium   |
| SH-18    | Integrate Profile data for candidate summaries                 | High     |
| SH-19    | Integrate Privacy & Safety checks                              | Critical |
| SH-20    | Integrate Subscription entitlements                            | High     |
| SH-21    | Implement reminder management                                  | Medium   |
| SH-22    | Implement reminder background worker                           | Medium   |
| SH-23    | Integrate Notification System                                  | Medium   |
| SH-24    | Implement shortlist sharing and access grants                  | Future   |
| SH-25    | Implement matchmaker shortlist access                          | Future   |
| SH-26    | Implement shortlist permissions and policies                   | Critical |
| SH-27    | Implement shortlist configuration management                   | Medium   |
| SH-28    | Implement shortlist configuration publishing                   | Medium   |
| SH-29    | Implement transactional outbox and events                      | High     |
| SH-30    | Implement shortlist API validation and error handling          | High     |
| SH-31    | Implement React shortlist dashboard                            | High     |
| SH-32    | Implement React candidate shortlist view                       | High     |
| SH-33    | Implement add-to-shortlist interaction in Search and Profile   | High     |
| SH-34    | Implement notes, tags and priority UI                          | Medium   |
| SH-35    | Implement candidate comparison UI                              | Medium   |
| SH-36    | Implement reminder UI                                          | Medium   |
| SH-37    | Implement sharing and access management UI                     | Future   |
| SH-38    | Implement configuration administration UI                      | Medium   |
| SH-39    | Implement security and privacy tests                           | Critical |
| SH-40    | Implement integration, performance and concurrency tests       | High     |

### **13.2 Suggested implementation phases**

Phase 1 — MVP

**Core shortlist functionality**

- Create and manage shortlists.
- Add and remove candidates.
- Prevent duplicates.
- Display saved candidates.
- Basic priority and ordering.
- Ownership and authorization.

Phase 2

**Organization and decision support**

- Private notes.
- Tags.
- Review statuses.
- Candidate comparison.
- Activity history.

Phase 3

**Productivity**

- Reminders.
- Notification integration.
- Advanced filters.
- Subscription-based limits.

Phase 4

**Assisted matchmaking**

- Explicit sharing.
- Family delegation.
- Matchmaker access.
- Branch-level configuration.
- Advanced analytics.

## **14. Suggested Clean Architecture structure**

Backend:

```
src/
├── BuildingBlocks/
│   ├── Application/
│   ├── Domain/
│   ├── Infrastructure/
│   └── Contracts/
│
├── Modules/
│   └── Shortlist/
│       ├── Shortlist.Domain/
│       │   ├── Entities/
│       │   ├── Enums/
│       │   ├── Events/
│       │   ├── ValueObjects/
│       │   ├── Rules/
│       │   └── Interfaces/
│       │
│       ├── Shortlist.Application/
│       │   ├── Commands/
│       │   │   ├── CreateShortlist/
│       │   │   ├── AddCandidate/
│       │   │   ├── RemoveCandidate/
│       │   │   ├── UpdatePriority/
│       │   │   └── ArchiveShortlist/
│       │   ├── Queries/
│       │   ├── DTOs/
│       │   ├── Validators/
│       │   ├── Behaviors/
│       │   └── Interfaces/
│       │
│       ├── Shortlist.Infrastructure/
│       │   ├── Persistence/
│       │   ├── Configurations/
│       │   ├── Repositories/
│       │   ├── Integrations/
│       │   ├── BackgroundJobs/
│       │   └── Outbox/
│       │
│       └── Shortlist.Presentation/
│           ├── Controllers/
│           ├── Requests/
│           ├── Responses/
│           └── Authorization/
│
└── Api/
    ├── Program.cs
    └── DependencyInjection.cs
```

Frontend:

```
src/
├── modules/
│   └── shortlist/
│       ├── api/
│       ├── components/
│       ├── hooks/
│       ├── pages/
│       ├── types/
│       ├── schemas/
│       └── utils/
```

## **15. Definition of Done**

The Shortlist brick is complete when:

- Members can create, view, update and archive shortlists.
- Members can add and remove candidate profiles.
- Duplicate items are prevented at database level.
- Multiple lists can contain the same candidate.
- Candidate information comes from Profile through authorized interfaces.
- Privacy and Safety restrictions are enforced.
- Notes are private and separately authorized.
- Tags, priority and review statuses work correctly.
- Candidate comparison respects field visibility.
- Reminders are idempotent and integrated with Notification.
- Delegated access is explicit and revocable.
- Subscription entitlements are checked.
- Configuration supports Platform → Tenant → Branch.
- Activity history and audit are available.
- Events use the transactional outbox pattern.
- API unit, integration and authorization tests pass.
- Frontend handles all loading, error, empty and unavailable states.
- Performance and concurrency requirements are verified.
- API documentation and operational monitoring are complete.

## **16. Architecture decisions to finalize**

I recommend the following defaults for the first release.

| Decision                                          | Recommendation                                 |
| ------------------------------------------------- | ---------------------------------------------- |
| Can a member have multiple shortlists?            | Yes                                            |
| Should a default shortlist exist?                 | Yes, `My Shortlist`                            |
| Can the same candidate appear in multiple lists?  | Yes                                            |
| Can the same candidate appear twice in one list?  | No                                             |
| Should adding a candidate notify them?            | No                                             |
| Should notes be visible to matchmakers?           | No, unless explicitly authorized               |
| Should shortlist addition send interest?          | No                                             |
| Should removing a candidate withdraw interest?    | No                                             |
| Should candidate comparison be included in MVP?   | No, Phase 2                                    |
| Should reminders be included in MVP?              | No, Phase 3                                    |
| Should family sharing be automatic?               | No                                             |
| Should Shortlist own candidate biodata?           | No                                             |
| Should shortlist items be retained after removal? | Preserve history according to retention policy |
| Should subscription limits be maintained here?    | No, use Subscription entitlements              |

### **16.1 The most important architectural boundary**

Keep these three systems independent:

**Shortlist**

"I want to remember this candidate."

Private candidate collection

**Interest**

"I want to express my interest in this candidate."

Formal request and response workflow

**Chat**

"We are authorized to communicate."

Conversation and messaging

This separation is important for privacy, user expectations and future development. A member can shortlist someone without the other person knowing, express interest later, and communicate only when the appropriate authorization exists.

**My recommendation:** Build Phase 1 first, with the data model designed to accommodate all four phases. This keeps the MVP small without forcing you to redesign the Shortlist brick when family-assisted matchmaking and premium features are introduced.
