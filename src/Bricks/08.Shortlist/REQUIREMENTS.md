# Shortlist - Requirements

**Brick:** 08.Shortlist (Engagement)
**Status:** Draft v2. Built from the Confluence planning pages; needs business review and sign-off.
**Database schema:** `engagement`
**MVP:** Named private shortlists, add/remove, priority and review status, private notes, tags, comparison of 2-4 candidates, reminders, settings and activity history (spec "08. Shortlist", SH-01 to SH-40, phases 1-3).
**Last updated:** 2026-12-05

## 1. Purpose

Let members, families and matchmakers privately save, organise, compare and follow up the candidates they are considering, without telling the candidate.

## 2. Actors

| Actor | Responsibility |
|----|----|
| Member | Creates shortlists, saves, organises, compares and follows up candidates |
| Family member | Manages a shortlist with delegated access (phase 4) |
| Matchmaker | Shortlists and follows up candidates for assisted members |
| Platform Admin | Configures limits and features |

## 3. Portal usage

| Portal | Usage |
|----|----|
| Public Portal | Shortlists dashboard, list detail with filters, priority, review status, tags, notes, reminders and comparison |
| Data Entry Portal | Shortlists for assisted members |
| Metadata Portal | Shortlist size per plan, number of lists, notes, tags, comparison and reminder limits and switches |

## 4. User stories

| ID | Story | Priority |
|----|----|----|
| US-08-01 | As a member, I want to shortlist a profile with one tap so that I can come back to it. | P0 |
| US-08-02 | As a member, I want several named shortlists so that I can group candidates (for example Strong matches, Family review). | P1 |
| US-08-03 | As a member, I want to set priority and review status and add tags and private notes so that I can track my decision. | P1 |
| US-08-04 | As a member, I want to compare two to four shortlisted candidates side by side so that I can decide between them. | P1 |
| US-08-05 | As a member, I want reminders on shortlisted candidates so that I follow up on time. | P2 |
| US-08-06 | As a member, I want to share a shortlist with my family so that we can decide together. | P2 |

## 5. Acceptance criteria

**US-08-01 Shortlist**

- **Given** a member shortlists a profile **when** it is saved **then** the other member is not notified.
- **Given** a candidate blocks the member or unpublishes the profile **when** the shortlist loads **then** the entry shows as Not available and cannot be compared.
- **Given** a member asks for their data to be deleted **when** the deletion event is processed **then** their shortlists are removed and other members' entries for them are removed.

**US-08-04 Comparison**

- **Given** a member selects one candidate **when** they compare **then** the request is refused with shortlist.invalid_comparison_count.
- **Given** the members are not connected **when** they compare **then** income and horoscope show Not available.

**US-08-05 Reminders**

- **Given** a reminder is due **when** the five-minute job runs **then** the member gets an in-app notification and the reminder is marked Sent.
- **Given** a candidate is removed from the shortlist **when** the removal is saved **then** its open reminders are cancelled.

## 6. Functional requirements

| ID | Requirement |
|----|----|
| FR-08-01 | Named shortlists: create, rename, archive, restore, delete, reorder; one default list per member. |
| FR-08-02 | Add and remove candidates; the same candidate may be in several lists, once per list. |
| FR-08-03 | Priority (Low, Normal, High, Urgent) and review status (Saved to Archived), custom order and sorting. |
| FR-08-04 | Private notes (limit and length configurable); author recorded. |
| FR-08-05 | System tags and custom tags; assign and unassign per item; filter by tag, priority and status. |
| FR-08-06 | Compare 2 to 4 candidates with privacy-aware fields; compatibility from Matching. |
| FR-08-07 | Reminders (Review, Family discussion, Follow up, Custom) with time zone; complete, dismiss, cancel; due reminders notify in-app. |
| FR-08-08 | Append-only activity history and transactional outbox events. |
| FR-08-09 | Maximum sizes and feature switches in settings. |
| FR-08-10 | Clean up when a member is deleted. |

## 7. Business rules

| ID | Rule |
|----|----|
| BR-08-01 | Shortlists are private; the candidate is never notified. |
| BR-08-02 | UNIQUE(ShortlistId, CandidateUserId) among active entries. |
| BR-08-03 | Blocked or unpublished candidates show as Not available. |
| BR-08-04 | Income and horoscope are compared only when the members are connected. |
| BR-08-05 | Lowering a limit never removes existing data; it applies to new actions. |

## 8. Domain model

**Aggregate root:** MemberShortlist

| Entity | Table |
|----|----|
| MemberShortlist | engagement.MemberShortlists |
| ShortlistEntry | engagement.ShortlistEntries |
| ShortlistNote | engagement.ShortlistNotes |
| ShortlistTag | engagement.ShortlistTags |
| ShortlistItemTag | engagement.ShortlistItemTags |
| ShortlistReminder | engagement.ShortlistReminders |
| ShortlistActivity | engagement.ShortlistActivities |
| ShortlistOutboxMessage | engagement.ShortlistOutboxMessages |
| ShortlistSettings | engagement.ShortlistSettings |

## 9. Domain events

| Direction | Events |
|----|----|
| Publishes | ShortlistCreated, ShortlistUpdated, ShortlistArchived, ShortlistRestored, ShortlistDeleted, CandidateAddedToShortlist, CandidateRemovedFromShortlist, ShortlistPriorityChanged, ShortlistReviewStatusChanged, ShortlistNoteCreated, ShortlistTagAssigned, ShortlistReminderScheduled, ShortlistReminderDue, ShortlistReminderCompleted |
| Consumes | MemberDeletionRequested |

## 10. Non-functional requirements

| ID | Requirement |
|----|----|
| NFR-08-01 | Optimistic concurrency on every record (409 shortlist.concurrent_change). |
| NFR-08-02 | Item lists are paged (50 by default, 100 at most). |
| NFR-08-03 | Notes and tag names never appear in event payloads. |
| NFR-08-04 | Availability 99.9% or better. |
| NFR-08-05 | API P95 under 500 ms for normal operations; search P95 under 1 s. |
| NFR-08-06 | Encryption in transit and at rest. |
| NFR-08-07 | Tenant isolation is mandatory: tenant context comes from the authenticated identity, never from a client-supplied tenantId. |
| NFR-08-08 | Every administrative and matchmaker action is audited (actor, tenant, action, entity, old and new value, IP, user agent, correlation id). |
| NFR-08-09 | Privacy is member-controlled and enforced on the server. |
| NFR-08-10 | DPDP Act (India) and applicable privacy obligations; soft delete is not legal erasure, so a separate anonymization workflow is required. |
| NFR-08-11 | WCAG-oriented accessibility; OWASP-oriented security. |
| NFR-08-12 | Logs, metrics and traces through OpenTelemetry. |
| NFR-08-13 | Works on phone, tablet and laptop, in browsers and as Android / iOS apps. |

## 11. Jira traceability

- SDLC epic: [SCRUM-103 EPIC-15: Communication](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-103) (Idea)
- Journey phases: [Phase 4 Engagement](../../../docs/requirements/phase-4-engagement.md)

## 12. Open questions

- [ ] Should "who shortlisted me" be a paid feature?
- [ ] Which family relationships may edit a shared shortlist, and which only view it?

## 13. Sources

- [Planning Business Model flow PHASE: 1](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278137) (local copy: `jira/confluence/1278137-planning-business-model-flow-phase-1.md`)
- [Planning Business Model flow PHASE: 2](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278162) (local copy: `jira/confluence/1278162-planning-business-model-flow-phase-2.md`)
