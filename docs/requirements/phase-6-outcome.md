# Phase 6: Outcome

> Family discussion, relationship and marriage

| Stories | Story points | Implemented | Bricks |
|----|----|----|----|
| 5 | 17 | 0 of 5 | 13.Crm, 02.Member, 20.Reporting, 18.Notification |

## 1. Goal

Track the relationship from family discussion to marriage, close the member's search gracefully and capture success for the bureau.

## 2. Journey steps

1. Family Discussion
2. Relationship
3. MARRIAGE

## 3. End-to-end flow

Meeting held -> family discussion notes (CRM) -> both members set status In a relationship -> engaged / married -> profiles hidden from search, subscriptions closed, optional success story -> reporting.

## 4. Actors

| Actor | Role in this phase |
|----|----|
| Member and family | Record progress and outcome |
| Matchmaker | Tracks discussions in CRM |
| Bureau admin | Measures success |

## 5. Portals and screens

| Portal | Screens |
|----|----|
| Public Portal | Relationship status, mark as married, success story |
| Data Entry Portal | Family discussion notes, outcome |
| Metadata Portal | Success reporting |

## 6. User stories

| ID | Story | Priority | Points | Portal | Epic | Jira | Status |
|----|----|----|----|----|----|----|----|
| JP6-01 | **Record family discussions**: As a matchmaker, I want to record family discussion notes, so that the next steps are clear. | P1 | 3 | Data Entry | EPIC-16 CRM & Matchmaker Operations | [SCRUM-165](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-165) | Planned |
| JP6-02 | **Mark that I'm in a relationship**: As a member, I want to pause my search when I'm in a relationship, so that I'm not contacted by others. | P1 | 3 | Public | EPIC-11 Member Profile Management | [SCRUM-166](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-166) | Planned |
| JP6-03 | **Mark myself as married**: As a member, I want to mark myself as married, so that my profile is closed. | P1 | 3 | Public | EPIC-11 Member Profile Management | [SCRUM-167](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-167) | Planned |
| JP6-04 | **Share a success story**: As a married couple, we want to share our story, so that others are inspired. | P3 | 3 | Public | EPIC-11 Member Profile Management | [SCRUM-168](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-168) | Planned |
| JP6-05 | **Report marriages by branch and matchmaker**: As a bureau admin, I want success reports, so that I can measure branches and matchmakers. | P2 | 5 | Metadata | EPIC-18 Administration & Reporting | [SCRUM-169](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-169) | Planned |

## 7. Acceptance criteria

### JP6-01 Record family discussions

- **Given** a meeting happened **when** I add notes and outcome **then** they appear in the member's CRM timeline.

### JP6-02 Mark that I'm in a relationship

- **Given** I set In a relationship **when** others search **then** my profile is hidden.

### JP6-03 Mark myself as married

- **Given** I mark Married **when** it is saved **then** my profile leaves search and matching and my plan stops renewing.

### JP6-04 Share a success story

- **Given** both of us consent **when** we submit a story **then** it is published after moderation.

### JP6-05 Report marriages by branch and matchmaker

- **Given** marriages are recorded **when** I open the report **then** I see counts by branch and matchmaker for the period.

## 8. Functional requirements

| ID | Requirement |
|----|----|
| FR-P6-01 | Family discussion notes and outcomes in CRM. |
| FR-P6-02 | Members mark In a relationship (pauses profiles) or Married (closes them). |
| FR-P6-03 | Optional success story with consent. |
| FR-P6-04 | Success metrics per branch and matchmaker. |

## 9. Business rules

| ID | Rule |
|----|----|
| BR-P6-01 | Marking Married hides the profile everywhere immediately. |
| BR-P6-02 | Success stories are published only with both members' consent. |

## 10. API endpoints

- `POST /api/crm/discussions`
- `PUT /api/members/me/relationship-status`
- `POST /api/members/me/success-story`

## 11. Domain events

`RelationshipStarted`, `MemberMarried`

## 12. Out of scope for this phase

- Wedding services marketplace

## 13. Open questions

- [ ] Should a marriage outcome be mandatory to record?
- [ ] Matchmaker commission on marriages?

## 14. Brick details

- [13.Crm](../../src/Bricks/13.Crm/REQUIREMENTS.md)
- [02.Member](../../src/Bricks/02.Member/REQUIREMENTS.md)
- [20.Reporting](../../src/Bricks/20.Reporting/REQUIREMENTS.md)
- [18.Notification](../../src/Bricks/18.Notification/REQUIREMENTS.md)
