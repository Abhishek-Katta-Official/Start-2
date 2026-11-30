# Phase 1: Onboarding

> From guest to a verified, published profile

| Stories | Story points | Implemented | Bricks |
|----|----|----|----|
| 14 | 65 | 12 of 14 | 01.Identity, 02.Member, 03.Profile, 04.Preferences, 16.Verification |

## 1. Goal

Turn a guest into a registered member with a complete profile that bureau staff have verified and published, so it can take part in search and matching.

## 2. Journey steps

1. Discover (Guest)
2. Registration (Identity)
3. Profile Creation
4. Verification (Phone/Photo/ID)

## 3. End-to-end flow

Guest opens Discover -> taps Start matching -> enters mobile number -> receives OTP -> verifies -> account created (role Member) -> profile wizard (8 steps, saved per step) -> Review & Submit -> status Submitted -> staff opens Verification queue -> Approve (status Published) or Reject with reason (member edits and resubmits).

## 4. Actors

| Actor | Role in this phase |
|----|----|
| Guest | Explores the platform before registering |
| Member / family member | Registers and creates the profile |
| Matchmaker / verification staff | Reviews, approves or rejects submitted profiles |

## 5. Portals and screens

| Portal | Screens |
|----|----|
| Public Portal | Discover, Sign in, Profile wizard, Profile status |
| Data Entry Portal | Staff sign in, Verification queue (approve / reject) |

## 6. User stories

| ID | Story | Priority | Points | Portal | Epic | Jira | Status |
|----|----|----|----|----|----|----|----|
| JP1-01 | **Browse Discover as a guest**: As a guest, I want to see what the platform offers before registering, so that I can decide to join. | P1 | 3 | Public | EPIC-19 Frontend Implementation (Web + Mobile) | [SCRUM-120](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-120) | Implemented |
| JP1-02 | **Request an OTP with my mobile number**: As a guest, I want to enter my mobile number and receive a one-time code, so that I can register without a password. | P0 | 5 | Public | EPIC-09 Authentication & Authorization | [SCRUM-121](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-121) | Implemented |
| JP1-03 | **Verify OTP and create my account**: As a guest, I want to verify the OTP, so that my account is created and I am signed in. | P0 | 5 | Public | EPIC-09 Authentication & Authorization | [SCRUM-122](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-122) | Implemented |
| JP1-04 | **Staff sign in with OTP**: As a matchmaker, I want to sign in to the Data Entry Portal with my registered mobile number, so that I can review profiles. | P0 | 3 | Data Entry | EPIC-09 Authentication & Authorization | [SCRUM-123](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-123) | Implemented |
| JP1-05 | **Start my member record**: As a new member, I want to say who the profile is for, so that the profile is set up correctly for me or my family member. | P0 | 3 | Public | EPIC-11 Member Profile Management | [SCRUM-124](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-124) | Implemented |
| JP1-06 | **Fill the profile wizard step by step**: As a member, I want to complete my profile in short steps that save as I go, so that I can finish over several sessions. | P0 | 8 | Public | EPIC-11 Member Profile Management | [SCRUM-125](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-125) | Implemented |
| JP1-07 | **See profile completion**: As a member, I want to see my completion percentage, so that I know what is left. | P1 | 3 | Public | EPIC-11 Member Profile Management | [SCRUM-126](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-126) | Implemented |
| JP1-08 | **Set partner preferences in the wizard**: As a member, I want to set the age, height, religion, location, education and marital status I prefer, so that my matches are relevant. | P0 | 5 | Public | EPIC-12 Search & Preferences | [SCRUM-127](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-127) | Implemented |
| JP1-09 | **Submit my profile for verification**: As a member, I want to submit my profile, so that the bureau can verify and publish it. | P0 | 3 | Public | EPIC-11 Member Profile Management | [SCRUM-128](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-128) | Implemented |
| JP1-10 | **Review the verification queue**: As a matchmaker, I want to see profiles waiting for verification, so that I can review them quickly. | P0 | 5 | Data Entry | EPIC-14 Profile Verification & Privacy | [SCRUM-129](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-129) | Implemented |
| JP1-11 | **Approve and publish a profile**: As a matchmaker, I want to approve a profile, so that it becomes visible in search and matches. | P0 | 3 | Data Entry | EPIC-14 Profile Verification & Privacy | [SCRUM-130](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-130) | Implemented |
| JP1-12 | **Reject a profile with a reason**: As a matchmaker, I want to reject a profile with a reason, so that the member knows what to fix. | P0 | 3 | Data Entry | EPIC-14 Profile Verification & Privacy | [SCRUM-131](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-131) | Implemented |
| JP1-13 | **Upload profile photos**: As a member, I want to upload photos and choose a main photo, so that matches can see me. | P1 | 8 | Public | EPIC-11 Member Profile Management | [SCRUM-132](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-132) | Planned |
| JP1-14 | **Verify government ID and photo**: As verification staff, I want to check ID documents and photos, so that verified badges can be trusted. | P1 | 8 | Data Entry | EPIC-14 Profile Verification & Privacy | [SCRUM-133](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-133) | Planned |

## 7. Acceptance criteria

### JP1-01 Browse Discover as a guest

- **Given** I am not signed in **when** I open the Public Portal **then** I see the Discover page with both matchmaking paths and a Start matching button.

### JP1-02 Request an OTP with my mobile number

- **Given** I enter a valid Indian mobile number **when** I request an OTP **then** a 6-digit code is generated that expires in 5 minutes.
- **Given** I enter an invalid number **when** I request an OTP **then** I see a validation message and no code is generated.

### JP1-03 Verify OTP and create my account

- **Given** I enter the correct OTP before it expires **when** I submit it **then** my account is created with role Member and I am signed in.
- **Given** I enter a wrong OTP 5 times **when** I submit again **then** the code is locked and I must request a new one.

### JP1-04 Staff sign in with OTP

- **Given** my number belongs to a staff account **when** I verify the OTP **then** I am signed in with my staff role.
- **Given** my number belongs to a member account **when** I sign in to the Data Entry Portal **then** I see that the portal is for staff only.

### JP1-05 Start my member record

- **Given** I am signed in for the first time **when** I choose Profile For = Daughter **then** a member record is created with creation mode Family.

### JP1-06 Fill the profile wizard step by step

- **Given** I complete step 2 and leave **when** I come back later **then** steps 1 and 2 are still filled and I continue at step 3.
- **Given** I am on any step **when** I press Save and continue **then** the step is saved even if later steps are empty.

### JP1-07 See profile completion

- **Given** I filled 4 of 7 sections **when** I open my profile **then** I see the completion percentage and which sections are missing.

### JP1-08 Set partner preferences in the wizard

- **Given** I set age 25 to 31 and city Hyderabad **when** I save the step **then** my preferences are stored and used when I view matches.

### JP1-09 Submit my profile for verification

- **Given** all mandatory fields are filled **when** I submit **then** my profile status becomes Submitted.
- **Given** a mandatory field is empty **when** I submit **then** I see which fields are missing and the status does not change.

### JP1-10 Review the verification queue

- **Given** two profiles are Submitted **when** I open Verification **then** I see both with name, age, city and submitted time.

### JP1-11 Approve and publish a profile

- **Given** a profile is Submitted **when** I approve it **then** its status becomes Published and my user id and time are recorded.

### JP1-12 Reject a profile with a reason

- **Given** a profile is Submitted **when** I reject it with a reason **then** the member sees status Rejected with my reason and can resubmit.

### JP1-13 Upload profile photos

- **Given** I upload a JPG under 5 MB **when** the upload finishes **then** the photo is stored and waits for moderation.

### JP1-14 Verify government ID and photo

- **Given** a member uploaded an ID **when** I approve it **then** the member gets a Verified badge.

## 8. Functional requirements

| ID | Requirement |
|----|----|
| FR-P1-01 | Guests can browse Discover without signing in. |
| FR-P1-02 | Registration and sign-in use the mobile number plus a 6-digit OTP that expires after 5 minutes; at most 5 wrong attempts per OTP. |
| FR-P1-03 | First successful OTP verification creates the user account with role Member; staff accounts are created by administrators. |
| FR-P1-04 | Sign-in issues a JWT access token (role and user id as claims) used by every portal. |
| FR-P1-05 | Profile wizard steps: 1 Basic, 2 Personal, 3 Family, 4 Education & Career, 5 Lifestyle & Religion, 6 Contact & Privacy, 7 Partner Preferences, 8 Review & Submit. Each step saves independently (draft). |
| FR-P1-06 | Profile completion percentage is calculated from the filled sections. |
| FR-P1-07 | Submit is allowed only when all mandatory fields are complete; status becomes Submitted. |
| FR-P1-08 | Staff see Submitted profiles in a verification queue and can approve (Published) or reject with a reason (Rejected). |
| FR-P1-09 | A rejected profile can be edited and resubmitted. |

## 9. Business rules

| ID | Rule |
|----|----|
| BR-P1-01 | One account per mobile number. |
| BR-P1-02 | Mandatory for submission: Profile For, first and last name, gender, date of birth (age 18+ for women, 21+ for men), marital status, height, mother tongue, country, state, city, religion. |
| BR-P1-03 | Only Published profiles appear in search and matches. |
| BR-P1-04 | Phone and email are never shown to other members in this phase. |
| BR-P1-05 | Every approval and rejection records the staff user and time (audit). |

## 10. API endpoints

- `POST /api/identity/otp/request`
- `POST /api/identity/otp/verify`
- `GET /api/identity/me`
- `GET /api/members/me, PUT /api/members/me`
- `GET /api/profiles/me, PUT /api/profiles/me/{section}, POST /api/profiles/me/submit`
- `GET /api/profiles/review-queue, POST /api/profiles/{id}/approve, POST /api/profiles/{id}/reject`
- `GET /api/preferences/me, PUT /api/preferences/me`

## 11. Domain events

`UserRegistered`, `ProfileSubmitted`, `ProfilePublished`, `ProfileRejected`

## 12. Out of scope for this phase

- SMS / WhatsApp OTP delivery (Development shows the OTP on screen)
- Photo and document upload (Blob Storage)
- Government ID and photo verification
- Duplicate profile detection
- MFA and social sign-in

## 13. Open questions

- [ ] Which SMS provider for OTP?
- [ ] Is photo upload mandatory before publishing (Confluence BR-002)?
- [ ] Can a matchmaker publish without a second reviewer?

## 14. Brick details

- [01.Identity](../../src/Bricks/01.Identity/REQUIREMENTS.md)
- [02.Member](../../src/Bricks/02.Member/REQUIREMENTS.md)
- [03.Profile](../../src/Bricks/03.Profile/REQUIREMENTS.md)
- [04.Preferences](../../src/Bricks/04.Preferences/REQUIREMENTS.md)
- [16.Verification](../../src/Bricks/16.Verification/REQUIREMENTS.md)
