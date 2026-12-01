# Profile Creation Requirements

> Confluence page 2588673, version 1, pulled 2026-12-01T02:30:57.609Z

Absolutely. For your **Premium Marriage Bureau Application**, the **Profile Creation** process should be treated as one of the core MVP modules because almost every downstream feature-search, matching, verification, shortlist, interests, subscriptions, and assisted matchmaking-depends on profile quality.

Below is a detailed, implementation-ready requirement for **Profile Creation**.

# Profile Creation - Detailed Requirement

## 1. Objective

The Profile Creation module allows a member, family member, or authorized marriage-bureau staff to create and maintain a structured matrimonial profile.

The system should:

-
Collect complete matrimonial information.

-
Support **self-created** and **bureau-assisted** profiles.

-
Save profiles progressively as drafts.

-
Validate mandatory information.

-
Allow profile completion in multiple sessions.

-
Support privacy controls for sensitive information.

-
Support profile verification by bureau staff.

-
Calculate a **Profile Completion %**.

-
Maintain profile status and approval workflow.

-
Prepare structured data for search and matchmaking.

# 2. Actors

| Actor  | Responsibility  |
| Member  | Creates and manages own profile  |
| Parent/Family Member  | Creates/manages profile on behalf of candidate  |
| Matchmaker  | Creates/updates profile for a client  |
| Bureau Admin  | Reviews and approves profiles  |
| Verification Staff  | Verifies profile information/documents  |
| Super Admin  | Controls system configuration  |

### Profile ownership

A profile should have:

```
Profile
 ├── CreatedBy
 ├── OwnedBy
 ├── Candidate
 └── ManagedBy
```

Example:

Father creates profile -> Candidate owns profile -> Matchmaker manages profile.

# 3. Profile Lifecycle

The profile should not immediately become publicly searchable.

```
Draft
   ↓
Basic Information Completed
   ↓
Profile Submitted
   ↓
Under Review
   ↓
Verification
   ↓
Approved
   ↓
Published
   ↓
Active
   ↓
Suspended / Deactivated
   ↓
Archived
```


### Recommended statuses

```
Draft
Incomplete
Submitted
UnderReview
VerificationPending
Verified
Approved
Published
Active
Suspended
Deactivated
Rejected
Archived
```


# 4. Profile Creation Entry Points

The application should support three major flows.

### A. Self Registration

```
User
 ↓
Register
 ↓
OTP Verification
 ↓
Create Profile
 ↓
Complete Profile
 ↓
Submit
```


### B. Family-Assisted Registration

```
Parent / Relative
 ↓
Register
 ↓
Candidate Information
 ↓
Create Candidate Profile
 ↓
Complete Profile
 ↓
Submit
```


### C. Bureau-Assisted Registration

```
Matchmaker
 ↓
Create Client
 ↓
Candidate Information
 ↓
Create Profile
 ↓
Upload Documents
 ↓
Internal Verification
 ↓
Approve
```

This distinction should be stored in the database.

```
ProfileCreationMode

Self
Family
Matchmaker
Admin
```


# 5. Profile Creation Wizard

I recommend **10 steps** rather than creating one huge form.

```
01 Basic Information
        ↓
02 Personal Details
        ↓
03 Family Details
        ↓
04 Education & Career
        ↓
05 Lifestyle
        ↓
06 Religion & Horoscope
        ↓
07 Partner Preferences
        ↓
08 Contact & Privacy
        ↓
09 Photos & Documents
        ↓
10 Review & Submit
```

The user should be able to move backward and forward.

# 6. Step 1 - Basic Information

### Mandatory

| Field  | Type  | Required  |
| Profile For  | Dropdown  | Yes  |
| First Name  | Text  | Yes  |
| Middle Name  | Text  | No  |
| Last Name  | Text  | Yes  |
| Gender  | Dropdown  | Yes  |
| Date of Birth  | Date  | Yes  |
| Marital Status  | Dropdown  | Yes  |
| Profile Creation Mode  | System  | Yes  |

### Profile For

```
Myself
Son
Daughter
Brother
Sister
Relative
Client
Other
```

For example:

"I am creating this profile for my daughter."

# 7. Step 2 - Personal Details

### Personal information

| Field  | Required  |
| Height  | Yes  |
| Weight  | No  |
| Body Type  | No  |
| Complexion  | Optional  |
| Physical Status  | Yes  |
| Mother Tongue  | Yes  |
| Languages Known  | Yes  |
| Country  | Yes  |
| State  | Yes  |
| City  | Yes  |
| Native Place  | No  |

### Physical Status

```
Normal
Physically Challenged
Prefer Not to Say
```

Avoid making sensitive personal attributes mandatory unless there is a strong business requirement.

# 8. Step 3 - Family Details

This is especially important for a **premium marriage bureau**.

### Family information

```
Father
Mother
Siblings
Family Type
Family Values
Family Status
Native Place
Family Location
```


### Father

```
Name
Occupation
Business/Company
Location
Contact visibility
```


### Mother

```
Name
Occupation
Business/Company
Location
```


### Siblings

Support multiple records.

```
Sibling
 ├── Name
 ├── Gender
 ├── Age
 ├── Marital Status
 ├── Education
 ├── Occupation
 └── Location
```

Example:

```
Sibling #1
Brother
Married
Software Engineer
Hyderabad
```


# 9. Family Type

Recommended values:

```
Nuclear
Joint
Extended
Other
```


### Family Values

```
Traditional
Moderate
Liberal
Open-minded
Other
```


### Family Status

Instead of making this overly subjective, consider:

```
Middle Class
Upper Middle Class
Affluent
High Net Worth
Prefer Not to Specify
```

For a premium bureau, you could make this an **internal classification** rather than exposing it directly to other members.

# 10. Step 4 - Education & Career

## Education

Fields:

```
Highest Education
Education Level
Degree
Specialization
College / University
Country
Year of Graduation
```

Example:

```
Education:
B.Tech

Specialization:
Computer Science

University:
JNTUH
```


### Education Level

```
10th
12th
Diploma
Bachelor's
Master's
Doctorate
Professional
Other
```


# 11. Career Details

Fields:

```
Employment Status
Occupation
Job Title
Company
Industry
Work Location
Experience
Annual Income
Income Currency
Work Mode
```


### Employment Status

```
Employed
Business
Self Employed
Government Employee
Private Employee
Entrepreneur
Student
Not Working
Retired
Other
```


### Work Mode

```
Office
Hybrid
Remote
```


# 12. Income

Income should have privacy controls.

Instead of always displaying:

₹25,00,000

allow:

```
Exact
Range
Not Disclosed
```

Example ranges:

```
₹0–5 LPA
₹5–10 LPA
₹10–15 LPA
₹15–25 LPA
₹25–50 LPA
₹50 LPA+
```

For premium members, exact income could optionally be visible only to approved connections.

# 13. Step 5 - Lifestyle

Lifestyle fields:

```
Diet
Smoking
Drinking
Exercise
Hobbies
Interests
Pets
Travel
Social Habits
```

For example:

### Diet

```
Vegetarian
Non-Vegetarian
Eggetarian
Vegan
Other
```


### Smoking

```
Never
Occasionally
Regularly
Prefer Not to Say
```


### Drinking

```
Never
Occasionally
Socially
Regularly
Prefer Not to Say
```

These fields should be configurable because different bureaus may have different requirements.

# 14. Hobbies & Interests

Use a predefined master list plus custom entries.

Examples:

```
Reading
Travel
Photography
Music
Movies
Cooking
Fitness
Sports
Technology
Business
Art
Dancing
Volunteering
Spirituality
```

Database:

```
Profile
ProfileInterest
InterestMaster
```

This makes search much easier.

# 15. Step 6 - Religion & Horoscope

This section should be configurable because not every customer will require horoscope information.

### Religion

```
Religion
Community
Sub Community
Caste
Sub Caste
```


### Horoscope

```
Horoscope Available
Date of Birth
Time of Birth
Place of Birth
Nakshatra
Rashi
Gothram
Manglik / Kuja Dosham
```


### Horoscope privacy

Possible settings:

```
Public
Visible to Shortlisted Users
Visible After Interest Accepted
Only Matchmaker
Private
```


# 16. Horoscope Document

Allow:

```
Upload Horoscope
```

Supported formats:

```
PDF
JPG
PNG
```

The system should store the actual file outside the relational database, while storing metadata in SQL Server/PostgreSQL.

Example:

```
ProfileDocument
----------------
Id
ProfileId
DocumentType
FileName
StorageKey
MimeType
UploadedBy
UploadedAt
VerificationStatus
```


# 17. Step 7 - Partner Preferences

This is one of the **most important sections** because it drives matchmaking.

The user should define:

### Age

```
Minimum Age
Maximum Age
```


### Height

```
Minimum Height
Maximum Height
```


### Location

```
Preferred Countries
Preferred States
Preferred Cities
```


### Education

```
Preferred Education
```


### Career

```
Preferred Occupation
Preferred Industry
```


### Income

```
Minimum Income
Maximum Income
```


### Religion

```
Religion
Community
Caste
Sub-Caste
```


### Lifestyle

```
Diet
Smoking
Drinking
```


### Marital Status

```
Never Married
Divorced
Widowed
Separated
Any
```


# 18. Preference Priority

Don't treat every preference equally.

Introduce:

```
Preference
 ├── Preferred
 ├── Important
 └── Must Have
```

Example:

```
Age: 27–32        → Must Have
Location: Hyderabad → Important
Education: Master's → Preferred
Height: 5'4"+     → Preferred
```

This will later allow the matching engine to calculate a score.

# 19. Step 8 - Contact & Privacy

Contact information should be separated from the public profile.

### Contact details

```
Mobile Number
Alternate Mobile
Email
Alternate Email
WhatsApp
```


### Address

```
Country
State
City
Area
Pincode
```

Do **not** expose the full address to other members.

Instead display:

Hyderabad, Telangana

# 20. Privacy Controls

Each sensitive field should have visibility rules.

Example:

```
Phone Number
    ↓
Private

Email
    ↓
Private

Income
    ↓
Approved Connections

Photos
    ↓
Members / Shortlisted / Private

Horoscope
    ↓
After Interest Accepted
```

Recommended visibility levels:

```
Public
Registered Members
Verified Members
Shortlisted Members
Accepted Connections
Matchmaker Only
Private
```


# 21. Step 9 - Photos

Photos are critical for a matrimonial platform.

Support:

```
Profile Photo
Gallery Photos
Family Photo
Additional Photos
```


### Profile photo rules

The system should validate:

```
Supported format
File size
Image dimensions
Image quality
```

Potential future AI validation:

```
Face detected
Multiple faces
Inappropriate image
Low-quality image
Duplicate image
```


# 22. Photo Privacy

Each photo can have its own visibility.

```
Photo #1
Visibility: Public

Photo #2
Visibility: Shortlisted

Photo #3
Visibility: Accepted Connections

Photo #4
Visibility: Private
```

This is particularly useful for a premium privacy-focused bureau.

# 23. Step 10 - Review & Submit

Before submission, show a complete profile preview.

Example:

```
--------------------------------
PROFILE REVIEW
--------------------------------

Basic Information        ✓
Personal Details         ✓
Family Details           ✓
Education                ✓
Career                   ✓
Lifestyle                ✓
Religion                 ✓
Partner Preferences      ✓
Contact Information      ✓
Photos                   ✓

Profile Completion: 96%

[ Edit Profile ]

[ Submit for Verification ]
```


# 24. Profile Completion Algorithm

The system should calculate completion dynamically.

Example:

| Section  | Weight  |
| Basic Information  | 15%  |
| Personal Details  | 10%  |
| Family  | 15%  |
| Education  | 10%  |
| Career  | 15%  |
| Lifestyle  | 10%  |
| Religion/Horoscope  | 10%  |
| Partner Preferences  | 10%  |
| Photos  | 5%  |
Total:

**100%**

Example:

```
Basic             15/15
Personal           8/10
Family            15/15
Education         10/10
Career            15/15
Lifestyle          7/10
Religion           5/10
Preferences       10/10
Photos             5/5

Total = 90%
```


# 25. Mandatory vs Optional Fields

Don't make everything mandatory.

### Mandatory MVP fields

```
First Name
Last Name
Gender
Date of Birth
Marital Status
Height
Mother Tongue
Country
State
City
Education
Occupation
Profile For
At least one Photo
Partner Age Preference
Partner Location Preference
```


### Optional

```
Weight
Hobbies
Family income
Exact income
Horoscope
Gothram
Social links
Additional photos
Detailed family information
```


# 26. Draft Saving

This is essential.

Every step should support:

```
Save & Continue
Save as Draft
Continue Later
```

Example:

User completes:

```
Basic Information ✓
Personal Details ✓
Family Details ✓
```

and closes the browser.

When they return:

```
Continue Profile

Profile Completion: 42%

Continue from:
Family Details
```


# 27. Validation

Validation should happen at multiple levels.

### Frontend validation

React should provide immediate feedback.

Example:

```
Date of Birth is required.
Please select your gender.
Please enter a valid mobile number.
```


### Backend validation

Never rely only on React validation.

http://ASP.NET  Core API must validate again.

Example:

```
POST /api/profiles
PUT /api/profiles/{id}
POST /api/profiles/{id}/submit
```


# 28. Duplicate Profile Detection

Very important for a marriage bureau.

Before creating a profile, check possible duplicates based on:

```
Mobile
Email
Date of Birth
Name
Gender
```

Example:

A profile with similar information already exists.

Admin/matchmaker can then choose:

```
View Existing
Merge
Create Anyway
Cancel
```


# 29. Verification

After submission:

```
Submitted
    ↓
Admin Review
    ↓
Verification
```

Verification checklist:

```
✓ Identity verified
✓ Mobile verified
✓ Email verified
✓ Photo verified
✓ Education verified
✓ Employment verified
✓ Documents verified
```

Each verification should have:

```
VerificationStatus
VerifiedBy
VerifiedAt
Remarks
```


# 30. Admin Review Screen

Admin should see:

```
------------------------------------
PROFILE REVIEW
------------------------------------

Candidate
Age
Location
Education
Career
Photos

Profile Completion: 94%

Verification:
Mobile        ✓
Email         ✓
Identity      Pending
Education     Pending
Career        Pending

Actions:

[ Approve ]
[ Reject ]
[ Request Changes ]
[ Suspend ]
```


# 31. Profile Audit History

Every important change should be tracked.

Example:

```
ProfileAudit

ProfileId
ChangedBy
ChangedAt
Section
Field
OldValue
NewValue
Action
```

Example:

```
Career
Annual Income
₹12 LPA → ₹15 LPA

Changed by:
Matchmaker

Date:
07-Oct-2026
```

For a premium bureau, this is extremely useful.

# 32. API Design

For your .NET 8 backend, I would initially structure the API like this:

```
/api/profiles
```


### Create

```
POST /api/profiles
```


### Get

```
GET /api/profiles/{profileId}
```


### Update

```
PUT /api/profiles/{profileId}
```


### Save section

```
PUT /api/profiles/{profileId}/basic
PUT /api/profiles/{profileId}/personal
PUT /api/profiles/{profileId}/family
PUT /api/profiles/{profileId}/education
PUT /api/profiles/{profileId}/career
PUT /api/profiles/{profileId}/lifestyle
PUT /api/profiles/{profileId}/religion
PUT /api/profiles/{profileId}/preferences
PUT /api/profiles/{profileId}/privacy
```


### Submit

```
POST /api/profiles/{profileId}/submit
```


### Photos

```
POST /api/profiles/{profileId}/photos
DELETE /api/profiles/{profileId}/photos/{photoId}
PUT /api/profiles/{profileId}/photos/{photoId}
```


### Verification

```
GET  /api/profiles/{profileId}/verification
POST /api/profiles/{profileId}/verification
```


# 33. Suggested Database Structure

Don't create one enormous Profile table.

Use a modular structure.

```
User
  │
  └── Profile
       │
       ├── ProfileBasic
       ├── ProfilePersonal
       ├── ProfileFamily
       ├── ProfileSibling
       ├── ProfileEducation
       ├── ProfileCareer
       ├── ProfileLifestyle
       ├── ProfileReligion
       ├── ProfileHoroscope
       ├── ProfilePreference
       ├── ProfileContact
       ├── ProfilePrivacy
       ├── ProfilePhoto
       ├── ProfileDocument
       ├── ProfileVerification
       └── ProfileAudit
```

This structure will scale much better.

# 34. Core Entity Relationship

```
User
 │
 │ 1
 │
 └──── 1 Profile
           │
           ├──── 1 Basic
           ├──── 1 Personal
           ├──── 1 Family
           │       │
           │       └──── * Siblings
           │
           ├──── * Education
           ├──── * Career
           ├──── 1 Lifestyle
           ├──── 1 Religion
           ├──── 1 Horoscope
           ├──── * Preferences
           ├──── 1 Contact
           ├──── 1 Privacy
           ├──── * Photos
           ├──── * Documents
           ├──── * Verification
           └──── * Audit
```


# 35. React Frontend Structure

For your React + TypeScript + React Query application:

```
src/
 ├── features/
 │    └── profile/
 │         ├── pages/
 │         │    ├── ProfileCreatePage.tsx
 │         │    ├── ProfileEditPage.tsx
 │         │    └── ProfilePreviewPage.tsx
 │         │
 │         ├── components/
 │         │    ├── BasicInformation.tsx
 │         │    ├── PersonalDetails.tsx
 │         │    ├── FamilyDetails.tsx
 │         │    ├── EducationDetails.tsx
 │         │    ├── CareerDetails.tsx
 │         │    ├── LifestyleDetails.tsx
 │         │    ├── ReligionDetails.tsx
 │         │    ├── PartnerPreferences.tsx
 │         │    ├── PrivacySettings.tsx
 │         │    ├── PhotoUpload.tsx
 │         │    ├── ProfileProgress.tsx
 │         │    └── ProfileReview.tsx
 │         │
 │         ├── hooks/
 │         ├── services/
 │         ├── types/
 │         └── validation/
```


# 36. Recommended UI

Use a **wizard/stepper** rather than one long page.

```
┌────────────────────────────────────────────┐
│ Create Your Profile                        │
├────────────────────────────────────────────┤
│                                            │
│ ● Basic ─ ● Personal ─ ○ Family ─ ○ Career│
│                                            │
│ Profile Completion                         │
│ ████████████░░░░░░ 62%                    │
│                                            │
│ First Name                                 │
│ [________________________]                 │
│                                            │
│ Date of Birth                              │
│ [________________________]                 │
│                                            │
│ Gender                                     │
│ [ Male ▼ ]                                 │
│                                            │
│                                            │
│ [Save Draft]             [Continue →]      │
└────────────────────────────────────────────┘
```


# 37. Important Business Rules

### BR-001

A profile cannot be published unless all mandatory fields are completed.

### BR-002

A profile must have at least one approved profile photograph before publishing.

### BR-003

Mobile number must be verified before profile submission.

### BR-004

A profile cannot be permanently deleted by a normal member.

Use:

```
Deactivate
```

instead.

### BR-005

Sensitive information must respect profile privacy settings.

### BR-006

Admin/matchmaker changes must be recorded in the audit history.

### BR-007

A rejected profile can be edited and resubmitted.

### BR-008

Only approved profiles should appear in normal matchmaking/search results.

### BR-009

Draft profiles must not appear in public search.

### BR-010

A suspended profile must immediately disappear from matchmaking.

# 38. MVP vs Future Version

For your **MVP**, I recommend implementing:

### MVP

```
✓ Basic Information
✓ Personal Information
✓ Family
✓ Education
✓ Career
✓ Lifestyle
✓ Religion
✓ Partner Preferences
✓ Contact
✓ Privacy
✓ Photos
✓ Draft
✓ Profile Completion %
✓ Submit
✓ Admin Approval
✓ Basic Verification
✓ Audit
```


### Phase 2

```
○ Horoscope document processing
○ Advanced privacy
○ AI photo validation
○ AI profile quality score
○ AI-generated profile summary
○ Employment verification
○ Education verification
○ Multiple family members
○ Advanced match preferences
```


### Phase 3

```
○ AI matchmaking
○ Compatibility score
○ Matchmaker recommendations
○ Relationship graph
○ Behavioral matching
○ Automated profile improvement
```


# 39. Profile Creation MVP Epic

For Jira, I would make this:

### **EPIC: Profile Management**

Then create these Features:

```
PF-01 Profile Creation Wizard
PF-02 Basic & Personal Information
PF-03 Family Information
PF-04 Education & Career
PF-05 Lifestyle & Religion
PF-06 Partner Preferences
PF-07 Contact & Privacy
PF-08 Photo Management
PF-09 Profile Completion
PF-10 Profile Submission
PF-11 Profile Verification
PF-12 Admin Profile Approval
PF-13 Profile Audit History
```

And then break each Feature into Tasks.

For example:

```
PF-01 Profile Creation Wizard

    Task
    ├── Create profile wizard UI
    ├── Create step navigation
    ├── Implement draft saving
    ├── Implement step validation
    ├── Implement progress indicator
    ├── Create profile API
    ├── Create Profile entity
    ├── Create EF Core configuration
    ├── Create migrations
    └── Create unit tests
```


# 40. Most Important Architecture Decision

I strongly recommend that you **do not make Profile Creation a single CRUD screen**.

Think of it as:

```
PROFILE
                       │
        ┌──────────────┼──────────────┐
        ↓              ↓              ↓
     Identity       Attributes     Preferences
        │              │              │
        ↓              ↓              ↓
     Basic         Family/Career   Partner
     Personal      Lifestyle       Criteria
     Contact       Religion
        │
        └──────────────┬──────────────┘
                       ↓
                 Privacy Layer
                       ↓
                 Verification
                       ↓
                    Approval
                       ↓
                  Matchmaking
```

This architecture will make the next modules-**Search & Filter, Matching Engine, Shortlist, Interest, Chat, Matchmaker Dashboard, Subscription and Admin**-much easier to build.

**The next logical brick after Profile Creation is **Profile Search & Discovery, because once profiles can be created, your MVP needs to let members/matchmakers find suitable profiles using the profile attributes and partner preferences.
