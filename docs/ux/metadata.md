# Metadata Portal (Control Center): page UX

Users: Platform admins. Generated from `design/ux/uxStandards.json`; see [UX standards](UX-STANDARDS.md).

### Overview `/`

- **Audience:** platformAdmin
- **Purpose:** See platform health and statistics.
- **Must show:** Brick statistics cards; Alerts
- **Primary action:** Open area
- **Visible options (2):** Statistic card (pattern), Refresh
- **In popup / dropdown / sheet:** Period (dropdown)
- **Premium on mobile (max 5):** Statistic card (pattern), Refresh · More: Period (dropdown)
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Admin sign in `/sign-in`

- **Audience:** guest
- **Purpose:** Admin sign-in.
- **Must show:** Phone code and password
- **Primary action:** Send code
- **Visible options (4):** Mobile code tab, Password tab, Send code, Forgot password
- **In popup / dropdown / sheet:** None
- **Premium on mobile (max 5):** Mobile code tab, Password tab, Send code, Forgot password
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Reset password `/forgot-password`

- **Audience:** guest
- **Purpose:** Recover admin access.
- **Must show:** Contact field
- **Primary action:** Send reset code
- **Visible options (2):** Send reset code, Back to sign in
- **In popup / dropdown / sheet:** None
- **Premium on mobile (max 5):** Send reset code, Back to sign in
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Portal UI and experience `/portal-ui`

- **Audience:** platformAdmin
- **Purpose:** Control tabs, notices and the experience of each portal.
- **Must show:** Portal (dropdown); Experience switch: Royal, Premium, Classic with live preview; Hidden tabs; Maintenance notice; Draft vs published
- **Primary action:** Publish
- **Visible options (5):** Portal (dropdown), Experience (dropdown), Hidden tabs (dropdown), Save draft, Publish
- **In popup / dropdown / sheet:** Discard draft, Version history
- **Premium on mobile (max 5):** Portal (dropdown), Experience (dropdown), Hidden tabs (dropdown), Save draft, Publish · More: Discard draft, Version history
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Users `/users`

- **Audience:** platformAdmin
- **Purpose:** Manage accounts, roles and locks.
- **Must show:** Search; Users with role and status
- **Primary action:** Open user
- **Visible options (3):** Search, Role (dropdown), User row (pattern)
- **In popup / dropdown / sheet:** Lock, Unlock, Change role
- **Premium on mobile (max 5):** Search, Role (dropdown), User row (pattern) · More: Lock, Unlock, Change role
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Roles `/roles`

- **Audience:** platformAdmin
- **Purpose:** Define roles.
- **Must show:** Roles with permission counts
- **Primary action:** Create role
- **Visible options (2):** Role row (pattern), Create role
- **In popup / dropdown / sheet:** Duplicate, Retire
- **Premium on mobile (max 5):** Role row (pattern), Create role · More: Duplicate, Retire
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Permissions `/permissions`

- **Audience:** platformAdmin
- **Purpose:** Assign permissions to roles.
- **Must show:** Permission matrix by module
- **Primary action:** Save
- **Visible options (3):** Module (dropdown), Matrix toggles (pattern), Save
- **In popup / dropdown / sheet:** Reset role
- **Premium on mobile (max 5):** Module (dropdown), Matrix toggles (pattern), Save · More: Reset role
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Preference profiles `/preferences`

- **Audience:** platformAdmin
- **Purpose:** Allocate preference settings to users.
- **Must show:** Profiles and allocations
- **Primary action:** Publish
- **Visible options (3):** Profile (dropdown), Save draft, Publish
- **In popup / dropdown / sheet:** Discard
- **Premium on mobile (max 5):** Profile (dropdown), Save draft, Publish · More: Discard
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Back office `/back-office`

- **Audience:** platformAdmin
- **Purpose:** Work back-office cases.
- **Must show:** Cases by status
- **Primary action:** Open case
- **Visible options (2):** Status (dropdown), Case row (pattern)
- **In popup / dropdown / sheet:** Assign
- **Premium on mobile (max 5):** Status (dropdown), Case row (pattern) · More: Assign
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Master data `/master-data`

- **Audience:** platformAdmin
- **Purpose:** Maintain option lists.
- **Must show:** List (dropdown); Values with order
- **Primary action:** Add value
- **Visible options (3):** List (dropdown), Value row (pattern), Add value
- **In popup / dropdown / sheet:** Reorder, Retire
- **Premium on mobile (max 5):** List (dropdown), Value row (pattern), Add value · More: Reorder, Retire
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Member settings `/member-settings`

- **Audience:** platformAdmin
- **Purpose:** Member rules and limits.
- **Must show:** Settings grouped by area
- **Primary action:** Save
- **Visible options (2):** Area tabs, Save
- **In popup / dropdown / sheet:** Reset
- **Premium on mobile (max 5):** Area tabs, Save · More: Reset
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Profile fields `/profile-settings`

- **Audience:** platformAdmin
- **Purpose:** Field rules per level.
- **Must show:** Level (dropdown); Fields with required, visibility, lock
- **Primary action:** Save
- **Visible options (4):** Level (dropdown), Section (dropdown), Field row (pattern), Save
- **In popup / dropdown / sheet:** Reset to platform
- **Premium on mobile (max 5):** Level (dropdown), Section (dropdown), Field row (pattern), Save · More: Reset to platform
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Preference fields `/preference-fields`

- **Audience:** platformAdmin
- **Purpose:** Preference field rules.
- **Must show:** Level (dropdown); Fields
- **Primary action:** Save
- **Visible options (3):** Level (dropdown), Field row (pattern), Save
- **In popup / dropdown / sheet:** Reset to platform
- **Premium on mobile (max 5):** Level (dropdown), Field row (pattern), Save · More: Reset to platform
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Search filters `/search-fields`

- **Audience:** platformAdmin
- **Purpose:** Which filters members see.
- **Must show:** Level (dropdown); Filters
- **Primary action:** Save
- **Visible options (3):** Level (dropdown), Filter row (pattern), Save
- **In popup / dropdown / sheet:** Reset to platform
- **Premium on mobile (max 5):** Level (dropdown), Filter row (pattern), Save · More: Reset to platform
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Plans `/plans`

- **Audience:** platformAdmin
- **Purpose:** Version and publish plans.
- **Must show:** Plans with version, price and state
- **Primary action:** Create version
- **Visible options (3):** Plan row (pattern), Create version, Publish
- **In popup / dropdown / sheet:** Retire, Entitlements
- **Premium on mobile (max 5):** Plan row (pattern), Create version, Publish · More: Retire, Entitlements
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Payments `/payments`

- **Audience:** platformAdmin
- **Purpose:** Review orders and statistics.
- **Must show:** Statistics; Orders table
- **Primary action:** Open order
- **Visible options (2):** Status (dropdown), Order row (pattern)
- **In popup / dropdown / sheet:** Transactions, Webhooks
- **Premium on mobile (max 5):** Status (dropdown), Order row (pattern) · More: Transactions, Webhooks
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Gateway `/gateway`

- **Audience:** platformAdmin
- **Purpose:** Gateway provider and webhooks.
- **Must show:** Provider; Webhook URL; Recent receipts
- **Primary action:** Save
- **Visible options (3):** Provider (dropdown), Copy webhook URL, Save
- **In popup / dropdown / sheet:** Receipt details
- **Premium on mobile (max 5):** Provider (dropdown), Copy webhook URL, Save · More: Receipt details
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Matching `/matching`

- **Audience:** platformAdmin
- **Purpose:** Scoring weights and runs.
- **Must show:** Weights; Last run
- **Primary action:** Save weights
- **Visible options (3):** Weight fields (pattern), Save weights, Recalculate now
- **In popup / dropdown / sheet:** Run history
- **Premium on mobile (max 5):** Weight fields (pattern), Save weights, Recalculate now · More: Run history
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Engagement `/engagement`

- **Audience:** platformAdmin
- **Purpose:** Interest and shortlist limits.
- **Must show:** Limits by tier
- **Primary action:** Save
- **Visible options (2):** Area tabs, Save
- **In popup / dropdown / sheet:** Reset
- **Premium on mobile (max 5):** Area tabs, Save · More: Reset
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Tenants `/tenants`

- **Audience:** platformAdmin
- **Purpose:** Provision and run bureaus.
- **Must show:** Tenants with status and readiness
- **Primary action:** Create tenant
- **Visible options (3):** Status (dropdown), Tenant row (pattern), Create tenant
- **In popup / dropdown / sheet:** Activate, Suspend, Close
- **Premium on mobile (max 5):** Status (dropdown), Tenant row (pattern), Create tenant · More: Activate, Suspend, Close
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next

### Account `/account`

- **Audience:** platformAdmin
- **Purpose:** My account.
- **Must show:** Contacts and sessions
- **Primary action:** Save
- **Visible options (3):** Save, Change password, Sign out
- **In popup / dropdown / sheet:** Sign out other sessions
- **Premium on mobile (max 5):** Save, Change password, Sign out · More: Sign out other sessions
- **States:** loading: Skeleton of the page layout; empty: Says what is missing and offers the next step; error: Plain message with Try again; success: Confirms what changed and where to go next
