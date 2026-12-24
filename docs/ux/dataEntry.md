# Data Entry Portal: page UX

Users: Brokers, matchmakers and bureau staff. Generated from `design/ux/uxStandards.json`; see [UX standards](UX-STANDARDS.md).

### Workspace `/`

- **Audience:** staff
- **Purpose:** See today's work in my scope.
- **Must show:** Queues with counts: verification, onboarding, payments, interests; Recent members
- **Primary action:** Register walk-in
- **Visible options (3):** Queue card (pattern), Register walk-in, Find member
- **In popup / dropdown / sheet:** Branch (dropdown)
- **Premium on mobile (max 5):** Queue card (pattern), Register walk-in, Find member · More: Branch (dropdown)
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Staff sign in `/sign-in`

- **Audience:** guest
- **Purpose:** Staff sign-in.
- **Must show:** Phone code and password
- **Primary action:** Send code
- **Visible options (4):** Mobile code tab, Password tab, Send code, Forgot password
- **In popup / dropdown / sheet:** None
- **Premium on mobile (max 5):** Mobile code tab, Password tab, Send code, Forgot password
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Reset password `/forgot-password`

- **Audience:** guest
- **Purpose:** Recover staff access.
- **Must show:** Contact field
- **Primary action:** Send reset code
- **Visible options (2):** Send reset code, Back to sign in
- **In popup / dropdown / sheet:** None
- **Premium on mobile (max 5):** Send reset code, Back to sign in
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Members `/members`

- **Audience:** staff
- **Purpose:** Find any member in scope.
- **Must show:** Search box; Table: number, name, status, branch, completion
- **Primary action:** Open member
- **Visible options (4):** Search, Status (dropdown), Member row (pattern), Register walk-in
- **In popup / dropdown / sheet:** Branch, Export
- **Premium on mobile (max 5):** Search, Status (dropdown), Member row (pattern), Register walk-in · More: Branch, Export
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Edit member `/members/[userId]`

- **Audience:** staff
- **Purpose:** Edit every section with history.
- **Must show:** Member header with status; Section tabs with Edited markers; Change history
- **Primary action:** Save section
- **Visible options (4):** Section tabs (dropdown on mobile), Save section, History, Search for member
- **In popup / dropdown / sheet:** Preferences versions, Revert change, Suspend
- **Premium on mobile (max 5):** Section tabs (dropdown on mobile), Save section, History, Search for member · More: Preferences versions, Revert change, Suspend
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Register walk-in `/register`

- **Audience:** staff
- **Purpose:** Register a member at the branch.
- **Must show:** Phone, name, profile for; Branch placement
- **Primary action:** Register
- **Visible options (3):** Profile for (dropdown), Register, Cancel
- **In popup / dropdown / sheet:** None
- **Premium on mobile (max 5):** Profile for (dropdown), Register, Cancel
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Memberships `/memberships`

- **Audience:** staff
- **Purpose:** Find memberships server-side.
- **Must show:** Search; Membership rows
- **Primary action:** Open membership
- **Visible options (3):** Search, Type (dropdown), Membership row (pattern)
- **In popup / dropdown / sheet:** Export
- **Premium on mobile (max 5):** Search, Type (dropdown), Membership row (pattern) · More: Export
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Membership details `/memberships/[memberId]`

- **Audience:** staff
- **Purpose:** Manage managers and access.
- **Must show:** Member summary; Managers and grants
- **Primary action:** Save access
- **Visible options (3):** Save access, Add grant, Workspace tabs
- **In popup / dropdown / sheet:** Revoke grant, Status change
- **Premium on mobile (max 5):** Save access, Add grant, Workspace tabs · More: Revoke grant, Status change
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Onboarding cases `/onboarding`

- **Audience:** staff
- **Purpose:** Move members to publication.
- **Must show:** Cases with step progress and age
- **Primary action:** Open case
- **Visible options (2):** Status (dropdown), Case row (pattern)
- **In popup / dropdown / sheet:** Assign to me
- **Premium on mobile (max 5):** Status (dropdown), Case row (pattern) · More: Assign to me
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Onboarding case `/onboarding/[userId]`

- **Audience:** staff
- **Purpose:** Complete or override steps.
- **Must show:** Steps with status and evidence
- **Primary action:** Approve profile
- **Visible options (3):** Step row (pattern), Approve profile, Open member
- **In popup / dropdown / sheet:** Override step, Reject
- **Premium on mobile (max 5):** Step row (pattern), Approve profile, Open member · More: Override step, Reject
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Verification `/verification`

- **Audience:** staff
- **Purpose:** Review profiles, photos, documents and the checks members ask for.
- **Must show:** Tabs: profiles, photos, documents and checks with counts; Item preview
- **Primary action:** Approve
- **Visible options (4):** Tabs, Item card (pattern), Approve, Reject
- **In popup / dropdown / sheet:** Reject reason (sheet), Open member
- **Premium on mobile (max 5):** Tabs, Item card (pattern), Approve, Reject · More: Reject reason (sheet), Open member
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Profiles `/profiles`

- **Audience:** staff
- **Purpose:** Browse profiles by status.
- **Must show:** Profile rows with status
- **Primary action:** Open profile
- **Visible options (3):** Status (dropdown), Search, Profile row (pattern)
- **In popup / dropdown / sheet:** None
- **Premium on mobile (max 5):** Status (dropdown), Search, Profile row (pattern)
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Curate `/curation`

- **Audience:** staff
- **Purpose:** Recommend candidates for a member.
- **Must show:** Member picker; Candidates with scores
- **Primary action:** Recommend
- **Visible options (3):** Member (dropdown), Candidate card (pattern), Recommend
- **In popup / dropdown / sheet:** Hide candidate, Override score
- **Premium on mobile (max 5):** Member (dropdown), Candidate card (pattern), Recommend · More: Hide candidate, Override score
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Interests `/engagement`

- **Audience:** staff
- **Purpose:** Send and answer interests for assisted members.
- **Must show:** Member picker; Interests by state
- **Primary action:** Send interest for member
- **Visible options (4):** Member (dropdown), Tabs, Interest card (pattern), Send interest for member
- **In popup / dropdown / sheet:** Withdraw, Decline
- **Premium on mobile (max 5):** Member (dropdown), Tabs, Interest card (pattern), Send interest for member · More: Withdraw, Decline
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### My members `/desk`

- **Audience:** staff
- **Purpose:** See what each assigned member allows and what is waiting.
- **Must show:** Members with allowed actions and end date; Open proposals and change requests
- **Primary action:** Open member
- **Visible options (3):** Tabs (supervisors), Member row (pattern), Workload
- **In popup / dropdown / sheet:** None
- **Premium on mobile (max 5):** Tabs (supervisors), Member row (pattern), Workload
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Member service `/desk/[userId]`

- **Audience:** staff
- **Purpose:** Record permission, propose matches and read what was done.
- **Must show:** Current permission; Proposed matches with answers; Activity and past matchmakers
- **Primary action:** Record permission
- **Visible options (8):** Back to my members, Permission switches (pattern), For how long (dropdown), How they told you (dropdown), Record permission, Candidate (dropdown), Propose this match, Take back (pattern)
- **In popup / dropdown / sheet:** Withdraw permission, New matchmaker (dropdown), Change matchmaker
- **Premium on mobile (max 5):** Back to my members, Permission switches (pattern), For how long (dropdown), How they told you (dropdown), Record permission · More: Candidate (dropdown), Propose this match, Take back (pattern), Withdraw permission, New matchmaker (dropdown), Change matchmaker
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Workload `/desk/workload`

- **Audience:** staff
- **Purpose:** See each caseload and change the limit.
- **Must show:** Members and limit per matchmaker; Change requests
- **Primary action:** Save limit
- **Visible options (2):** Back to my members, Save limit (pattern)
- **In popup / dropdown / sheet:** None
- **Premium on mobile (max 5):** Back to my members, Save limit (pattern)
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Branches `/branches`

- **Audience:** staff
- **Purpose:** See every branch I may look at and what is waiting there.
- **Must show:** Members, matchmakers and open moves per branch; Open now and status
- **Primary action:** Open branch
- **Visible options (3):** Add branch, Moves, Branch row (pattern)
- **In popup / dropdown / sheet:** None
- **Premium on mobile (max 5):** Add branch, Moves, Branch row (pattern)
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Add a branch `/branches/new`

- **Audience:** staff
- **Purpose:** Set up a branch as a draft.
- **Must show:** What members see; Kind of branch and time zone
- **Primary action:** Add branch
- **Visible options (4):** Back to branches, Bureau (dropdown), Kind of branch (dropdown), Add branch
- **In popup / dropdown / sheet:** None
- **Premium on mobile (max 5):** Back to branches, Bureau (dropdown), Kind of branch (dropdown), Add branch
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Moves between branches `/branches/moves`

- **Audience:** staff
- **Purpose:** Answer requests to move a member.
- **Must show:** Member, both branches, who asked and why; Until when it is open
- **Primary action:** Accept member
- **Visible options (5):** Back to branches, Tabs, Accept member (pattern), Decline (pattern), Take back the request (pattern)
- **In popup / dropdown / sheet:** None
- **Premium on mobile (max 5):** Back to branches, Tabs, Accept member (pattern), Decline (pattern), Take back the request (pattern)
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Branch `/branches/[branchId]`

- **Audience:** staff
- **Purpose:** Keep the details, hours and people of one branch right.
- **Must show:** Status and open now; Members, matchmakers, staff and moves; History with who and why
- **Primary action:** Save details
- **Visible options (7):** Back to branches, Tabs, Save details, Save hours, Add hours, Add matchmaker, Open, pause or close
- **In popup / dropdown / sheet:** Matchmaker: change details, pause, archive
- **Premium on mobile (max 5):** Back to branches, Tabs, Save details, Save hours, Add hours · More: Add matchmaker, Open, pause or close, Matchmaker: change details, pause, archive
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Leads `/leads`

- **Audience:** staff
- **Purpose:** Follow up enquiries.
- **Must show:** Leads with source and next follow-up
- **Primary action:** Add lead
- **Visible options (3):** Stage (dropdown), Lead row (pattern), Add lead
- **In popup / dropdown / sheet:** Convert to member, Close
- **Premium on mobile (max 5):** Stage (dropdown), Lead row (pattern), Add lead · More: Convert to member, Close
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Payments `/payments`

- **Audience:** staff
- **Purpose:** Record and confirm offline payments and refunds.
- **Must show:** Tabs: awaiting, offline to confirm, refunds to approve
- **Primary action:** Record offline payment
- **Visible options (4):** Tabs, Payment row (pattern), Record offline payment, Confirm
- **In popup / dropdown / sheet:** Reject, Request refund
- **Premium on mobile (max 5):** Tabs, Payment row (pattern), Record offline payment, Confirm · More: Reject, Request refund
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### History `/history`

- **Audience:** staff
- **Purpose:** See and revert field changes.
- **Must show:** Changes: field, old, new, who, when
- **Primary action:** Revert
- **Visible options (3):** Filter (dropdown), Change row (pattern), Revert
- **In popup / dropdown / sheet:** None
- **Premium on mobile (max 5):** Filter (dropdown), Change row (pattern), Revert
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Account and experience `/account`

- **Audience:** staff
- **Purpose:** Manage my account and the member experience I control.
- **Must show:** Contacts and sessions; Experience switch for my bureau (tenant) or branch: Lean, Premium, Classic, with preview
- **Primary action:** Save
- **Visible options (4):** Experience (dropdown), Save, Change password, Sign out
- **In popup / dropdown / sheet:** Sign out other sessions
- **Premium on mobile (max 5):** Experience (dropdown), Save, Change password, Sign out · More: Sign out other sessions
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next
