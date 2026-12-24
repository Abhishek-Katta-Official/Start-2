# Public Portal: page UX

Users: Guests, members and family managers. Generated from `design/ux/uxStandards.json`; see [UX standards](UX-STANDARDS.md).

### Welcome `/`

- **Audience:** everyone
- **Purpose:** Make a first impression and let people sign in or start.
- **Must show:** Full-screen looping wedding video (three clips, random order); Brand and one-line promise; Sign-in card on the page; Two paths: digital matrimony and local bureau; Trust signals: verified profiles, privacy, matchmakers
- **Primary action:** Sign in / Send code
- **Visible options (5):** Send code, Email and password tab, Begin your journey, Visit a bureau, Create an account
- **In popup / dropdown / sheet:** How it works, Plans, Success stories
- **Premium on mobile (max 5):** Send code, Email and password tab, Begin your journey, Visit a bureau, Create an account · More: How it works, Plans, Success stories
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Sign in `/sign-in`

- **Audience:** guest
- **Purpose:** Sign in by phone code or password.
- **Must show:** Mobile code and password tabs; Development code notice in development only
- **Primary action:** Send code
- **Visible options (5):** Mobile code tab, Password tab, Send code, Forgot password, Create an account
- **In popup / dropdown / sheet:** None
- **Premium on mobile (max 5):** Mobile code tab, Password tab, Send code, Forgot password, Create an account
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Create an account `/register`

- **Audience:** guest
- **Purpose:** Register with a verified phone or email.
- **Must show:** Who the profile is for; Name, phone, email, password; Consent wording
- **Primary action:** Create account
- **Visible options (3):** Profile for (dropdown), Create account, Sign in instead
- **In popup / dropdown / sheet:** Consent details
- **Premium on mobile (max 5):** Profile for (dropdown), Create account, Sign in instead · More: Consent details
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Reset password `/forgot-password`

- **Audience:** guest
- **Purpose:** Recover access with a code.
- **Must show:** Contact field; Code and new password step
- **Primary action:** Send reset code
- **Visible options (2):** Send reset code, Back to sign in
- **In popup / dropdown / sheet:** None
- **Premium on mobile (max 5):** Send reset code, Back to sign in
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Choose your path `/path`

- **Audience:** signedIn
- **Purpose:** Choose self-service matrimony or a local bureau.
- **Must show:** Two path cards with what each includes; Price hint per path
- **Primary action:** Continue with the chosen path
- **Visible options (3):** Digital matrimony, Local bureau, Continue
- **In popup / dropdown / sheet:** Compare paths
- **Premium on mobile (max 5):** Digital matrimony, Local bureau, Continue · More: Compare paths
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Your onboarding `/onboarding`

- **Audience:** signedIn
- **Purpose:** Show what is left before the profile is published.
- **Must show:** Progress percent; Remaining steps with status; Who reviews and when
- **Primary action:** Continue next step
- **Visible options (3):** Continue next step, Step rows (pattern), Edit profile
- **In popup / dropdown / sheet:** Talk to a matchmaker
- **Premium on mobile (max 5):** Continue next step, Step rows (pattern), Edit profile · More: Talk to a matchmaker
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Profile wizard `/profile-wizard`

- **Audience:** signedIn
- **Purpose:** Build the profile in ten short steps.
- **Must show:** Step indicator (n of 10); Only the current step's fields; Mandatory profile photo step
- **Primary action:** Save and continue
- **Visible options (4):** Back, Save and continue, Step fields (dropdowns), Skip for now
- **In popup / dropdown / sheet:** Jump to step (dropdown)
- **Premium on mobile (max 5):** Back, Save and continue, Step fields (dropdowns), Skip for now · More: Jump to step (dropdown)
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### My profile `/profile`

- **Audience:** signedIn
- **Purpose:** Manage my profile, photos and publication.
- **Must show:** Profile photo (required) and gallery; Status and completion; Missing fields; Section tabs
- **Primary action:** Submit for review / Save
- **Visible options (6):** Section tabs (dropdown on mobile), Save, Upload profile photo, Add to gallery, Submit for review, Preview as others see it
- **In popup / dropdown / sheet:** Version history, Unpublish, Privacy settings
- **Premium on mobile (max 5):** Section tabs (dropdown on mobile), Save, Upload profile photo, Add to gallery, Submit for review · More: Preview as others see it, Version history, Unpublish, Privacy settings
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Member profile `/profile-view/[profileId]`

- **Audience:** signedIn
- **Purpose:** Decide whether to send interest.
- **Must show:** Portrait, name, age, city; Highlights: profession, education, religion, mother tongue, height; Gallery or how to ask for photos; Sections: personal, family, career, lifestyle, horoscope; Compatibility when available
- **Primary action:** Send interest
- **Visible options (5):** Send interest, Shortlist, Open photo, Request photos, Section tabs
- **In popup / dropdown / sheet:** Block, Report, Not interested, Share with family
- **Premium on mobile (max 5):** Send interest, Shortlist, Open photo, Request photos, Section tabs · More: Block, Report, Not interested, Share with family
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Partner preferences `/preferences`

- **Audience:** signedIn
- **Purpose:** Say who I am looking for.
- **Must show:** Must-have vs preferred criteria; Draft vs active state; Conflicts and exclusions
- **Primary action:** Activate preferences
- **Visible options (4):** Criteria (dropdowns), Save draft, Activate preferences, Section tabs
- **In popup / dropdown / sheet:** Version history, Reset to defaults, Pause
- **Premium on mobile (max 5):** Criteria (dropdowns), Save draft, Activate preferences, Section tabs · More: Version history, Reset to defaults, Pause
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Search `/search`

- **Audience:** signedIn
- **Purpose:** Find candidates with filters.
- **Must show:** Result cards with photo, name, age, city, score; Applied filters summary; Search, Saved and History tabs
- **Primary action:** Search
- **Visible options (6):** Tabs: Search / Saved / History, Mode (dropdown), Filters (dropdown sheet), Search, Result card (pattern), Save search
- **In popup / dropdown / sheet:** Sort, Include contacted, Clear filters
- **Premium on mobile (max 5):** Tabs: Search / Saved / History, Mode (dropdown), Filters (dropdown sheet), Search, Result card (pattern) · More: Save search, Sort, Include contacted, Clear filters
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Today's matches `/matches`

- **Audience:** signedIn
- **Purpose:** Review daily recommendations.
- **Must show:** Match cards with photo, score and top reasons; Refresh time
- **Primary action:** Send interest
- **Visible options (4):** Match card (pattern), Send interest, Why?, Refresh
- **In popup / dropdown / sheet:** Not interested, Shortlist, View profile
- **Premium on mobile (max 5):** Match card (pattern), Send interest, Why?, Refresh · More: Not interested, Shortlist, View profile
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Interests `/interests`

- **Audience:** signedIn
- **Purpose:** Answer and follow interests.
- **Must show:** Received / Sent / Connected tabs; Counts per tab; Expiry and reply nudge
- **Primary action:** Accept
- **Visible options (4):** Tabs, Interest card (pattern), Accept, Decline
- **In popup / dropdown / sheet:** Withdraw, View profile, Message, Decline reason (sheet)
- **Premium on mobile (max 5):** Tabs, Interest card (pattern), Accept, Decline · More: Withdraw, View profile, Message, Decline reason (sheet)
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Shortlists `/shortlists`

- **Audience:** signedIn
- **Purpose:** Keep private lists of profiles.
- **Must show:** Lists with counts; Default list first
- **Primary action:** Create list
- **Visible options (3):** List card (pattern), Create list, Compare
- **In popup / dropdown / sheet:** Rename, Delete list
- **Premium on mobile (max 5):** List card (pattern), Create list, Compare · More: Rename, Delete list
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Shortlist `/shortlists/[shortlistId]`

- **Audience:** signedIn
- **Purpose:** Review, tag and compare saved profiles.
- **Must show:** Entries with photo, priority, status; Notes and tags; Reminders
- **Primary action:** Compare selected
- **Visible options (4):** Entry card (pattern), Filter (dropdown), Compare selected, Add note
- **In popup / dropdown / sheet:** Tags, Reminder, Move, Remove
- **Premium on mobile (max 5):** Entry card (pattern), Filter (dropdown), Compare selected, Add note · More: Tags, Reminder, Move, Remove
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Chats `/chat`

- **Audience:** signedIn
- **Purpose:** See conversations with connections.
- **Must show:** Conversations with last message, time and unread count; Pinned first; Live updates; refreshes every 10 seconds only when live updates are paused
- **Primary action:** Open conversation
- **Visible options (2):** Conversation row (pattern), Filter (dropdown)
- **In popup / dropdown / sheet:** Mute, Archive, Pin
- **Premium on mobile (max 5):** Conversation row (pattern), Filter (dropdown) · More: Mute, Archive, Pin
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Conversation `/chat/[conversationId]`

- **Audience:** signedIn
- **Purpose:** Talk with a connection.
- **Must show:** Messages in order with read state; Sent or Delivered under my last message; Composer; Safety reminder; A quiet note when live updates are paused
- **Primary action:** Send
- **Visible options (3):** Composer, Send, View profile
- **In popup / dropdown / sheet:** Edit or delete message, Mute, Report, Block
- **Premium on mobile (max 5):** Composer, Send, View profile · More: Edit or delete message, Mute, Report, Block
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Photo requests `/photo-requests`

- **Audience:** signedIn
- **Purpose:** Answer requests to see my photos.
- **Must show:** Received and sent requests; Requester summary
- **Primary action:** Approve
- **Visible options (4):** Tabs, Request card (pattern), Approve, Decline
- **In popup / dropdown / sheet:** Revoke, View profile
- **Premium on mobile (max 5):** Tabs, Request card (pattern), Approve, Decline · More: Revoke, View profile
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Verification `/verification`

- **Audience:** signedIn
- **Purpose:** Have a profile detail compared with a document.
- **Must show:** Each check with its status; What others will read when it is approved; How the document is used and when it is deleted
- **Primary action:** Get this checked
- **Visible options (4):** Check card (pattern), Get this checked, Choose a document, Send for review
- **In popup / dropdown / sheet:** Ask for a second review, Withdraw
- **Premium on mobile (max 5):** Check card (pattern), Get this checked, Choose a document, Send for review · More: Ask for a second review, Withdraw
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### My matchmaker `/matchmaker`

- **Audience:** signedIn
- **Purpose:** See who looks after you, give permission and answer proposed matches.
- **Must show:** Who your matchmaker is and since when; What they may do for you and until when; Proposed matches with the reason; What was done for you
- **Primary action:** Save
- **Visible options (5):** Permission switches (pattern), For how long (dropdown), Save, Interested (pattern), Not for me (pattern)
- **In popup / dropdown / sheet:** Ask for another matchmaker, Withdraw permission, View profile, Why not (dropdown)
- **Premium on mobile (max 5):** Permission switches (pattern), For how long (dropdown), Save, Interested (pattern), Not for me (pattern) · More: Ask for another matchmaker, Withdraw permission, View profile, Why not (dropdown)
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Privacy centre `/privacy`

- **Audience:** signedIn
- **Purpose:** Control visibility, blocks and consents.
- **Must show:** Who sees photos, contact, online status; Blocked members; Consents with dates
- **Primary action:** Save privacy settings
- **Visible options (3):** Audience choices (dropdowns), Save privacy settings, Section tabs
- **In popup / dropdown / sheet:** Unblock, Withdraw consent, Download my data, Delete account
- **Premium on mobile (max 5):** Audience choices (dropdowns), Save privacy settings, Section tabs · More: Unblock, Withdraw consent, Download my data, Delete account
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Notifications `/notifications`

- **Audience:** signedIn
- **Purpose:** See what happened and act on it.
- **Must show:** Notifications newest first with time and an unread marker; Unread count; Grouped items with their count (for example 3 new interests); A quiet note when live updates are paused
- **Primary action:** Open notification
- **Visible options (4):** Notification row (pattern), Category filter (dropdown), Mark all read, Settings
- **In popup / dropdown / sheet:** Mark read, Dismiss
- **Premium on mobile (max 5):** Notification row (pattern), Category filter (dropdown), Mark all read, Settings · More: Mark read, Dismiss
- **States:** loading: Skeleton of five notification rows; empty: You're all caught up. New interests, messages and updates appear here.; error: Couldn't load notifications. Try again.; success: All marked as read

### Notification settings `/notifications/preferences`

- **Audience:** signedIn
- **Purpose:** Choose which alerts reach me, where and when.
- **Must show:** Each category with a switch per enabled channel; Security alerts shown as always on; Quiet hours and time zone; Marketing needs consent, with a link to Privacy
- **Primary action:** Save settings
- **Visible options (4):** Channel switches (pattern), Quiet hours (start and end dropdowns), Time zone (dropdown), Save settings
- **In popup / dropdown / sheet:** Reset to defaults, Manage consents
- **Premium on mobile (max 5):** Channel switches (pattern), Quiet hours (start and end dropdowns), Time zone (dropdown), Save settings · More: Reset to defaults, Manage consents
- **States:** loading: Skeleton of the settings grid; empty: Defaults are shown until you change them; error: Couldn't load your settings. Try again.; success: Notification settings saved

### Plans `/plans`

- **Audience:** everyone
- **Purpose:** Choose a plan.
- **Must show:** Plan cards with price, period and top entitlements; Current plan marked; Recommended plan highlighted
- **Primary action:** Choose plan
- **Visible options (3):** Plan card (pattern), Choose plan, Billing period (toggle)
- **In popup / dropdown / sheet:** Compare all features, Talk to us
- **Premium on mobile (max 5):** Plan card (pattern), Choose plan, Billing period (toggle) · More: Compare all features, Talk to us
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Checkout `/checkout`

- **Audience:** signedIn
- **Purpose:** Pay for a plan.
- **Must show:** Plan, price, taxes and total; Secure payment note
- **Primary action:** Pay now
- **Visible options (2):** Pay now, Change plan
- **In popup / dropdown / sheet:** Pay at a branch
- **Premium on mobile (max 5):** Pay now, Change plan · More: Pay at a branch
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Payment status `/payments/return`

- **Audience:** signedIn
- **Purpose:** Confirm the payment result.
- **Must show:** Order number and status; What happens next
- **Primary action:** Go to my plan
- **Visible options (2):** Go to my plan, Payment history
- **In popup / dropdown / sheet:** None
- **Premium on mobile (max 5):** Go to my plan, Payment history
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Payment history `/payments`

- **Audience:** signedIn
- **Purpose:** See past payments and refunds.
- **Must show:** Orders with date, amount and status
- **Primary action:** View order
- **Visible options (2):** Order row (pattern), Filter (dropdown)
- **In popup / dropdown / sheet:** Download receipt, Request refund
- **Premium on mobile (max 5):** Order row (pattern), Filter (dropdown) · More: Download receipt, Request refund
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Local bureau `/bureau`

- **Audience:** everyone
- **Purpose:** Find a branch and book assisted service.
- **Must show:** Branches with city and hours; What a matchmaker does; Service price
- **Primary action:** Book bureau service
- **Visible options (3):** City (dropdown), Branch card (pattern), Book bureau service
- **In popup / dropdown / sheet:** Call branch, Directions
- **Premium on mobile (max 5):** City (dropdown), Branch card (pattern), Book bureau service · More: Call branch, Directions
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Our branches `/branches`

- **Audience:** signedIn
- **Purpose:** Find a branch, see when it is open, and answer a request to move.
- **Must show:** Open now or when it opens; Address, hours, closed dates and phone; An open request to move, with the choice to stay
- **Primary action:** Choose a branch and matchmaker
- **Visible options (5):** City (dropdown), When (dropdown), Branch card (pattern), Call (pattern), Stay at my branch (pattern)
- **In popup / dropdown / sheet:** None
- **Premium on mobile (max 5):** City (dropdown), When (dropdown), Branch card (pattern), Call (pattern), Stay at my branch (pattern)
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### My memberships `/memberships`

- **Audience:** signedIn
- **Purpose:** Switch between my profile and family members I manage.
- **Must show:** Members I manage with relation and access
- **Primary action:** Register a family member
- **Visible options (3):** Membership card (pattern), Register a family member, Accept invitation
- **In popup / dropdown / sheet:** Leave, Access details
- **Premium on mobile (max 5):** Membership card (pattern), Register a family member, Accept invitation · More: Leave, Access details
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Register a family member `/memberships/new`

- **Audience:** signedIn
- **Purpose:** Create a profile for a relative.
- **Must show:** Relationship; Member details; Access I will have
- **Primary action:** Register
- **Visible options (3):** Relationship (dropdown), Register, Cancel
- **In popup / dropdown / sheet:** None
- **Premium on mobile (max 5):** Relationship (dropdown), Register, Cancel
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Manage membership `/memberships/[memberId]`

- **Audience:** signedIn
- **Purpose:** Manage a member I look after.
- **Must show:** Member summary; Managers and their access; Workspace tabs
- **Primary action:** Open workspace
- **Visible options (3):** Workspace tabs (dropdown on mobile), Invite a manager, Open workspace
- **In popup / dropdown / sheet:** Change access, Remove manager
- **Premium on mobile (max 5):** Workspace tabs (dropdown on mobile), Invite a manager, Open workspace · More: Change access, Remove manager
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Accept invitation `/invitation`

- **Audience:** signedIn
- **Purpose:** Join as a manager with a code.
- **Must show:** Code field; What access the invitation gives
- **Primary action:** Accept invitation
- **Visible options (2):** Accept invitation, Cancel
- **In popup / dropdown / sheet:** None
- **Premium on mobile (max 5):** Accept invitation, Cancel
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Account `/account`

- **Audience:** signedIn
- **Purpose:** Manage sign-in, contacts and sessions.
- **Must show:** Contacts and verification; Active sessions; Experience in use (read-only)
- **Primary action:** Save
- **Visible options (4):** Section tabs, Save, Change password, Sign out
- **In popup / dropdown / sheet:** Sign out other sessions, Delete account
- **Premium on mobile (max 5):** Section tabs, Save, Change password, Sign out · More: Sign out other sessions, Delete account
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next
