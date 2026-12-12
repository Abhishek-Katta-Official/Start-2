# 07. Interest

Source: the detailed requirements document supplied by the product owner on 05 December 2026. Where it differs from CLAUDE.md (.NET 8, PostgreSQL, `/api/v1`, React web), CLAUDE.md wins; see [00-platform-baseline.md](00-platform-baseline.md) for the project adaptations.

# **07. Interest — Detailed Functional & Technical Requirements**

The **Interest brick** manages the formal expression of matrimonial interest between two members and the complete response lifecycle.

It represents a member's intention to explore a potential marriage with another member.

It answers:

- Can Member A express interest in Member B?
- Has Member B received the interest?
- Did Member B accept, decline or request more information?
- Can either member withdraw their interest?
- Can a member send a reminder or follow-up?
- Can a matchmaker express interest on behalf of an assigned member?
- What happens after mutual interest is established?
- How do we prevent duplicate, unwanted or unauthorized interest requests?

For your .NET 8 Clean Architecture + React TypeScript platform, Interest should be an independent workflow brick with its own lifecycle, permissions, history and integration events.

**Interest lifecycle — illustrative**

**Member A**

Sent interest

(illustration: Gyanic G-Tek Pvt. Ltd. | Education, Mentorship, and Opportunity)

**Interest sent to Member B**

Awaiting response

(illustration: Indian Smiling Faces Images | Free Photos, PNG Stickers, Wallpapers & Backgrounds - rawpixel)

**Member B**

Accepted

Mutual interest established. The platform can now enable the next permitted interaction, such as contact sharing or chat, subject to consent and privacy rules.

## **1. Scope and ownership**

Interest owns the expression of interest, response, withdrawal, expiration and related communication workflow.

| Brick            | Responsibility                                       |
| ---------------- | ---------------------------------------------------- |
| Member           | Owns the member identity and membership lifecycle.   |
| Profile          | Owns matrimonial biodata.                            |
| Preferences      | Owns partner expectations.                           |
| Search           | Discovers candidates.                                |
| Matching         | Calculates compatibility.                            |
| Interest         | Manages expressions of interest and responses.       |
| Shortlist        | Saves candidates for later consideration.            |
| Chat             | Manages conversations after authorization.           |
| Privacy & Safety | Owns blocks, consent, restrictions and safety rules. |
| Notification     | Delivers interest-related notifications.             |
| Subscription     | Controls interest-related entitlements.              |
| Matchmaker       | Manages authorized assisted matchmaking workflows.   |

### **1.1 Interest is not the same as Shortlist**

This distinction is critical.

| Shortlist                                                                | Interest                                                    |
| ------------------------------------------------------------------------ | ----------------------------------------------------------- |
| Privately saves a candidate.                                             | Sends an expression of interest.                            |
| Normally visible only to the saving member or authorized representative. | Visible to the recipient and authorized actors.             |
| Does not require recipient action.                                       | Requires recipient response or lifecycle resolution.        |
| Can be removed without notifying the candidate.                          | Withdrawal and rejection are recorded.                      |
| Indicates consideration.                                                 | Indicates an intention to explore a matrimonial connection. |

### **1.2 Interest is not the same as Chat**

- Sending interest does not automatically create a chat conversation.
- Accepting interest does not automatically disclose phone numbers or private contact details.
- Chat access should be enabled through an explicit integration policy.
- Either member may have additional privacy restrictions even after accepting.

## **2. Interest capabilities**

The Interest brick should support the following capabilities.

| Capability                     | Description                                                   |
| ------------------------------ | ------------------------------------------------------------- |
| Send Interest                  | Member expresses interest in another member.                  |
| Receive Interest               | Recipient receives an incoming interest request.              |
| Accept Interest                | Recipient accepts the request.                                |
| Decline Interest               | Recipient declines the request.                               |
| Withdraw Interest              | Sender withdraws a pending request.                           |
| Cancel Request                 | Authorized sender cancels a request before response.          |
| Request More Information       | Recipient requests clarification or additional information.   |
| Respond to Information Request | Sender responds to the request.                               |
| Remind Recipient               | Sender sends a permitted follow-up reminder.                  |
| Reconsider Interest            | Member can express interest again when policy allows.         |
| Mutual Interest                | Both members have accepted the relevant interest workflow.    |
| Matchmaker-Assisted Interest   | Authorized matchmaker acts on behalf of a member.             |
| Interest History               | Members can review their interest activity.                   |
| Interest Expiration            | Pending requests expire according to configured policy.       |
| Interest Moderation            | Authorized administrators handle abuse and policy violations. |

## **3. Interest lifecycle and state machine**

The lifecycle must be explicit. Avoid using a single Boolean field such as `IsAccepted`.

### **3.1 Recommended statuses**

| Status                | Meaning                                                                     |
| --------------------- | --------------------------------------------------------------------------- |
| PENDING               | Interest sent; awaiting recipient response.                                 |
| ACCEPTED              | Recipient accepted.                                                         |
| DECLINED              | Recipient declined.                                                         |
| WITHDRAWN             | Sender withdrew the request.                                                |
| EXPIRED               | Response period elapsed.                                                    |
| CANCELLED             | Request cancelled by an authorized operational action.                      |
| INFORMATION_REQUESTED | Recipient requested more information.                                       |
| RESPONSE_RECEIVED     | Sender responded to the information request; recipient decision is pending. |
| BLOCKED               | Request prevented or terminated due to a safety restriction.                |
| UNDER_REVIEW          | Request is under administrative moderation.                                 |

These statuses describe the request workflow. Mutual interest should be a derived relationship state, not an additional status that overwrites the two directional requests.

### **3.2 Lifecycle diagram**


Additional transitions must be explicitly defined for reopening, re-sending, and administrative cancellation.

### **3.3 Lifecycle rules**

1. A new interest is created as `PENDING`.
2. Only the intended recipient or an authorized delegated actor can accept or decline it.
3. Only the sender or an authorized representative can withdraw it.
4. A declined request cannot be accepted later.
5. An expired request cannot be accepted.
6. A withdrawn request cannot be accepted.
7. A response to an information request must not automatically count as acceptance.
8. An administrator cannot silently change a declined request to accepted.
9. Every state transition must be audited.
10. A new request after decline, withdrawal or expiration must follow configurable re-interest rules.
11. A safety block must override normal workflow transitions.
12. Repeated API calls must not create duplicate transitions or notifications.

## **4. Core business rules**

### **4.1 Sending interest**

When Member A sends interest to Member B, the backend must validate:

1. Member A exists and is active.
2. Member B exists and is active.
3. Both members have eligible matrimonial profiles.
4. Member A is authorized to express interest.
5. Member A has not exceeded applicable subscription limits.
6. Member B is discoverable by Member A under privacy rules.
7. Neither member has blocked the other.
8. No applicable safety restriction prevents the action.
9. A duplicate pending interest does not already exist.
10. Re-interest policy permits a new request, if there is a previous request.
11. The actor has authority to act for Member A, if using delegated or matchmaker access.
12. The request complies with tenant and branch sharing rules.

If validation succeeds:

- Create the interest request.
- Assign a unique request number.
- Set status to `PENDING`.
- Record the sender, recipient and acting user.
- Record the channel and source.
- Record the creation timestamp and expiry timestamp.
- Publish an interest-created event through the transactional outbox.
- Trigger recipient notification through Notification.

**Important:** The backend must revalidate all conditions. Hiding the Send Interest button in React is not sufficient security.

### **4.2 Duplicate interest prevention**

The platform must prevent accidental duplicate requests.

Recommended unique active request rule:

```
One active pending request per:
SenderMemberId + RecipientMemberId
```

Examples:

| Scenario                                           | Expected behaviour                                                  |
| -------------------------------------------------- | ------------------------------------------------------------------- |
| A sends interest to B twice                        | Return the existing pending request.                                |
| A sends interest to B after B accepted             | Do not create another request.                                      |
| A sends interest to B after B declined             | Apply re-interest policy.                                           |
| A withdraws and sends again immediately            | Apply cooldown policy.                                              |
| A and B send interest to each other simultaneously | Link the reciprocal requests into one mutual-interest relationship. |
| A sends interest while B is blocked                | Reject the request.                                                 |

Use database constraints and transaction-level concurrency handling, not just frontend checks.

### **4.3 Acceptance**

When Member B accepts A's pending request:

- Validate that the request is still pending or in a response-eligible state.
- Verify B has recipient authority.
- Check the current block and safety status.
- Record the accepted timestamp and actor.
- Change request status to `ACCEPTED`.
- Create or update the mutual-interest relationship.
- Publish an acceptance event.
- Notify Member A.
- Trigger permitted downstream workflows.

Acceptance does not automatically:

- Reveal private phone numbers.
- Reveal private email addresses.
- Reveal exact residential addresses.
- Create unrestricted chat access.
- Override privacy settings or consent requirements.

### **4.4 Declining interest**

When the recipient declines:

- Set status to `DECLINED`.
- Record the actor and timestamp.
- Preserve the request history.
- Notify the sender according to notification policy.
- Do not disclose the recipient's private explanation unless explicitly allowed.
- Apply the re-interest policy.

A decline should not be reversible through ordinary member actions.

### **4.5 Withdrawal**

The sender may withdraw an interest while it is awaiting a response.

Rules:

- Only the sender or authorized representative can withdraw.
- Withdrawal is permitted only from eligible states.
- The withdrawal reason is optional.
- A withdrawal is recorded permanently in history.
- The recipient is notified according to notification preferences.
- Withdrawal does not automatically create a block.
- Withdrawal does not automatically delete a previously established mutual relationship.

### **4.6 Request more information**

The recipient may need clarification before accepting or declining.

Examples:

- Request updated photographs.
- Request more information about education.
- Request clarification about career or location.
- Ask a matchmaker to clarify profile information.

Requirements:

- The request must contain a supported reason code or permitted message.
- The sender receives the request.
- The sender can respond or withdraw.
- The recipient can subsequently accept or decline.
- Multiple simultaneous clarification requests must follow configurable limits.
- Private profile fields must not be requested through an unauthorized mechanism.

Keep this workflow separate from Chat. The initial implementation can support a structured message and response rather than a full conversation system.

### **4.7 Expiration**

Pending interests should have a configurable response period.

Example policy:

- Default expiry: 14 days.
- Reminder: 3 days before expiry.
- Optional final reminder: 1 day before expiry.
- Expiration: automatic background job.

These are suggested defaults, not fixed platform rules.

Requirements:

- Store `ExpiresAt` on the request.
- Expiration must be processed using a background worker.
- The worker must be idempotent.
- An accepted or withdrawn request must not be expired.
- A delayed worker must not allow an expired request to be accepted.
- Re-interest after expiration must follow configured cooldown rules.

### **4.8 Re-interest policy**

A new request after a previous decision needs special handling to avoid harassment.

Recommended defaults:

| Previous state | New request policy                                                    |
| -------------- | --------------------------------------------------------------------- |
| ACCEPTED       | Do not allow a duplicate request                                      |
| DECLINED       | Block re-interest unless recipient initiates or explicitly permits it |
| WITHDRAWN      | Allow after a configurable cooldown                                   |
| EXPIRED        | Allow after a configurable cooldown                                   |
| BLOCKED        | Prohibit                                                              |
| CANCELLED      | Follow cancellation reason and policy                                 |

A recipient should not be repeatedly contacted after declining. The platform must enforce this on the backend.

## **5. Mutual interest model**

Mutual interest is a key concept in matrimony and should be modelled independently from individual interest requests.

### **5.1 What establishes mutual interest?**

Recommended rule:

> Mutual interest is established when the recipient accepts an active interest request, provided both members remain eligible and no safety restriction prevents the relationship.

Example:

```
Member A ── sends interest ──> Member B

Member B ── accepts ─────────> Member A

Result: MUTUAL INTEREST
```

A separate reciprocal request is not required for this result.

### **5.2 Reciprocal requests**

Consider this situation:

```
A sends interest to B
B sends interest to A
```

The system must not create two unrelated mutual connections.

Instead:

- Identify both directional requests.
- Associate them with the same canonical member pair.
- Preserve both request histories.
- Resolve their states consistently.
- Avoid sending duplicate mutual-interest notifications.
- Ensure that one member's decline or withdrawal does not incorrectly overwrite the other member's request history.

### **5.3 Suggested&#x20;**`InterestConnection`

This entity represents the relationship between two members after mutual interest is established.

| Property                | Type      | Purpose                                           |
| ----------------------- | --------- | ------------------------------------------------- |
| Id                      | UUID      | Connection identifier                             |
| MemberAId               | UUID      | First member in canonical order                   |
| MemberBId               | UUID      | Second member in canonical order                  |
| ConnectionStatus        | Enum      | ACTIVE, PAUSED, CLOSED, BLOCKED                   |
| EstablishedByInterestId | UUID      | Interest request that established mutual interest |
| EstablishedAt           | DateTime  | Mutual interest timestamp                         |
| ClosedAt                | DateTime? | Closure timestamp                                 |
| ClosedByMemberId        | UUID?     | Actor who closed it                               |
| ClosureReason           | String?   | Reason code                                       |
| TenantId                | UUID?     | Tenant context, if applicable                     |

Constraints:

- Only one active connection for a canonical member pair.
- Both members must be eligible at creation.
- Connection status must not replace the individual request statuses.
- A connection can be closed without deleting the historical interest records.
- A block or safety restriction must take precedence over an active connection.

### **5.4 Mutual-interest events**

After mutual interest is established, Interest may publish:

- `MutualInterestEstablished`
- `InterestAccepted`
- `InterestConnectionClosed`

Chat, Privacy & Safety and Notification can consume these events according to their own policies.

## **6. Data model and entities**

Interest owns the workflow and its history. It should not duplicate Profile, Preferences or Member data.

### **6.1&#x20;**`InterestRequest`

The primary aggregate for one directional interest request.

| Property          | Type      | Purpose                         |
| ----------------- | --------- | ------------------------------- |
| Id                | UUID      | Primary key                     |
| InterestNumber    | String    | Human-readable reference        |
| SenderMemberId    | UUID      | Member expressing interest      |
| RecipientMemberId | UUID      | Member receiving interest       |
| TenantId          | UUID?     | Tenant context                  |
| BranchId          | UUID?     | Branch context                  |
| Status            | Enum      | Current lifecycle status        |
| Source            | Enum      | SELF, FAMILY, MATCHMAKER, ADMIN |
| Message           | String?   | Optional introductory message   |
| CreatedByUserId   | UUID      | User who initiated it           |
| ActingForMemberId | UUID?     | Member represented by actor     |
| CreatedAt         | DateTime  | Creation timestamp              |
| RespondedAt       | DateTime? | Response timestamp              |
| ExpiresAt         | DateTime? | Expiration                      |
| ClosedAt          | DateTime? | Closure                         |
| LastUpdatedAt     | DateTime  | Last update                     |
| RowVersion        | Byte[]    | Concurrency control             |

Recommended constraints:

- Sender and recipient cannot be the same member.
- Unique InterestNumber.
- Valid status transitions.
- At most one active pending request per direction.
- All member references must be valid.
- Tenant context must be validated.

### **6.2&#x20;**`InterestResponse`

Stores the recipient's response independently from the request's current status.

| Property             | Type     | Purpose                              |
| -------------------- | -------- | ------------------------------------ |
| Id                   | UUID     | Identifier                           |
| InterestRequestId    | UUID     | Parent request                       |
| ResponseType         | Enum     | ACCEPT, DECLINE, REQUEST_INFORMATION |
| ResponseMessage      | String?  | Optional message                     |
| RespondedByUserId    | UUID     | Actor                                |
| RespondedForMemberId | UUID     | Recipient member                     |
| RespondedAt          | DateTime | Response timestamp                   |
| ReasonCode           | String?  | Standard reason                      |
| IsCurrent            | Boolean  | Current response indicator           |

A response must not be editable after submission. A correction should be recorded as a separate audited operation.

### **6.3&#x20;**`InterestConnection`

Represents established mutual interest between two members.

Properties were described in Section 5.3.

### **6.4&#x20;**`InterestMessage`

Stores structured introductory messages and information-request replies.

| Property          | Type     | Purpose                                                 |
| ----------------- | -------- | ------------------------------------------------------- |
| Id                | UUID     | Identifier                                              |
| InterestRequestId | UUID     | Associated request                                      |
| SenderMemberId    | UUID     | Message sender                                          |
| SenderUserId      | UUID     | Acting user                                             |
| MessageType       | Enum     | INTRODUCTION, INFORMATION_REQUEST, INFORMATION_RESPONSE |
| MessageText       | String   | Message                                                 |
| CreatedAt         | DateTime | Timestamp                                               |
| ModerationStatus  | Enum     | PENDING, APPROVED, REJECTED, NOT_REQUIRED               |

Keep this limited to the interest workflow. Full conversations belong to Chat.

### **6.5&#x20;**`InterestStatusHistory`

Records every lifecycle transition.

| Property           | Type     | Purpose             |
| ------------------ | -------- | ------------------- |
| Id                 | UUID     | Identifier          |
| InterestRequestId  | UUID     | Request             |
| PreviousStatus     | Enum?    | Previous state      |
| NewStatus          | Enum     | New state           |
| ChangedByUserId    | UUID     | Actor               |
| ChangedForMemberId | UUID?    | Member represented  |
| ChangeReason       | String?  | Reason              |
| ChangedAt          | DateTime | Timestamp           |
| CorrelationId      | String?  | Request correlation |

This table should be append-only.

### **6.6&#x20;**`InterestReminder`

Tracks follow-up reminders.

- Id
- InterestRequestId
- ReminderType
- ScheduledAt
- SentAt
- Status
- AttemptCount
- CreatedAt

Enforce reminder frequency and prevent duplicate reminders.

### **6.7&#x20;**`InterestPolicy`

Defines platform, tenant and branch rules.

- Id
- ScopeType
- ScopeId
- MaximumPendingOutgoing
- MaximumPendingIncoming
- ExpirationDays
- ReminderDaysBeforeExpiry
- ReinterestCooldownDays
- AllowReinterestAfterDecline
- AllowIntroductoryMessage
- AllowInformationRequest
- MaximumMessageLength
- MaximumDailyRequests
- RequireSubscription
- ConfigurationVersion
- EffectiveFrom
- EffectiveTo

Platform-level safety rules must not be weakened by tenant or branch configuration.

### **6.8&#x20;**`InterestAudit`

Captures privileged and sensitive workflow actions.

- Id
- InterestRequestId
- ActorUserId
- ActorMemberId
- Action
- Reason
- Timestamp
- CorrelationId
- Metadata

Avoid logging private message content or sensitive member data unnecessarily.

### **6.9 Entity relationship diagram**


## **7. API requirements**

Base route:

```
/api/v1/interests
```

Use request/response DTOs. Do not expose EF Core entities directly.

### **7.1 Interest management APIs**

| Method | Endpoint                            | Purpose                        |
| ------ | ----------------------------------- | ------------------------------ |
| POST   | `/`                                 | Send interest                  |
| GET    | `/sent`                             | Get sent interests             |
| GET    | `/received`                         | Get received interests         |
| GET    | `/{interestId}`                     | Get interest details           |
| POST   | `/{interestId}/accept`              | Accept interest                |
| POST   | `/{interestId}/decline`             | Decline interest               |
| POST   | `/{interestId}/withdraw`            | Withdraw sent interest         |
| POST   | `/{interestId}/cancel`              | Cancel authorized request      |
| POST   | `/{interestId}/request-information` | Request more information       |
| POST   | `/{interestId}/respond-information` | Respond to information request |
| POST   | `/{interestId}/remind`              | Send permitted reminder        |
| GET    | `/{interestId}/history`             | Get status history             |

### **7.2 Mutual-interest APIs**

| Method | Endpoint                            | Purpose                                 |
| ------ | ----------------------------------- | --------------------------------------- |
| GET    | `/connections`                      | List mutual-interest connections        |
| GET    | `/connections/{connectionId}`       | Get connection details                  |
| POST   | `/connections/{connectionId}/close` | Close connection                        |
| GET    | `/members/{memberId}/connections`   | Get authorized connections for a member |

### **7.3 Summary and dashboard APIs**

| Method | Endpoint              | Purpose                                |
| ------ | --------------------- | -------------------------------------- |
| GET    | `/summary`            | Get current member's interest summary  |
| GET    | `/counts`             | Get sent, received and accepted counts |
| GET    | `/pending`            | Get pending interest requests          |
| GET    | `/policies/effective` | Get effective interest policy          |

### **7.4 Matchmaker APIs**

| Method | Endpoint                            | Purpose                                                 |
| ------ | ----------------------------------- | ------------------------------------------------------- |
| POST   | `/matchmaker/send`                  | Send interest for an assigned member                    |
| GET    | `/matchmaker/assigned/{memberId}`   | View assigned member's interest activity                |
| POST   | `/matchmaker/{interestId}/withdraw` | Withdraw on behalf of an assigned member, if authorized |

Matchmaker APIs must validate assignment and delegated authority on every operation.

### **7.5 Administration APIs**

| Method | Endpoint                       | Purpose                       |
| ------ | ------------------------------ | ----------------------------- |
| GET    | `/admin/policies`              | List policies                 |
| POST   | `/admin/policies`              | Create policy                 |
| PUT    | `/admin/policies/{id}`         | Update draft policy           |
| POST   | `/admin/policies/{id}/publish` | Publish policy                |
| GET    | `/admin/moderation`            | List requests under review    |
| POST   | `/admin/{interestId}/review`   | Record moderation decision    |
| GET    | `/admin/audit`                 | View authorized audit history |

### **7.6 Example: send interest**

Request:

```
{
  "recipientMemberId": "member-b-id",
  "message": "Hello, I viewed your profile and would like to explore a potential match.",
  "source": "SELF",
  "idempotencyKey": "unique-request-key"
}
```

Example response:

```
{
  "interestId": "interest-id",
  "interestNumber": "INT-000123",
  "senderMemberId": "member-a-id",
  "recipientMemberId": "member-b-id",
  "status": "PENDING",
  "createdAt": "2026-12-05T10:00:00Z",
  "expiresAt": "2026-12-19T10:00:00Z"
}
```

### **7.7 Example: accept interest**

Request:

```
{
  "message": "Thank you for your interest. I would like to explore this match."
}
```

Example response:

```
{
  "interestId": "interest-id",
  "status": "ACCEPTED",
  "connection": {
    "connectionId": "connection-id",
    "status": "ACTIVE",
    "establishedAt": "2026-12-06T10:00:00Z"
  },
  "nextActions": {
    "chatAvailable": true,
    "contactDetailsAvailable": false
  }
}
```

`nextActions` must be calculated from actual Chat and Privacy & Safety authorization. Do not assume chat or contact sharing is enabled merely because the interest was accepted.

### **7.8 API validation and error responses**

Use stable error codes.

| Error code                            | Meaning                             |
| ------------------------------------- | ----------------------------------- |
| `INTEREST_MEMBER_NOT_FOUND`           | Member does not exist               |
| `INTEREST_SELF_REQUEST_NOT_ALLOWED`   | Cannot send interest to self        |
| `INTEREST_NOT_AUTHORIZED`             | Actor lacks permission              |
| `INTEREST_DUPLICATE_PENDING`          | Existing pending request            |
| `INTEREST_ALREADY_ACCEPTED`           | Existing accepted request           |
| `INTEREST_REINTEREST_NOT_ALLOWED`     | Re-interest policy prevents request |
| `INTEREST_BLOCKED`                    | Safety restriction                  |
| `INTEREST_PROFILE_NOT_DISCOVERABLE`   | Recipient is not discoverable       |
| `INTEREST_SUBSCRIPTION_LIMIT_REACHED` | Entitlement limit reached           |
| `INTEREST_INVALID_TRANSITION`         | Invalid lifecycle transition        |
| `INTEREST_EXPIRED`                    | Request has expired                 |
| `INTEREST_CONCURRENCY_CONFLICT`       | Request changed concurrently        |

For privacy, avoid confirming the existence of a member or exposing the reason for rejection when doing so could reveal restricted information.

## **8. Frontend requirements — React + TypeScript**

Suggested folder structure:

```
07.Interest/
├── api/
│   ├── interestApi.ts
│   ├── interestConnectionApi.ts
│   └── interestPolicyApi.ts
│
├── components/
│   ├── SendInterestDialog/
│   ├── InterestCard/
│   ├── InterestStatusBadge/
│   ├── InterestActions/
│   ├── InterestMessage/
│   ├── InterestTimeline/
│   ├── InterestSummary/
│   ├── MutualInterestCard/
│   └── InterestConfirmation/
│
├── hooks/
│   ├── useSendInterest.ts
│   ├── useReceivedInterests.ts
│   ├── useSentInterests.ts
│   ├── useAcceptInterest.ts
│   └── useInterestConnections.ts
│
├── pages/
│   ├── MyInterestsPage.tsx
│   ├── ReceivedInterestsPage.tsx
│   ├── SentInterestsPage.tsx
│   ├── InterestDetailsPage.tsx
│   ├── MutualInterestsPage.tsx
│   ├── InterestHistoryPage.tsx
│   └── InterestSettingsPage.tsx
│
├── types/
│   ├── interest.types.ts
│   ├── interestResponse.types.ts
│   └── interestConnection.types.ts
│
└── utils/
    ├── interestStatus.ts
    └── interestPermissions.ts
```

### **8.1 Member-facing screens**

**A. Received Interests**

Displays:

- Sender's permitted profile summary.
- Profile photograph according to visibility rules.
- Received date.
- Introductory message, if present.
- Compatibility information, if permitted.
- Expiry information.
- Accept, decline and request-information actions.

**B. Sent Interests**

Displays:

- Recipient's permitted profile summary.
- Date sent.
- Current request status.
- Expiry date.
- Withdrawal action when permitted.
- Reminder action when policy allows.

**C. Mutual Interests**

Displays:

- Members with established mutual interest.
- Mutual-interest date.
- Permitted next actions.
- Connection status.
- Close connection action.

**D. Interest Details**

Displays:

- Request information.
- Status timeline.
- Permitted messages.
- Current actor's available actions.
- Relevant privacy and safety notices.

**E. Interest History**

Displays:

- Accepted.
- Declined.
- Withdrawn.
- Expired.
- Cancelled.
- Blocked.

### **8.2 Send-interest interaction**

**Send interest — illustrative UI**

(illustration: BizWiz 2.0)

**Candidate B**

Profile ID: MEM-00123

**Introductory message**

Optional message to introduce your interest.

Hello, I viewed your profile and would like to explore a potential match.

This is a UI illustration. Actual submission must use the Interest API and verify permissions.

Use this message in the implementation

The actual product UI should also offer a no-message option if introductory messages are optional.

### **8.3 Received-interest interaction**

The recipient should be able to:

- View permitted profile details.
- Accept interest.
- Decline interest.
- Request more information.
- Block or report the member.
- View their own interest history.

Use confirmation for actions with meaningful consequences, especially decline and withdrawal.

### **8.4 UI behaviour**

- Use React Query for server-side state.
- Do not calculate request status in the browser.
- Use server-returned available actions.
- Prevent duplicate submissions.
- Display loading, success, empty and error states.
- Refresh interest counts after state changes.
- Update lists without incorrectly changing historical records.
- Show expiry information.
- Do not display private messages or profile fields to unauthorized users.
- Provide responsive layouts for mobile and desktop.
- Ensure screen-reader support for status changes and action confirmations.

## **9. Property-level configuration**

Interest needs configurable workflow behaviour, but core safety rules should remain platform-controlled.

### **9.1 Configuration hierarchy**

```
Platform
   |
   v
Tenant
   |
   v
Branch
   |
   v
Effective Interest Policy
```

### **9.2 Configurable properties**

| Property                       | Description                              |
| ------------------------------ | ---------------------------------------- |
| AllowSendInterest              | Enable/disable sending                   |
| AllowIntroductoryMessage       | Whether a message is permitted           |
| IntroductoryMessageRequired    | Whether message is mandatory             |
| MaximumMessageLength           | Maximum characters                       |
| MaximumPendingOutgoing         | Maximum pending outgoing requests        |
| MaximumPendingIncoming         | Maximum pending incoming requests        |
| MaximumDailyRequests           | Daily request limit                      |
| ExpirationDays                 | Pending interest lifetime                |
| ReminderDaysBeforeExpiry       | Reminder schedule                        |
| AllowInformationRequest        | Enable information requests              |
| AllowReinterestAfterWithdrawal | Re-interest after withdrawal             |
| AllowReinterestAfterExpiry     | Re-interest after expiration             |
| ReinterestCooldownDays         | Minimum wait period                      |
| AllowReinterestAfterDecline    | Platform-controlled safety rule          |
| RequireSubscription            | Whether a subscription is required       |
| RequireMatchmakerApproval      | Whether assisted interest needs approval |
| AllowBulkInterest              | Whether batch operations are permitted   |
| ConfigurationVersion           | Configuration version                    |

### **9.3 Configuration ownership**

- Platform controls lifecycle and safety policies.
- Tenant configures approved operational limits.
- Branch can configure allowed presentation and workflow options.
- Branch cannot weaken platform-level abuse prevention.
- Matchmakers cannot override a member's consent.
- Changes to policy must be versioned and audited.
- Existing pending interests should follow an explicitly defined policy-migration rule.

### **9.4 Suggested initial defaults**

| Setting                      | Proposed default        |
| ---------------------------- | ----------------------- |
| Introductory message         | Optional                |
| Message length               | 500 characters          |
| Pending request expiry       | 14 days                 |
| Reminder                     | 3 days before expiry    |
| Maximum pending outgoing     | 20                      |
| Maximum daily requests       | 10                      |
| Re-interest after expiry     | 7-day cooldown          |
| Re-interest after withdrawal | 7-day cooldown          |
| Re-interest after decline    | Not allowed by sender   |
| Bulk interest                | Disabled                |
| Mutual-interest creation     | On recipient acceptance |

These values are initial product suggestions. You should validate them with the business model before publishing the first policy.

## **10. Permissions and authorization**

Suggested permissions:

| Permission                   | Purpose                                     |
| ---------------------------- | ------------------------------------------- |
| INTEREST.VIEW\.SENT          | View sent interests                         |
| INTEREST.VIEW\.RECEIVED      | View received interests                     |
| INTEREST.VIEW\.DETAIL        | View authorized request details             |
| INTEREST.SEND                | Send interest                               |
| INTEREST.ACCEPT              | Accept received interest                    |
| INTEREST.DECLINE             | Decline received interest                   |
| INTEREST.WITHDRAW            | Withdraw sent interest                      |
| INTEREST.CANCEL              | Cancel authorized request                   |
| INTEREST.REQUEST_INFORMATION | Request additional information              |
| INTEREST.RESPOND_INFORMATION | Respond to information request              |
| INTEREST.REMIND              | Send permitted reminders                    |
| INTEREST.CONNECTION.VIEW     | View mutual-interest connections            |
| INTEREST.CONNECTION.CLOSE    | Close a connection                          |
| INTEREST.HISTORY.VIEW        | View authorized history                     |
| INTEREST.MATCHMAKER.SEND     | Send interest on behalf of assigned members |
| INTEREST.MATCHMAKER.MANAGE   | Manage assigned members' interest workflows |
| INTEREST.MODERATION.VIEW     | View requests under review                  |
| INTEREST.MODERATION.MANAGE   | Handle moderation decisions                 |
| INTEREST.CONFIG.VIEW         | View interest policy                        |
| INTEREST.CONFIG.MANAGE       | Manage draft policy                         |
| INTEREST.CONFIG.PUBLISH      | Publish policy                              |
| INTEREST.AUDIT.VIEW          | View audit records                          |

### **10.1 Actor access matrix**

| Actor                  | Allowed operations                                                                 |
| ---------------------- | ---------------------------------------------------------------------------------- |
| Member                 | Send interest, view own sent/received requests, accept, decline, withdraw, respond |
| Parent / Guardian      | Perform permitted actions under active delegation                                  |
| Matchmaker             | Perform permitted actions for assigned members                                     |
| Branch Operator        | View/manage only explicitly authorized branch workflows                            |
| Tenant Administrator   | Manage tenant-level configuration and authorized operational workflows             |
| Platform Administrator | Manage platform policies and moderation                                            |
| Background Worker      | Expire requests, schedule reminders and process events                             |

### **10.2 Delegated actions**

When a parent or matchmaker sends interest on behalf of a member:

- Record the acting user.
- Record the member represented.
- Validate the delegation grant.
- Check the permitted operation.
- Check grant expiry.
- Record the source as `FAMILY` or `MATCHMAKER`.
- Keep the actual member as the sender in the business relationship.
- Do not represent the acting user as the member.

A delegated user must not automatically be permitted to accept or decline incoming interest. That authority should be explicitly included in the delegation grant.

## **11. Security and privacy requirements**

Interest involves personal decisions, so the workflow needs strong authorization and abuse prevention.

### **11.1 Privacy requirements**

1. Only the intended recipient can view incoming interest details.
2. Only the sender and authorized representatives can view outgoing interest details.
3. Do not expose the sender's private contact information through an interest request.
4. Do not expose the recipient's private information in status or error responses.
5. Do not reveal private preference criteria in introductory messages or explanations.
6. Apply profile field visibility before rendering profile summaries.
7. Apply privacy and safety checks at every API operation.
8. Do not reveal whether a member has blocked another member through a detailed error message.
9. Restrict tenant administrators from viewing private conversations or personal interest messages without explicit authorization.
10. Preserve appropriate records for audit and legal obligations without retaining unnecessary personal data.

### **11.2 Abuse prevention**

- Rate-limit interest submissions.
- Prevent bulk unsolicited interest.
- Detect repeated requests to the same member.
- Enforce re-interest cooldowns.
- Support blocking and reporting.
- Provide moderation workflows.
- Prevent message spam and malicious content.
- Limit message length and validate content.
- Record suspicious submission patterns.
- Provide configurable account restrictions.
- Prevent automated enumeration of member IDs.
- Do not let users bypass decline or block restrictions using another tenant or matchmaker account.

### **11.3 Transaction and concurrency requirements**

Consider this scenario:

Member A and Member B attempt to act on the same pending request at almost the same time.

The backend must guarantee that:

- Only one valid state transition succeeds.
- A second conflicting operation receives a concurrency conflict.
- No duplicate acceptance events are published.
- No duplicate mutual-interest connections are created.
- History records the successful transition.
- Failed transactions do not publish events.

Use optimistic concurrency with `RowVersion` or equivalent database concurrency control.

## **12. Integration with other bricks**

Interest is a workflow coordinator for interest requests, not an owner of downstream communication or privacy.

### **12.1 Integration responsibilities**

| Brick            | Integration                                                 |
| ---------------- | ----------------------------------------------------------- |
| Member           | Validate sender and recipient membership status             |
| Profile          | Retrieve permitted profile summaries                        |
| Preferences      | Optional eligibility context; does not control acceptance   |
| Search           | Candidate source context                                    |
| Matching         | Optional compatibility information                          |
| Subscription     | Check sending and usage entitlements                        |
| Privacy & Safety | Check blocks, restrictions and consent                      |
| Notification     | Deliver interest notifications                              |
| Chat             | Enable permitted communication after mutual interest        |
| Shortlist        | No automatic shortlist mutation unless explicitly requested |
| Matchmaker       | Validate assignments and delegated actions                  |
| Reporting        | Consume permitted interest lifecycle events                 |

### **12.2 Integration events**

Interest should publish events through the transactional outbox.

| Event                        | When published                             |
| ---------------------------- | ------------------------------------------ |
| InterestCreated              | New interest successfully created          |
| InterestAccepted             | Recipient accepts                          |
| InterestDeclined             | Recipient declines                         |
| InterestWithdrawn            | Sender withdraws                           |
| InterestExpired              | Request expires                            |
| InterestCancelled            | Authorized cancellation                    |
| InterestInformationRequested | Recipient requests information             |
| InterestInformationResponded | Sender responds                            |
| MutualInterestEstablished    | Mutual interest is established             |
| InterestConnectionClosed     | Connection closed                          |
| InterestBlocked              | Request is blocked by a safety restriction |
| InterestUnderReview          | Request enters moderation                  |
| InterestReminderDue          | Reminder is scheduled or due               |

Events should contain only the minimum necessary information.

Example:

```
{
  "eventId": "event-id",
  "eventType": "InterestAccepted",
  "occurredAt": "2026-12-06T10:00:00Z",
  "interestId": "interest-id",
  "senderMemberId": "member-a-id",
  "recipientMemberId": "member-b-id",
  "connectionId": "connection-id",
  "tenantId": "tenant-id",
  "correlationId": "correlation-id"
}
```

Do not put introductory message contents, phone numbers, addresses or other sensitive information into general integration events.

### **12.3 Example downstream flow**


**Important:** Chat independently enforces its authorization rules. It must not blindly trust an Interest event as permission to reveal contact information or open unrestricted communication.

## **13. Performance and non-functional requirements**

These are proposed initial targets. Validate them with representative production-like data.

| Requirement            | Target                         |
| ---------------------- | ------------------------------ |
| Send interest API      | P95 under 500 ms               |
| Accept / decline API   | P95 under 500 ms               |
| Sent interest list     | P95 under 300 ms               |
| Received interest list | P95 under 300 ms               |
| Interest details       | P95 under 300 ms               |
| Connection list        | P95 under 300 ms               |
| Duplicate prevention   | Database-enforced              |
| Event delivery         | Reliable asynchronous delivery |
| Expiration processing  | Background and idempotent      |
| Availability           | 99.9% monthly target           |

Additional requirements:

- Support pagination and filtering for sent and received interests.
- Use cursor pagination for large histories where appropriate.
- Use asynchronous event processing.
- Implement retry with backoff for notification and downstream event failures.
- Support cancellation tokens.
- Keep message content out of general application logs.
- Use structured logging and correlation IDs.
- Track failed state transitions.
- Track pending request counts and expiration job failures.
- Ensure background workers can resume after restart.
- Support database backups and recovery.
- Use UTC for stored timestamps and convert to the user's display timezone.
- Keep historical records consistent after tenant configuration changes.

### **13.1 Suggested database indexes**

| Entity                | Index                                         |
| --------------------- | --------------------------------------------- |
| InterestRequest       | Unique InterestNumber                         |
| InterestRequest       | `(SenderMemberId, Status, CreatedAt DESC)`    |
| InterestRequest       | `(RecipientMemberId, Status, CreatedAt DESC)` |
| InterestRequest       | `(Status, ExpiresAt)`                         |
| InterestRequest       | `(SenderMemberId, RecipientMemberId, Status)` |
| InterestResponse      | `(InterestRequestId, RespondedAt)`            |
| InterestConnection    | Unique canonical `(MemberAId, MemberBId)`     |
| InterestStatusHistory | `(InterestRequestId, ChangedAt)`              |
| InterestReminder      | `(Status, ScheduledAt)`                       |
| InterestAudit         | `(InterestRequestId, Timestamp)`              |

Use a filtered unique index for active pending requests where supported by your database. Also handle concurrent submissions in a transaction.

## **14. Acceptance criteria**

These are proposed acceptance tests for your Interest brick.

| ID      | Acceptance criterion                                                        |
| ------- | --------------------------------------------------------------------------- |
| INT-001 | An authorized member can send interest to an eligible candidate.            |
| INT-002 | A member cannot send interest to themselves.                                |
| INT-003 | A member cannot send interest to a suspended or closed member.              |
| INT-004 | An unauthorized actor cannot send interest.                                 |
| INT-005 | A duplicate pending request is not created.                                 |
| INT-006 | Sending interest records sender, recipient and acting user.                 |
| INT-007 | An authorized recipient can accept interest.                                |
| INT-008 | An authorized recipient can decline interest.                               |
| INT-009 | A sender can withdraw an eligible pending request.                          |
| INT-010 | A declined request cannot be accepted.                                      |
| INT-011 | An expired request cannot be accepted.                                      |
| INT-012 | A withdrawn request cannot be accepted.                                     |
| INT-013 | A recipient can request additional information.                             |
| INT-014 | A sender can respond to an information request.                             |
| INT-015 | An information response does not automatically establish mutual interest.   |
| INT-016 | Accepted interest creates or updates the mutual-interest connection.        |
| INT-017 | Duplicate mutual-interest connections cannot be created.                    |
| INT-018 | Reciprocal requests are associated with the same canonical member pair.     |
| INT-019 | Interest status changes are recorded in history.                            |
| INT-020 | Pending requests expire according to the effective policy.                  |
| INT-021 | Expiration processing is idempotent.                                        |
| INT-022 | Reminders follow the configured schedule.                                   |
| INT-023 | A sender cannot bypass a recipient's decline restriction.                   |
| INT-024 | A blocked member cannot send a new interest request.                        |
| INT-025 | A safety block restricts an existing mutual-interest connection.            |
| INT-026 | Subscription limits are enforced by the backend.                            |
| INT-027 | Delegated actors must have valid authority.                                 |
| INT-028 | Matchmakers can act only for assigned members.                              |
| INT-029 | Unauthorized users cannot view interest details.                            |
| INT-030 | Private profile information is not exposed through interest APIs.           |
| INT-031 | Introductory messages follow length and content policies.                   |
| INT-032 | A failed notification does not roll back a successfully created interest.   |
| INT-033 | Duplicate event delivery does not duplicate state transitions.              |
| INT-034 | Concurrent accept and decline operations cannot both succeed.               |
| INT-035 | Tenant and branch authorization is enforced.                                |
| INT-036 | Historical interest records remain available according to retention policy. |
| INT-037 | An administrator cannot silently change a member's response.                |
| INT-038 | Chat availability is determined by Chat and privacy authorization.          |
| INT-039 | A member can view their own sent and received interest histories.           |
| INT-040 | All privileged actions are auditable.                                       |

### **14.1 Additional edge cases**

Include these in integration and regression testing:

- Two members send interest to each other simultaneously.
- The recipient accepts while the sender withdraws.
- The recipient declines while an expiry job is executing.
- A request expires while the recipient is viewing its details.
- A member blocks another member after mutual interest is established.
- A member becomes suspended while interest is pending.
- A delegation expires during an accept operation.
- A matchmaker loses assignment before submitting an action.
- Subscription entitlement expires while sending interest.
- The same request is submitted twice due to a network retry.
- A notification provider is unavailable after an acceptance.
- The database commits but event delivery fails.
- A tenant changes expiry policy while requests are pending.
- An accepted member later requests account deletion.
- A recipient withdraws discoverability after receiving interest.
- A member attempts to send repeated interests through multiple branches.
- A recipient requests information and then blocks the sender.
- A concurrent request creates a reciprocal interest connection.

## **15. Jira implementation breakdown**

Recommended stories for your existing Jira project `SCRUM`.

| Story ID | Summary                                  | Scope                                    |
| -------- | ---------------------------------------- | ---------------------------------------- |
| INT-01   | Create Interest Domain Model             | Entities, enums and value objects        |
| INT-02   | Implement Interest Database              | EF Core configuration and migrations     |
| INT-03   | Implement Interest Number Generator      | Unique human-readable references         |
| INT-04   | Implement Send Interest                  | Create pending requests                  |
| INT-05   | Implement Duplicate Prevention           | Idempotency and concurrency              |
| INT-06   | Implement Interest Validation            | Member, profile and authorization checks |
| INT-07   | Implement Accept Interest                | Recipient acceptance workflow            |
| INT-08   | Implement Decline Interest               | Decline workflow                         |
| INT-09   | Implement Withdraw Interest              | Sender withdrawal                        |
| INT-10   | Implement Interest State Machine         | Valid transitions and lifecycle          |
| INT-11   | Implement Interest Response History      | Append-only responses                    |
| INT-12   | Implement Information Request            | Request clarification                    |
| INT-13   | Implement Information Response           | Respond to clarification                 |
| INT-14   | Implement Mutual Interest Connection     | Canonical member-pair connection         |
| INT-15   | Implement Reciprocal Interest Handling   | Simultaneous requests                    |
| INT-16   | Implement Interest Expiration            | Expiry background worker                 |
| INT-17   | Implement Interest Reminder              | Scheduled reminders                      |
| INT-18   | Implement Re-Interest Policy             | Cooldowns and restrictions               |
| INT-19   | Implement Interest History               | Status transition history                |
| INT-20   | Implement Interest Policy Configuration  | Platform, tenant and branch rules        |
| INT-21   | Implement Subscription Integration       | Interest entitlement checks              |
| INT-22   | Implement Privacy & Safety Integration   | Blocks and safety restrictions           |
| INT-23   | Implement Notification Integration       | Interest-related notifications           |
| INT-24   | Implement Chat Integration               | Mutual-interest downstream event         |
| INT-25   | Implement Matchmaker Interest            | Delegated and assigned-member workflows  |
| INT-26   | Implement Interest APIs                  | REST endpoints and validation            |
| INT-27   | Implement Interest Permissions           | Authorization and access policies        |
| INT-28   | Implement Interest Audit                 | Action and decision audit                |
| INT-29   | Implement Member Interest UI             | Send-interest experience                 |
| INT-30   | Implement Received Interest UI           | Accept, decline and request information  |
| INT-31   | Implement Sent Interest UI               | Pending, withdrawn and expired requests  |
| INT-32   | Implement Mutual Interest UI             | Established connections                  |
| INT-33   | Implement Interest History UI            | Historical activity                      |
| INT-34   | Implement Matchmaker Interest UI         | Assisted workflows                       |
| INT-35   | Implement Interest Administration UI     | Policy and moderation                    |
| INT-36   | Implement Interest Background Processing | Expiry, reminders and retries            |
| INT-37   | Implement Interest Security Tests        | Privacy and authorization                |
| INT-38   | Implement Interest Integration Tests     | Cross-brick scenarios                    |
| INT-39   | Implement Interest Performance Tests     | Load and concurrency                     |

Stories larger than 8–13 story points should be broken into smaller implementation stories.

## **16. Recommended MVP delivery phases**

**Phase 1 — Core Interest**

MVP foundation

- Interest domain and database.
- Send interest.
- Receive interest.
- Accept and decline.
- Withdraw interest.
- Duplicate prevention.
- Sent and received interest screens.

**Phase 2 — Mutual Interest**

- Mutual-interest connection.
- Reciprocal request handling.
- Interest history.
- Notification integration.
- Chat authorization integration.
- Privacy and block integration.

**Phase 3 — Advanced Workflow**

- Information requests and responses.
- Expiration and reminders.
- Re-interest policies.
- Matchmaker-assisted interest.
- Tenant and branch policies.

**Phase 4 — Operational Management**

- Moderation.
- Advanced audit.
- Interest analytics.
- Advanced subscription policies.
- Abuse detection and operational dashboards.

## **17. Definition of Done**

An Interest feature is complete only when:

- Domain entities and state transitions are implemented.
- Database constraints prevent duplicate active requests.
- Send, accept, decline and withdraw workflows work correctly.
- Mutual-interest connections are implemented.
- Reciprocal requests are handled safely.
- Every transition has an audit record.
- Delegated authority is validated.
- Tenant and branch boundaries are enforced.
- Subscription entitlements are checked.
- Privacy and block restrictions are enforced.
- Expiration and reminders are idempotent.
- Transactional outbox integration is implemented.
- Notification and Chat integrations use defined contracts.
- React UI handles all lifecycle states.
- API validation and error handling are consistent.
- Unit, integration, concurrency and security tests pass.
- Monitoring and operational documentation are available.

## **18. Final architecture decisions**

These are the decisions I recommend adopting as the initial design.

| Decision             | Recommended approach                              |
| -------------------- | ------------------------------------------------- |
| Interest ownership   | One directional InterestRequest                   |
| Mutual interest      | Separate InterestConnection                       |
| Acceptance           | Recipient accepts incoming request                |
| Duplicate prevention | One active pending request per direction          |
| Reciprocal requests  | Associate with canonical member pair              |
| Decline              | No sender-initiated re-interest by default        |
| Withdrawal           | Allowed while pending                             |
| Expiration           | Configurable, initially 14 days                   |
| Reminder             | Configurable, initially 3 days before expiry      |
| Information request  | Structured workflow in Interest                   |
| Chat                 | Separate brick, enabled by explicit authorization |
| Contact sharing      | Separate privacy-controlled action                |
| Matchmaker           | Delegated authority with audit                    |
| History              | Append-only transition history                    |
| Events               | Transactional outbox                              |
| Tenant configuration | Platform → Tenant → Branch                        |

## **19. Relationship between bricks 06–09**

The next four bricks form an important part of the member interaction journey.


One important refinement: **Shortlist must remain independent of Interest.** A member may shortlist someone without sending interest, and sending interest should not automatically add that person to the shortlist unless you explicitly choose that product behaviour.

**My recommendation:** Build Interest as a state-machine-driven workflow with a separate mutual-connection entity. This will prevent complicated lifecycle bugs when you introduce parents, guardians, matchmakers, multiple branches and assisted matchmaking.

Next, we can define **08. Shortlist** with the same level of implementation detail.

## Project additions: cycle 1 (2026-12-12)

Added by lifecycle step 3 for cycle 1 ([cycle-1.md](../process/cycles/cycle-1.md)). Stories are in `jira/plan/backlog/12-interest.json`.

| Rule code | Rule | Story |
|-----------|------|-------|
| `interest.decline_reasons` | Decline reason codes: `NOT_MY_PREFERENCE`, `LOCATION`, `FAMILY_DECISION`, `ALREADY_IN_TALKS`, `OTHER`; anything else returns `interest.invalid_reason`. | INT-40 |
| `interest.decline_reason_private` | The sender sees only a fixed kind message, never the reason or the decline text. | INT-40 |
| `interest.decline_reason_reporting` | Reasons may be counted in aggregate only. | INT-40 |
| `interest.actions_from_server` | Member cards render buttons only from `availableActions`. | INT-41 |
| `interest.reply_nudge` | Sending returns `interest.reply_pending` when the sender has at least `ReplyNudgeThreshold` received requests awaiting their response for more than `ReplyNudgeAfterDays`; 0 turns it off. | INT-42 |
| `interest.reply_nudge_narrowing` | Tenant and branch policies may only tighten the two fields (`interest.policy_too_loose`). | INT-42 |
| `interest.reply_nudge_staff_bypass` | Matchmaker and admin sources bypass the nudge and are audited; family delegates do not. | INT-42 |
| `interest.reply_nudge_defaults` | Platform defaults: threshold 10, after 3 days (owner decision R-20). | INT-42 |
| `interest.history_contacted_statuses` | `IInterestHistoryReader` returns counterparts of open, accepted and declined requests in either direction. | INT-43 |
| `interest.history_ids_only` | The reader returns ids only. | INT-43 |
