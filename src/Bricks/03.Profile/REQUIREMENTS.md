# Profile - Requirements

**Brick:** 03.Profile (Identity & Member)
**Status:** Draft v2. Built from the Confluence planning pages; needs business review and sign-off.
**Database schema:** `profile`
**MVP:** 10-step wizard, drafts, completion %, photos, submit, verification, admin approval, duplicate detection, audit (Jira PF-01 to PF-14).
**Last updated:** 2026-12-02

## 1. Purpose

Collect a complete, structured matrimonial profile through a 10-step wizard, created by the member, family or bureau staff, saved as drafts, validated, verified and approved before it becomes searchable. Profile quality drives search, matching and assisted matchmaking.

## 2. Actors

| Actor | Responsibility |
|----|----|
| Member | Creates and manages own profile |
| Parent / family member | Creates or manages the profile for the candidate |
| Matchmaker | Creates or updates profiles for clients |
| Bureau Admin | Reviews and approves profiles |
| Verification Staff | Verifies information and documents |
| Super Admin | Configures sections, fields and completion rules |

## 3. Portal usage

| Portal | Usage |
|----|----|
| Public Portal | Profile wizard, photos, privacy, preview and submit |
| Data Entry Portal | Bureau-assisted profile entry, document upload, review and approval queue |
| Metadata Portal | Wizard sections, field lists, mandatory fields, completion weights, master data |

## 4. User stories

| ID | Story | Priority |
|----|----|----|
| US-03-01 | As a member, I want to complete my profile step by step and save drafts so that I can finish over several sessions. | P0 |
| US-03-02 | As a member, I want to upload photos and set each photo's visibility so that I control who sees them. | P0 |
| US-03-03 | As a member, I want to see my completion percentage and missing sections so that I know what to finish. | P1 |
| US-03-04 | As a bureau admin, I want to review, approve, reject or suspend profiles so that only genuine profiles are published. | P0 |
| US-03-05 | As a matchmaker, I want possible duplicate profiles flagged before I create one so that the database stays clean. | P1 |

## 5. Acceptance criteria

**US-03-01 Wizard and drafts**

- **Given** a member completed steps 1 to 4 and closed the browser **when** they sign in again **then** the wizard resumes at step 5 with steps 1 to 4 filled.
- **Given** a member is on any step **when** they press Save Draft **then** the step is saved without mandatory-field validation for later steps.

**US-03-04 Approval**

- **Given** a profile has no approved photo **when** an admin tries to publish it **then** publishing is refused (BR-03-02).
- **Given** an admin rejects a profile with a reason **when** the member opens it **then** they see the reason and can edit and resubmit.

## 6. Functional requirements

| ID | Requirement |
|----|----|
| FR-03-01 | Wizard steps: 1 Basic, 2 Personal, 3 Family, 4 Education & Career, 5 Lifestyle, 6 Religion & Horoscope, 7 Partner Preferences, 8 Contact & Privacy, 9 Photos & Documents, 10 Review & Submit; move back and forward freely. |
| FR-03-02 | Basic (mandatory): Profile For, First Name, Last Name, Gender, Date of Birth, Marital Status; Middle Name optional. |
| FR-03-03 | Personal: Height, Physical Status (Normal, Physically Challenged, Prefer Not to Say), Mother Tongue, Languages Known, Country, State, City mandatory; Weight, Body Type, Complexion, Native Place optional. |
| FR-03-04 | Family: father, mother (name, occupation, company, location), multiple siblings, Family Type, Family Values, Family Status (internal classification for premium bureaus). |
| FR-03-05 | Education (multiple records) and career: employment status, occupation, title, company, industry, location, experience, work mode (Office, Hybrid, Remote). |
| FR-03-06 | Income with visibility: Exact, Range (0-5, 5-10, 10-15, 15-25, 25-50, 50+ LPA) or Not Disclosed. |
| FR-03-07 | Lifestyle: diet, smoking, drinking, exercise; hobbies from a master list plus custom entries. |
| FR-03-08 | Religion: religion, community, sub-community, caste, sub-caste. Horoscope (configurable per tenant): birth date, time and place, Nakshatra, Rashi, Gothram, Manglik; document upload (PDF, JPG, PNG) stored in Blob Storage. |
| FR-03-09 | Photos: profile, gallery, family and additional photos; validate format, size, dimensions and quality; per-photo visibility. |
| FR-03-10 | Profile completion % from configurable weights: Basic 15, Personal 10, Family 15, Education 10, Career 15, Lifestyle 10, Religion/Horoscope 10, Preferences 10, Photos 5. |
| FR-03-11 | Submit for verification; admin review screen with approve, reject (with reason), suspend, publish and deactivate. |
| FR-03-12 | Duplicate detection on name, date of birth, phone and email, with an authorized override. |
| FR-03-13 | Audit history of every field and status change, including matchmaker changes. |

## 7. Business rules

| ID | Rule |
|----|----|
| BR-03-01 | BR-001: A profile cannot be published until all mandatory fields are complete. |
| BR-03-02 | BR-002: At least one approved profile photo is required before publishing. |
| BR-03-03 | BR-003: The mobile number must be verified before submission. |
| BR-03-04 | BR-004: A normal member cannot permanently delete a profile; use deactivation. |
| BR-03-05 | BR-005: Sensitive fields follow the profile's privacy settings. |
| BR-03-06 | BR-006: Admin and matchmaker changes are recorded in the audit history. |
| BR-03-07 | BR-007: A rejected profile can be edited and resubmitted. |
| BR-03-08 | BR-008: Only approved profiles appear in search and matching. |
| BR-03-09 | BR-009: Draft profiles never appear in public search. |
| BR-03-10 | BR-010: A suspended profile disappears from matching immediately. |
| BR-03-11 | The full address is never shown to other members; only city and state. |

## 8. Domain model

**Aggregate root:** Profile

| Entity | Table |
|----|----|
| MemberProfile | profile.member_profiles |
| PersonalDetails, PhysicalDetails | profile.member_personal_details, profile.member_physical_details |
| Family, FamilyMember | profile.member_families, profile.member_family_members |
| Education, Certification | profile.member_educations, profile.member_certifications |
| Employment, ProfessionalDetails | profile.member_employments, profile.member_professional_details |
| Lifestyle, ProfileInterest | profile.member_lifestyle_details, profile.member_interests |
| Horoscope | profile.member_horoscopes |
| Photo, ProfileDocument | profile.member_photos, profile.member_documents |
| ProfileAuditEntry | profile.profile_audit_history |

### State machine

```
Draft -> Incomplete -> Submitted -> UnderReview -> VerificationPending -> Verified -> Approved -> Published -> Active
Any -> Rejected (editable, resubmit) | Suspended | Deactivated | Archived
```

### Privacy visibility levels

Public, Registered Members, Verified Members, Shortlisted Members, Accepted Connections, Matchmaker Only, Private. Defaults: phone and email Private, income Accepted Connections, horoscope After Interest Accepted.

## 9. Domain events

| Direction | Events |
|----|----|
| Publishes | MemberProfileCompleted, ProfileSubmitted, MemberProfileVerified, ProfilePublished, ProfileSuspended |
| Consumes | VerificationApproved, VerificationRejected |

## 10. Non-functional requirements

| ID | Requirement |
|----|----|
| NFR-03-01 | Profile page loads under 2 s on 4G. |
| NFR-03-02 | Photos resized and compressed on upload; files kept outside the database. |
| NFR-03-03 | Availability 99.9% or better. |
| NFR-03-04 | API P95 under 500 ms for normal operations; search P95 under 1 s. |
| NFR-03-05 | Encryption in transit and at rest. |
| NFR-03-06 | Tenant isolation is mandatory: tenant context comes from the authenticated identity, never from a client-supplied tenantId. |
| NFR-03-07 | Every administrative and matchmaker action is audited (actor, tenant, action, entity, old and new value, IP, user agent, correlation id). |
| NFR-03-08 | Privacy is member-controlled and enforced on the server. |
| NFR-03-09 | DPDP Act (India) and applicable privacy obligations; soft delete is not legal erasure, so a separate anonymization workflow is required. |
| NFR-03-10 | WCAG-oriented accessibility; OWASP-oriented security. |
| NFR-03-11 | Logs, metrics and traces through OpenTelemetry. |
| NFR-03-12 | Works on phone, tablet and laptop, in browsers and as Android / iOS apps. |

## 11. Jira traceability

- SDLC epic: [SCRUM-9 Profile Creation](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-9) (Idea)
- Journey phases: [Phase 1 Onboarding](../../../docs/requirements/phase-1-onboarding.md), [Phase 2 Matchmaking Path](../../../docs/requirements/phase-2-matchmaking-path.md), [Phase 3 Match Engine & Recommendations](../../../docs/requirements/phase-3-match-engine-recommendations.md)
- Existing Jira epic: [SCRUM-9 Profile Creation](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-9) with 133 stories.

## 12. Open questions

- [ ] Maximum photos per plan?
- [ ] Is horoscope mandatory for particular tenants or communities?
- [ ] Which fields can a family manager edit versus only the candidate?
- [ ] Is Family Status shown to members or kept internal?

## 13. Sources

- [Profile Creation Requirements](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/2588673) (local copy: `jira/confluence/2588673-profile-creation-requirements.md`)
- [Profile Creation flow Story Creation](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/2719746) (local copy: `jira/confluence/2719746-profile-creation-flow-story-creation.md`)
- [Planning Business Model flow PHASE: 2](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278162) (local copy: `jira/confluence/1278162-planning-business-model-flow-phase-2.md`)
