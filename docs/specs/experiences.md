# Experiences: Lean, Premium and Classic structures

Status: requirements baseline v2.0 (lifecycle step 3, 2026-12-13). v2.0 replaces the ornate Royal look and structure with **Lean** (section 0) at the owner's request: the Royal maroon, parchment and gold, serif headlines, seals and ornaments are retired. Stories BL-07-09, BL-18-15 to BL-18-17, BL-19-06 to BL-19-14, BL-07-08 and BL-21-05 in `jira/plan/backlog/04-portals.json`. Gaps in [docs/gaps/experiences.md](../gaps/experiences.md). Owner decisions R-29 to R-35 in [OWNER-REQUESTS.md](../requests/OWNER-REQUESTS.md).

Written for designers and frontend engineers. The source of page content is `design/ux/uxStandards.json` (rules UX-01 to UX-13, generated into [docs/ux/UX-STANDARDS.md](../ux/UX-STANDARDS.md) and [docs/ux/public.md](../ux/public.md)). The look (colours, radius, shadow) comes from the `experiences` block of `design/tokens/tokens.json`; this document defines the **structure**: navigation model, page templates, where content and actions sit, and motion.

## 0. Visual direction: lean premium (v2.0)

Premium comes from restraint, not decoration. The member's photos are the only rich colour on a page; everything around them is quiet, precise and spacious.

| Rule | Requirement |
|------|-------------|
| VD-01 Palette | Porcelain background `#FAFAF9`, white surfaces `#FFFFFF`, ink text and primary actions `#18181B`, muted text `#71717A`, hairlines `#E7E5E4`. **One accent**, rosewood `#B4325E` (tint `#FBEAF0`), used only for the match score, the active marker, links, the recommended plan outline and unread counts. Status colours (success, warning, danger, info) only on badges and notices. Token keys keep their names (`gold` is the accent slot). |
| VD-02 Type | Inter everywhere. Display 40/46 and 30/36, headline 22/28, title 17/24, all 600 with tight tracking (-1.2 to -0.2); body 15/22 400; labels 13/18 500; overline 11/16 600, tracking 1.2, muted. No serif, no italics, at most two weights per component. |
| VD-03 Surfaces | Flat white cards with a 1 px hairline border, radius 12 (sm 8, lg 20 for photo cards and sheets, pill for chips). Shadow only on raised layers (menus, sheets, sticky bars): `0 12 32 -8` ink at 16%. No gradients on chrome, no ornament dividers, no seals, no gold frames and no full-surface textures; the only decoration is the textile accents of VD-10. |
| VD-04 Space | 8 px grid. Section gaps 32 (laptop) / 24 (phone); card padding 24 / 16. A page shows at most three content sections above the fold. |
| VD-05 Actions | Primary: solid ink button (pill on photo-led cards). Secondary: white with hairline. Tertiary: text link in ink with an underline on hover. One primary per page (UX-01). |
| VD-06 Navigation | Light: white sidebar or bar with a hairline edge; items are muted text with an outline icon; the active item gets a mist (`#F4F4F5`) fill and ink text. Brand is the word mark "Matrimony" in Inter 600. |
| VD-07 Photography | Photos lead: portraits 4:5 with radius 12-20, no frames. Hero photos may carry a dark scrim (ink, 0-55%) so white text stays at 4.5:1. |
| VD-08 Iconography | One outline icon set, 1.5 px stroke, 20 px in navigation and 16 px inline. No emoji or decorative glyphs. |
| VD-10 Textile accents | Our signature. Tiny details from Indian textiles on **small areas only**, in the thread colours rosewood `#B4325E`, marigold `#C98A2E`, indigo `#2E3A6B`, ivory `#F3E9DC` and leaf `#4F7A5A` (`textile` block in `tokens.json`): **Ikat border** (Pochampally; 4-12 px band) on the top edge of the sign-in card and the phone tab bar; **Kantha stitch** (8 px running-stitch rule) under the brand in the sidebar and under section titles; **Butta** paisley (14-24 px, block print) as the bullet before overlines and the empty-state mark; **Jaali lattice** (corner up to 120 px at 6-12% opacity) on hero banners, the welcome sign-in card and the profile hero; **Zari edge** (7 px scalloped border, Kanjivaram) on featured cards only (recommended plan, highlighted path). At most two accents per screen on phone and three on laptop; never behind body text; Public Portal only (the staff portals stay plain); decorative, so hidden from screen readers, and hidden in high-contrast mode. |
| VD-11 Light and dark mode | Every Public Portal experience (Lean, Premium, Classic) ships in **Light** and **Dark** with the same structure, content and actions; only colours, shadows and textile threads change (`modes` block in `tokens.json`). **Choice:** follows the device setting by default; members choose Light, Dark or System in Account (Appearance), kept on the device and applied before the first paint, so there is no flash of the wrong mode on web or native. **Dark palette (Lean):** background `#0E0E11`, surface `#17171B`, muted surface `#1F1F24`, hairline `#2A2A31`, text `#F4F4F5`, muted text `#A1A1AA`, primary buttons light `#F4F4F5` with dark label, accent rosewood lifted to `#E26A8F`; Premium dark is warm ink with champagne `#D8BE86`; Classic dark is navy paper `#0B1220` with rose `#FB7185`. **Rules:** never pure black; elevation by lighter surfaces with subtle shadows; WCAG AA in both modes (4.5:1 text, 3:1 icons, input borders and focus rings); photos and videos never inverted or dimmed, with a 1 px hairline in dark; status colours and textile threads use their dark values; switching cross-fades colours in 200 ms without moving layout (reduced motion: instant). Staff portals keep their single mode for now. |
| VD-12 Textile button hover | Every Public Portal button (Primary, Gold, Secondary, Ghost) reveals a hand-made textile on **hover, keyboard focus-visible and press (touch)**, from the Figma file "Traditional Textile Button Hover Backgrounds" (images in `design/assets/textile-hover/`, mapping in the `buttonHover` block of `tokens.json`). **Patterns:** Lean uses **Banarasi Paisley** (oxblood silk, zari paisley), Premium **Zardozi Jasmine** (charcoal and champagne), Classic **Kalamkari Bloom** (indigo botanicals); Gold celebration buttons (Send interest, Accept, Choose plan, Pay now) use **Peacock & Lotus** (emerald silk) in every experience. **Overlay:** light mode 64% white with ink label `#29211A`; dark mode 32% black with ivory label `#FFF7E6`, so the label keeps 4.5:1. The pattern covers the button, keeps its size, radius and label, and cross-fades in 180 ms ease-out (instant with reduced motion). **Not applied** to disabled or destructive buttons, icon-only buttons, chips, text links or controls under 36 px tall. The label stays in Inter (VD-02); the source file's Playfair labels are not used. |
| VD-09 Experiences | Lean is the default and the built-in fallback. Premium and Classic keep their structures but use the same lean rules: Premium is ink and white with a sparing champagne accent; Classic is white paper, navy ink and near-square corners. |

Tokens: `design/tokens/tokens.json` (Public Portal base and `experiences`). The Data Entry and Metadata portals live in `design/tokens/staffPortals.json` and are not changed by this direction except that their headlines now use Inter, as their themes already required.

### 0.1 Light and dark mode: detailed requirements (VD-11)

| ID | Requirement |
|----|-------------|
| DM-01 Resolution | The mode is resolved in this order: the member's choice on this device (Light or Dark), else the device setting (System), else Light. Platform admins may set a different default for guests and new members (R-36). |
| DM-02 Choice | Account → Appearance offers System, Light and Dark as SegmentedTabs; the change applies at once without reloading data or losing form state. Guests reach the same choice from the menu footer. |
| DM-03 Storage | The choice is kept on the device only (web local storage key `matrimony.colorMode`, native `expo-secure-store`); it is not sent to the server, so signing in on a new device starts from System. Signing out keeps it. |
| DM-04 No flash | Web: an inline script in the HTML head sets `data-color-mode` and `color-scheme` before the first paint; native: the mode is read before the splash screen hides. The first frame is always in the final mode. |
| DM-05 Live change | When the choice is System, a change of the device setting while the portal is open switches the mode within one second with the 200 ms cross-fade. |
| DM-06 Browser and OS chrome | `<meta name="theme-color">` and `color-scheme` follow the mode; the native status bar uses light content in dark mode and dark content in light mode; the Android navigation bar uses the surface colour. |
| DM-07 Splash | The native splash screen and the web loading screen use the background of the resolved mode; the app icon does not change. |
| DM-08 Token coverage | Every colour, gradient, shadow, overlay/backdrop, focus ring, selection, disabled state, skeleton, data accent and textile thread has a dark value. `npm run design:build` fails when a light token has no dark value, and screens use tokens only (no raw colours). |
| DM-09 Components | Every `@matrimony/ui` component is reviewed in both modes: inputs (placeholder, error, disabled, focus), buttons (all variants and hover states), cards, sheets and popups (backdrop 60% black in dark, 45% ink in light), toasts and notices, badges and status pills, tabs, navigation (sidebar, top bar, masthead, tab bar), skeletons, charts and the chat bubbles (own bubble uses the accent tint in dark). |
| DM-10 Media | Photos and videos are never inverted, filtered or dimmed; in dark mode they get a 1 px hairline. The brand mark has a light and a dark version; empty-state art and textile accents use the dark threads; the welcome video scrim is 55% ink in light and 65% black in dark. |
| DM-11 Outside the portal | Emails, SMS, WhatsApp and push messages, PDF and CSV exports, print and the payment provider's hosted page stay in light; printing a page always prints light. |
| DM-12 Accessibility | Both modes meet WCAG 2.2 AA (4.5:1 text, 3:1 large text, icons, input borders and focus rings); high-contrast settings on the device override the textile accents and overlays; the Appearance control is labelled and announced. |
| DM-13 Staff portals | The Data Entry and Metadata portals keep their current single look until R-37 is decided; their Portal UI preview lets staff see a member page in Light and Dark. |
| DM-14 Testing | Playwright runs the key pages (welcome, sign in, matches, profile view, my profile, chat, plans, checkout) in both modes with `emulateMedia({ colorScheme })`, checks contrast with axe and compares screenshots; a unit test checks the resolution order and storage. |
| DM-15 Figma | The generator's menu has "Generate light and dark themes", "Generate light theme only" and "Generate dark theme only" (`design/figma-plugin/manifest.json`). Every generated node, style and variable collection is tagged with its mode, so a single-mode run replaces only that mode and places it beside the other. Dark themes are named "<Experience> Dark" and each has its own variable collection with a "Dark" mode (free plan: one mode per collection). |

## 1. Principles

- **One page, three structures (UX-13).** Every Public Portal route renders the same content, hooks and data in all three experiences. Only the shell (navigation frame) and the page template layout change. No page has experience-specific business logic, and no experience hides a must-show item.
- **UX first.** For every page the template places the page's `mustShow` items above the fold (UX-06), keeps exactly one primary action in the experience's primary position (UX-01), shows only the page's `visible` options within the experience's budget for the device (UX-02) and puts `overflow` into the experience's overflow container (UX-03, UX-04).
- **Staff choose, members experience.** Members never see a switch. Platform admins set the platform default in the Metadata Portal; bureau staff set their bureau's experience in the Data Entry Portal (section 7). The Public Portal Account page shows the experience in use, read-only.
- **Motion everywhere, never in the way (UX-09).** One motion system in `@matrimony/ui` for all three portals on web, Android and iOS (section 8).

## 2. Action budgets (from uxStandards.json)

Visible clickable options in the content area, navigation excluded (laptop / tablet / phone):

| Experience | Budget | Navigation budget | Overflow pattern |
|------------|--------|-------------------|------------------|
| Lean | 2-12 / 2-10 / 2-6 | Sidebar: at most 15 links under at most 5 headings | OverflowMenu popup on cards; SelectField for choices; bottom sheet on phone |
| Premium | 2-10 / 2-8 / 2-5 | Top bar: at most 5 links plus a Menu dropdown; phone shows the Menu only | More popup, dropdown or bottom sheet; cards show one action plus More |
| Classic | 2-8 / 2-7 / 2-5 | Masthead tab row: at most 7 tabs plus a More tab | Text links under the section or a More dropdown |

A page's `visible` list is ordered by importance. When a device budget is smaller than the list, the trailing items move into the overflow container of that experience, before the page's own `overflow` items. Only two pages exceed a budget today (Premium and Classic phone, max 5): `/profile` moves "Preview as others see it" and `/search` moves "Save search" into overflow (section 6).

## 3. Shells

The shell is the frame around the page: navigation, header, account entry, More menu and safe areas. One component, `ExperienceShell` (`@matrimony/ui` layout), picks the shell for the resolved experience and the device class from `useDeviceClass()`. The page content is mounted once at a stable position in the tree, so switching the shell never remounts the page (no lost form state, no data reload).

### 3.1 Lean (sidebar)

A white sidebar with a hairline right edge (VD-06): word mark at the top, muted group headings, outline icon plus label per item, the active item on a mist fill. No gradient, no seals.

| Device | Navigation | Header | Account and sign-in | More menu | Safe areas |
|--------|------------|--------|---------------------|-----------|------------|
| Laptop (>= 1024) | Left sidebar, three states (below), grouped under the five navigation groups (Discover, Connect, My profile, Membership, Account) | No top header; the page title lives in the content header card | Account chip pinned at the sidebar foot (avatar, name, Sign out in its OverflowMenu); guests see a Sign in button | Sidebar groups are the menu; page overflow lives in each page | Sidebar respects the top inset on native tablets in landscape |
| Tablet (768-1023) | Sidebar becomes a slide-in drawer from the left (280 px, backdrop) | Compact header: menu button, brand mark, page title | Avatar button at the header right opens the account popup | Drawer | Header under the top inset |
| Phone (< 768) | Bottom tab bar: four tabs (Discover, Matches, Interests, Chat) plus Menu that opens the drawer | Compact header with brand mark and title | Avatar in the header; guests see Sign in in the header | Menu tab opens the drawer with every group | Tab bar above the bottom inset; header below the top inset |

Sidebar states on laptop:

| State | Width | Shows | How to reach it |
|-------|-------|-------|-----------------|
| Open | 260 px | Brand, group headings, icon plus label, account chip | Default on first visit; toggle button in the sidebar header |
| Collapsed | 76 px | A rail of 20 px line icons, tooltip with the label on hover and focus, account chip | Toggle button; remembered per device |
| Closed | 0 px | Nothing; a floating round menu button (44 px, top-left, above content, below the top inset) | "Close sidebar" in the sidebar header; the floating button reopens it as Open. Welcome and Auth pages start Closed for guests |

The state is kept per device in local storage (`matrimony.sidebar`), never on the server. Keyboard: `[` toggles Open/Collapsed, `Escape` closes the drawer.

### 3.2 Premium (glass top bar)

| Device | Navigation | Header | Account and sign-in | More menu | Safe areas |
|--------|------------|--------|---------------------|-----------|------------|
| Laptop | Glass top bar (64 px, blurred, translucent over full-bleed photography): brand left, at most five links centre (Discover, Matches, Search, Interests, Chat for members; Discover, Plans, Bureau for guests), Menu right | The top bar is the header; page titles sit in the page hero | Avatar button right of Menu opens an account popup; guests see a Sign in pill | Menu dropdown (scale-in panel) lists every other navigation item grouped by navigation group | The bar sits below the top inset and turns opaque after 24 px of scroll |
| Tablet | Top bar with brand, three links, Menu | Same | Avatar in the bar | Menu dropdown becomes a full-width panel | Same |
| Phone | Top bar with brand and Menu only (no bottom tabs) | 56 px glass bar | Avatar inside the Menu sheet header | Menu opens a full-screen bottom sheet with groups | Sheet and sticky action bars stay above the bottom inset |

Which five links show is decided by a `priority` on each navigation item (lower first, filtered by audience and hidden tabs); everything else goes to the Menu.

### 3.3 Classic (editorial masthead)

| Device | Navigation | Header | Account and sign-in | More menu | Safe areas |
|--------|------------|--------|---------------------|-----------|------------|
| Laptop | Masthead (brand in serif, centred, 88 px) with a tab row under it: at most seven tabs (Discover, Matches, Search, Interests, Chat, Shortlists, Profile) plus a More tab | Masthead | Text links at the masthead right: "My account" and "Sign out", or "Sign in" for guests | More tab opens a dropdown of the remaining items grouped by navigation group | Masthead below the top inset |
| Tablet | Masthead 64 px, tab row scrolls horizontally with five tabs plus More | Same | Same as laptop | More dropdown | Same |
| Phone | Compact masthead (56 px) and a tab row with four tabs plus More, scrolls horizontally | Same | "Account" link in the More list | More opens a bottom sheet | Tab row sticky under the masthead |

The active tab has an underline indicator that slides between tabs (section 8).

## 4. Layout grids

| | Lean | Premium | Classic |
|---|-------|---------|---------|
| Laptop | Content right of the sidebar, max 1200 px, 12 columns, 24 px gutter, 32 px margins | Full-width hero bands; content max 1280 px, 12 columns, 32 px gutter | Centred column: 760 px reading width (forms, detail), 960 px for lists and tables; 8 columns, 24 px gutter |
| Tablet | 8 columns, 20 px gutter, 24 px margins | 8 columns, 24 px gutter, 24 px margins | Centred 680 px column |
| Phone | 4 columns, 16 px gutter, 16 px margins | 4 columns, 16 px margins, edge-to-edge photos | 4 columns, 20 px margins |
| Cards | Flat white cards with a 1 px hairline border, radius md (12 px), no shadow at rest; whitespace, not ornaments, separates sections | Large rounded photo-led cards (radius lg 28), deep soft shadow, one action plus More | No cards: ruled rows and sections with thin rules, square corners |

All widths come from `@matrimony/config` layout tokens (new `experienceLayout` tokens, BL-19-07); screens never hard-code widths.

## 5. Page templates

Nine templates cover every Public Portal page. Each template is a `@matrimony/ui` layout component (`LandingTemplate`, `AuthTemplate`, `ListTemplate`, `DetailTemplate`, `WorkspaceTemplate`, `WizardTemplate`, `ConversationTemplate`, `CommerceTemplate`, `HubTemplate`) with named slots: `header`, `mustShow`, `primary`, `visible`, `overflow`, `states`. The template reads the experience and device and places the slots; pages fill the slots and never position them.

State placement is the same rule for every template (UX-07): **loading** is a skeleton of the slot it replaces (never a full-page spinner after 300 ms); **empty** sits where the first card or row would be, says what is missing and offers the next step as the slot's primary action; **error** sits in the same place with plain words and Try again, keeping the header and navigation usable; **success** is a toast (Notice) at the top of the content (laptop) or above the bottom bar (phone), and inline confirmation for saves. States carried over from existing stories are listed per template.

### 5.1 Landing (welcome)

| | Lean | Premium | Classic |
|---|-------|---------|---------|
| Laptop | Full-screen video; sidebar Closed with the floating menu button; left 7 columns: brand mark, promise, two path cards (Digital matrimony, Local bureau), trust row; right 5 columns: clean sign-in card (OtpSignInPanel with the password tab) | Glass top bar over the video; centred promise and two pill path buttons; glass sign-in card right; trust row along the bottom | Masthead over the video in translucent paper; centred paper card (760 px) with serif promise, sign-in fields, the two paths as ruled text rows and the trust line |
| Tablet | Video; promise and paths on top, sign-in card under them (8 columns) | Video; promise centred, glass card under it | Paper card centred over the video |
| Phone | Video fills the first screen behind a gradient; promise and the two paths in the first screen, sign-in card rises as a sheet (half height, draggable to full) | Video; promise; sign-in card as a bottom sheet | Video band (60% height) then the paper card |
| Primary | Send code (inside the sign-in card) | Same | Same |
| Overflow | How it works, Plans, Success stories in the footer More popup | In the top-bar Menu | Text links under the card |
| States | Loading: poster image at once, video fades in when it can play; error: poster stays, nothing broken shown; signed-in visitor: the sign-in card becomes "Continue my profile" | Same | Same |

### 5.2 Auth (sign in, register, forgot password, accept invitation)

| | Lean | Premium | Classic |
|---|-------|---------|---------|
| Laptop | Sidebar Closed for guests; one flat card 480 px centred in the content; brand mark above | Glass card 480 px over a soft photo band | Centred 480 px form under the masthead with ruled fields |
| Tablet / phone | Card full width with 16 px margins; primary full width | Card full width; primary full width at the card foot | Form full width; primary full width at the end |
| Primary | Card footer | Card foot pill | End of form |
| Overflow | Secondary links under the primary (Forgot password, Create an account) count toward the budget; extras in a card-header OverflowMenu | Same, More link under the card | Text links |
| States | Errors inline under the field and as a Notice at the card top; the development code notice only in development (DevelopmentCodeNotice) | Same | Same |

### 5.3 Hub (choose path, onboarding, bureau, memberships)

| | Lean | Premium | Classic |
|---|-------|---------|---------|
| Laptop | Header card (title, status, ink primary), then a 3-column grid of flat tiles (path cards, steps, branches, members) | Photo hero with title and primary pill, then 2-column large rounded tiles | Section title in serif, summary rows, primary square button, then ruled rows |
| Tablet | 2-column grid | 2 columns | One column |
| Phone | One column; primary in the header card | One column; primary in a sticky bottom bar | One column; primary after the summary |
| Overflow | Tile OverflowMenu; page overflow in the header card OverflowMenu | More popup in the hero | More dropdown at the section end |
| States | Onboarding: progress skeleton; empty memberships "You don't manage anyone yet" with Register a family member | Same | Same |

### 5.4 List / Feed (matches, search, interests, shortlists, shortlist, chat list, photo requests, payment history)

| | Lean | Premium | Classic |
|---|-------|---------|---------|
| Laptop | Page header card with tabs or filters (SelectField), then a 3-column grid of flat cards (photo, name, age, city, score, top reasons) | Glass filter strip, then 2-column large photo-led cards (photo 4:5, name over the photo, one pill action plus More) | One-column ruled list (960 px): thumbnail, name, biodata line, status, text action at the right |
| Tablet | 2-column grid | 2 columns | One column |
| Phone | One column; tabs become SegmentedTabs (3 or fewer) or a SelectField | One column of full-width photo cards; filters in a bottom sheet | One column; action under the row |
| Primary | On the card pattern (Send interest, Accept, Approve) or in the header card for create actions (Create list) | One pill per card; page-level primary in the sticky bottom bar on phone | Text button per row; page-level primary above the list |
| Overflow | Card OverflowMenu (UX-04): Not interested, Shortlist, View profile; Decline reason in DeclineReasonSheet | Card More popup; bottom sheet on phone | Row More dropdown |
| States | Loading: 6 card skeletons (3 on phone); empty explains and offers the next step (Matches: "New matches arrive every morning" with Edit preferences; Search with contacted hidden: "Show profiles you've contacted", SRCH-36; Photo requests: "No photo requests", PRF-41); error with Try again in the grid area; card actions disabled while a mutation runs and a toast plus refetch on `interest.invalid_transition` (INT-41); reply-pending banner on Interests above the tabs (INT-42) | Same placement; banners in the glass strip | Same placement; banners as a ruled notice above the list |
| Reorder and removal | Removed cards collapse and fade; reordered shortlist entries slide (section 8) | Same | Same |

### 5.5 Detail (member profile)

| | Lean | Premium | Classic |
|---|-------|---------|---------|
| Laptop | Left 4 columns: portrait card with name, age, city, ink Send interest, Shortlist, OverflowMenu; right 8 columns: highlights card, photo strip, compatibility, section tabs | Full-bleed portrait hero (60% height) with name, age, city and highlight chips over the photo; primary pill in the hero; sections as rounded cards below | Biodata layout: name and highlights as label/value rows, portrait top-right of the column, sections as ruled BiodataRows |
| Tablet | Portrait card on top, sections below | Hero 50% height | Same column |
| Phone | Portrait, then a sticky action row under the photo strip (PRF-42) with Send interest and Shortlist | Hero; sticky bottom bar with Send interest and More | Portrait at the top, rows under it; Send interest under the highlights |
| Overflow | Block, Report, Not interested, Share with family in the portrait card OverflowMenu | More popup in the hero corner; bottom sheet on phone | More dropdown beside the name |
| States | Photo states per PRF-42 (Visible, AfterConnection, RequestAvailable, RequestPending, RequestDeclined, None) with a live region; hidden photos read "Photos visible after you connect" (PRF-40, UX-11); loading skeleton strip; error Retry on the strip | Same | Same |

### 5.6 Workspace / Form (my profile, preferences, privacy, account, register a family member, manage membership)

| | Lean | Premium | Classic |
|---|-------|---------|---------|
| Laptop | Status card (status, completion, ink primary) on top, section tabs, flat form cards in two columns; explanation panel at the right where a story asks for one (PS-15) | Photo header with status, SegmentedTabs (3 or fewer) or SelectField, one rounded form card; primary in a sticky bottom bar | Centred 760 px column: status line, tab row, ruled label/value fields, explanation as a muted line under each field |
| Tablet | One column of form cards; tabs scroll | Same | Same |
| Phone | Tabs become a SelectField (or SegmentedTabs for 3 or fewer, PS-15); one column; primary in a sticky card footer | Sticky bottom bar | Primary at the end of each section |
| Overflow | Version history, Unpublish, Reset, Pause, Delete in the status card OverflowMenu | More popup in the header | Text links under the section |
| States | Skeleton per tab; unsaved changes warn on leave; conflict (`*.concurrent_change`, `privacy_safety.conflict`) shows "These settings changed on another device. We loaded the latest." then reloads; success toast "Saved"; dangerous actions confirm and explain the effect | Same | Same |

### 5.7 Wizard (profile wizard)

| | Lean | Premium | Classic |
|---|-------|---------|---------|
| Laptop | Card 880 px: numbered steps down the left (10 steps), current step's fields right | Progress line under the top bar, one large card per step centred | "Step n of 10" overline, ruled fields in the 760 px column |
| Tablet / phone | StepIndicator on top, fields below | Progress line, card full width | Overline, fields |
| Primary | Save and continue at the card foot (Back as ghost to its left) | Sticky bottom bar: Back ghost, Save and continue pill | End of step, full width |
| Overflow | Jump to step (SelectField in the card header) | More popup | Dropdown beside the overline |
| States | Step change slides the step content (section 8); validation messages appear under the field; save error keeps the step and shows Try again | Same | Same |

### 5.8 Conversation (chat thread)

| | Lean | Premium | Classic |
|---|-------|---------|---------|
| Laptop | Two panes: conversation list (360 px) and thread; header with portrait, name, View profile, OverflowMenu | Single full-height thread under a glass header; floating composer | Centred column; letter-style messages with time stamps under the masthead |
| Tablet | Thread only, back to the list | Same | Same |
| Phone | Thread full screen, composer above the keyboard and the bottom inset | Same | Same |
| Primary | Send in the composer | Same | Same |
| Overflow | Edit or delete message on long-press (bottom sheet) or hover menu; Mute, Report, Block in the header OverflowMenu | More popup | More dropdown |
| States | Safety reminder as the first item; new messages slide up; failed send shows Retry on the bubble; polling never animates already shown messages | Same | Same |

### 5.9 Commerce (plans, checkout, payment status)

| | Lean | Premium | Classic |
|---|-------|---------|---------|
| Laptop | 3-4 column grid of flat plan cards, recommended plan with an accent outline and a Recommended tag; checkout summary card 560 px | Three large cards with the recommended card raised; summary glass card | Comparison table (plans as columns, entitlements as rows); receipt-style summary |
| Tablet | 2 columns | Horizontal carousel | Table scrolls horizontally |
| Phone | One column | Carousel with dots; sticky Choose bar | Ruled plan rows |
| Primary | Choose plan on each card; Pay now in the summary | Pill on each card; sticky Pay now | Square button at the row end; Pay now under the summary |
| Overflow | Compare plans, Change plan in an OverflowMenu | More popup | Text links |
| States | Payment status polls until final with a progress ring; failure explains and offers Try again; success says what happens next | Same | Same |

## 6. Page to template mapping

All 29 Public Portal routes from `design/ux/uxStandards.json`. The `template` key of each Public Portal page entry in that file records the same mapping.

| Route | Page | Template | Audience | Visible options |
|-------|------|----------|----------|-----------------|
| `/` | Welcome | Landing | everyone | 5 |
| `/sign-in` | Sign in | Auth | guest | 5 |
| `/register` | Create an account | Auth | guest | 3 |
| `/forgot-password` | Reset password | Auth | guest | 2 |
| `/path` | Choose your path | Hub | signedIn | 3 |
| `/onboarding` | Your onboarding | Hub | signedIn | 3 |
| `/profile-wizard` | Profile wizard | Wizard | signedIn | 4 |
| `/profile` | My profile | WorkspaceForm | signedIn | 6 |
| `/profile-view/[profileId]` | Member profile | Detail | signedIn | 5 |
| `/preferences` | Partner preferences | WorkspaceForm | signedIn | 4 |
| `/search` | Search | ListFeed | signedIn | 6 |
| `/matches` | Today's matches | ListFeed | signedIn | 4 |
| `/interests` | Interests | ListFeed | signedIn | 4 |
| `/shortlists` | Shortlists | ListFeed | signedIn | 3 |
| `/shortlists/[shortlistId]` | Shortlist | ListFeed | signedIn | 4 |
| `/chat` | Chats | ListFeed | signedIn | 2 |
| `/chat/[conversationId]` | Conversation | Conversation | signedIn | 3 |
| `/photo-requests` | Photo requests | ListFeed | signedIn | 4 |
| `/privacy` | Privacy centre | WorkspaceForm | signedIn | 3 |
| `/plans` | Plans | Commerce | everyone | 3 |
| `/checkout` | Checkout | Commerce | signedIn | 2 |
| `/payments/return` | Payment status | Commerce | signedIn | 2 |
| `/payments` | Payment history | ListFeed | signedIn | 2 |
| `/bureau` | Local bureau | Hub | everyone | 3 |
| `/memberships` | My memberships | Hub | signedIn | 3 |
| `/memberships/new` | Register a family member | WorkspaceForm | signedIn | 3 |
| `/memberships/[memberId]` | Manage membership | WorkspaceForm | signedIn | 3 |
| `/invitation` | Accept invitation | Auth | signedIn | 2 |
| `/account` | Account | WorkspaceForm | signedIn | 4 |

### Per page and experience

For each page: where the must-show items sit (UX-06), where the primary action sits (UX-01), how many visible options show per device against the budget laptop/tablet/phone (UX-02), what moves to overflow and which overflow container holds it (UX-03, UX-04).

| Route | Template | Lean | Premium | Classic |
|-------|----------|-------|---------|---------|
| `/` | Landing | Must-show: over the video: promise and paths left, sign-in card right (laptop/tablet); promise then sign-in sheet (phone). Primary "Sign in / Send code": Send code inside the clean sign-in card. Visible 5/5/5 of 12/10/6. Overflow (How it works, Plans, Success stories): More popup in the footer. | Must-show: over the video: centred promise, glass sign-in card right (laptop), under the promise (tablet), bottom sheet (phone). Primary "Sign in / Send code": Send code inside the glass card. Visible 5/5/5 of 10/8/5. Overflow (How it works, Plans, Success stories): top-bar Menu dropdown. | Must-show: over the video: paper card centred with serif promise, sign-in fields and the two paths as text rows. Primary "Sign in / Send code": Send code, full-width in the paper card. Visible 5/5/5 of 8/7/5. Overflow (How it works, Plans, Success stories): text links under the card. |
| `/sign-in` | Auth | Must-show: flat card in the content column; sidebar closed for guests. Primary "Send code": card footer, right (laptop), full width (phone). Visible 5/5/5 of 12/10/6. Overflow (none): none or OverflowMenu in the card header. | Must-show: glass card centred over a photo band. Primary "Send code": full-width pill button at the card foot. Visible 5/5/5 of 10/8/5. Overflow (none): More link under the card opens a popup. | Must-show: centred column under the masthead, ruled form. Primary "Send code": full-width square button at the end of the form. Visible 5/5/5 of 8/7/5. Overflow (none): text links under the form. |
| `/register` | Auth | Must-show: flat card in the content column; sidebar closed for guests. Primary "Create account": card footer, right (laptop), full width (phone). Visible 3/3/3 of 12/10/6. Overflow (Consent details): none or OverflowMenu in the card header. | Must-show: glass card centred over a photo band. Primary "Create account": full-width pill button at the card foot. Visible 3/3/3 of 10/8/5. Overflow (Consent details): More link under the card opens a popup. | Must-show: centred column under the masthead, ruled form. Primary "Create account": full-width square button at the end of the form. Visible 3/3/3 of 8/7/5. Overflow (Consent details): text links under the form. |
| `/forgot-password` | Auth | Must-show: flat card in the content column; sidebar closed for guests. Primary "Send reset code": card footer, right (laptop), full width (phone). Visible 2/2/2 of 12/10/6. Overflow (none): none or OverflowMenu in the card header. | Must-show: glass card centred over a photo band. Primary "Send reset code": full-width pill button at the card foot. Visible 2/2/2 of 10/8/5. Overflow (none): More link under the card opens a popup. | Must-show: centred column under the masthead, ruled form. Primary "Send reset code": full-width square button at the end of the form. Visible 2/2/2 of 8/7/5. Overflow (none): text links under the form. |
| `/path` | Hub | Must-show: header card with status, then a 2-3 column grid of flat tiles. Primary "Continue with the chosen path": solid ink button in the header card. Visible 3/3/3 of 12/10/6. Overflow (Compare paths): OverflowMenu on each tile; bottom sheet on phone. | Must-show: photo hero with status, then large rounded tiles in 2 columns. Primary "Continue with the chosen path": pill button in the hero; sticky bottom bar on phone. Visible 3/3/3 of 10/8/5. Overflow (Compare paths): More popup; bottom sheet on phone. | Must-show: masthead section title, then ruled rows (label, value, link). Primary "Continue with the chosen path": square button after the summary rows. Visible 3/3/3 of 8/7/5. Overflow (Compare paths): More dropdown at section end. |
| `/onboarding` | Hub | Must-show: header card with status, then a 2-3 column grid of flat tiles. Primary "Continue next step": solid ink button in the header card. Visible 3/3/3 of 12/10/6. Overflow (Talk to a matchmaker): OverflowMenu on each tile; bottom sheet on phone. | Must-show: photo hero with status, then large rounded tiles in 2 columns. Primary "Continue next step": pill button in the hero; sticky bottom bar on phone. Visible 3/3/3 of 10/8/5. Overflow (Talk to a matchmaker): More popup; bottom sheet on phone. | Must-show: masthead section title, then ruled rows (label, value, link). Primary "Continue next step": square button after the summary rows. Visible 3/3/3 of 8/7/5. Overflow (Talk to a matchmaker): More dropdown at section end. |
| `/profile-wizard` | Wizard | Must-show: numbered steps down the left of the card (laptop), step indicator on top (tablet/phone), current step fields. Primary "Save and continue": ink Save and continue at the card foot, right. Visible 4/4/4 of 12/10/6. Overflow (Jump to step (dropdown)): Jump to step in a SelectField in the card header. | Must-show: progress line in the top bar, one large card per step. Primary "Save and continue": pill Save and continue in a sticky bottom bar. Visible 4/4/4 of 10/8/5. Overflow (Jump to step (dropdown)): More popup with Jump to step. | Must-show: "Step n of 10" overline, ruled fields. Primary "Save and continue": square Save and continue at the end of the step. Visible 4/4/4 of 8/7/5. Overflow (Jump to step (dropdown)): Jump to step dropdown beside the overline. |
| `/profile` | WorkspaceForm | Must-show: status card on top, section tabs, flat form cards (2 columns laptop). Primary "Submit for review / Save": ink Save/Submit in a sticky footer of the form card. Visible 6/6/6 of 12/10/6. Overflow (Version history, Unpublish, Privacy settings): OverflowMenu in the status card; tabs become a SelectField on phone. | Must-show: photo header with status, segmented section tabs, one rounded form card. Primary "Submit for review / Save": pill button in a sticky bottom bar (all devices). Visible 6/6/5 of 10/8/5. Phone moves to overflow: Preview as others see it. Overflow (Version history, Unpublish, Privacy settings): More popup in the header; bottom sheet on phone. | Must-show: centred column: status line, tab row, ruled label/value fields. Primary "Submit for review / Save": square button at the end of each section. Visible 6/6/5 of 8/7/5. Phone moves to overflow: Preview as others see it. Overflow (Version history, Unpublish, Privacy settings): text links under the section; More dropdown. |
| `/profile-view/[profileId]` | Detail | Must-show: portrait card left (4 cols), highlights and sections right (8 cols). Primary "Send interest": ink Send interest in the portrait card; sticky under the photo strip on phone. Visible 5/5/5 of 12/10/6. Overflow (Block, Report, Not interested, Share with family): OverflowMenu in the portrait card header. | Must-show: full-bleed portrait hero with name, age, city; highlight chips over the photo. Primary "Send interest": pill Send interest in the hero; sticky bottom bar on phone. Visible 5/5/5 of 10/8/5. Overflow (Block, Report, Not interested, Share with family): More popup in the hero corner; bottom sheet on phone. | Must-show: biodata: portrait top-right of the column, label/value rows by section. Primary "Send interest": square Send interest under the highlights. Visible 5/5/5 of 8/7/5. Overflow (Block, Report, Not interested, Share with family): More dropdown beside the name. |
| `/preferences` | WorkspaceForm | Must-show: status card on top, section tabs, flat form cards (2 columns laptop). Primary "Activate preferences": ink Save/Submit in a sticky footer of the form card. Visible 4/4/4 of 12/10/6. Overflow (Version history, Reset to defaults, Pause): OverflowMenu in the status card; tabs become a SelectField on phone. | Must-show: photo header with status, segmented section tabs, one rounded form card. Primary "Activate preferences": pill button in a sticky bottom bar (all devices). Visible 4/4/4 of 10/8/5. Overflow (Version history, Reset to defaults, Pause): More popup in the header; bottom sheet on phone. | Must-show: centred column: status line, tab row, ruled label/value fields. Primary "Activate preferences": square button at the end of each section. Visible 4/4/4 of 8/7/5. Overflow (Version history, Reset to defaults, Pause): text links under the section; More dropdown. |
| `/search` | ListFeed | Must-show: filter bar plus first row of cards (3 a row laptop, 2 tablet, 1 phone). Primary "Search": solid ink button on each card (card pattern) or in the page header for create actions. Visible 6/6/6 of 12/10/6. Overflow (Sort, Include contacted, Clear filters): card OverflowMenu (UX-04); filters in a SelectField; bottom sheet on phone. | Must-show: large photo-led cards, 2 a row laptop, 2 tablet, 1 phone; filter chips in a glass strip. Primary "Search": one pill action per card; page action in the sticky bottom bar on phone. Visible 6/6/5 of 10/8/5. Phone moves to overflow: Save search. Overflow (Sort, Include contacted, Clear filters): card More popup; filters in a bottom sheet on phone. | Must-show: one-column ruled list: photo thumbnail, name, biodata line, status. Primary "Search": text button at the right of each row (laptop) or under it (phone). Visible 6/6/5 of 8/7/5. Phone moves to overflow: Save search. Overflow (Sort, Include contacted, Clear filters): More dropdown on each row; filters as a dropdown above the list. |
| `/matches` | ListFeed | Must-show: filter bar plus first row of cards (3 a row laptop, 2 tablet, 1 phone). Primary "Send interest": solid ink button on each card (card pattern) or in the page header for create actions. Visible 4/4/4 of 12/10/6. Overflow (Not interested, Shortlist, View profile): card OverflowMenu (UX-04); filters in a SelectField; bottom sheet on phone. | Must-show: large photo-led cards, 2 a row laptop, 2 tablet, 1 phone; filter chips in a glass strip. Primary "Send interest": one pill action per card; page action in the sticky bottom bar on phone. Visible 4/4/4 of 10/8/5. Overflow (Not interested, Shortlist, View profile): card More popup; filters in a bottom sheet on phone. | Must-show: one-column ruled list: photo thumbnail, name, biodata line, status. Primary "Send interest": text button at the right of each row (laptop) or under it (phone). Visible 4/4/4 of 8/7/5. Overflow (Not interested, Shortlist, View profile): More dropdown on each row; filters as a dropdown above the list. |
| `/interests` | ListFeed | Must-show: filter bar plus first row of cards (3 a row laptop, 2 tablet, 1 phone). Primary "Accept": solid ink button on each card (card pattern) or in the page header for create actions. Visible 4/4/4 of 12/10/6. Overflow (Withdraw, View profile, Message, Decline reason (sheet)): card OverflowMenu (UX-04); filters in a SelectField; bottom sheet on phone. | Must-show: large photo-led cards, 2 a row laptop, 2 tablet, 1 phone; filter chips in a glass strip. Primary "Accept": one pill action per card; page action in the sticky bottom bar on phone. Visible 4/4/4 of 10/8/5. Overflow (Withdraw, View profile, Message, Decline reason (sheet)): card More popup; filters in a bottom sheet on phone. | Must-show: one-column ruled list: photo thumbnail, name, biodata line, status. Primary "Accept": text button at the right of each row (laptop) or under it (phone). Visible 4/4/4 of 8/7/5. Overflow (Withdraw, View profile, Message, Decline reason (sheet)): More dropdown on each row; filters as a dropdown above the list. |
| `/shortlists` | ListFeed | Must-show: filter bar plus first row of cards (3 a row laptop, 2 tablet, 1 phone). Primary "Create list": solid ink button on each card (card pattern) or in the page header for create actions. Visible 3/3/3 of 12/10/6. Overflow (Rename, Delete list): card OverflowMenu (UX-04); filters in a SelectField; bottom sheet on phone. | Must-show: large photo-led cards, 2 a row laptop, 2 tablet, 1 phone; filter chips in a glass strip. Primary "Create list": one pill action per card; page action in the sticky bottom bar on phone. Visible 3/3/3 of 10/8/5. Overflow (Rename, Delete list): card More popup; filters in a bottom sheet on phone. | Must-show: one-column ruled list: photo thumbnail, name, biodata line, status. Primary "Create list": text button at the right of each row (laptop) or under it (phone). Visible 3/3/3 of 8/7/5. Overflow (Rename, Delete list): More dropdown on each row; filters as a dropdown above the list. |
| `/shortlists/[shortlistId]` | ListFeed | Must-show: filter bar plus first row of cards (3 a row laptop, 2 tablet, 1 phone). Primary "Compare selected": solid ink button on each card (card pattern) or in the page header for create actions. Visible 4/4/4 of 12/10/6. Overflow (Tags, Reminder, Move, Remove): card OverflowMenu (UX-04); filters in a SelectField; bottom sheet on phone. | Must-show: large photo-led cards, 2 a row laptop, 2 tablet, 1 phone; filter chips in a glass strip. Primary "Compare selected": one pill action per card; page action in the sticky bottom bar on phone. Visible 4/4/4 of 10/8/5. Overflow (Tags, Reminder, Move, Remove): card More popup; filters in a bottom sheet on phone. | Must-show: one-column ruled list: photo thumbnail, name, biodata line, status. Primary "Compare selected": text button at the right of each row (laptop) or under it (phone). Visible 4/4/4 of 8/7/5. Overflow (Tags, Reminder, Move, Remove): More dropdown on each row; filters as a dropdown above the list. |
| `/chat` | ListFeed | Must-show: filter bar plus first row of cards (3 a row laptop, 2 tablet, 1 phone). Primary "Open conversation": solid ink button on each card (card pattern) or in the page header for create actions. Visible 2/2/2 of 12/10/6. Overflow (Mute, Archive, Pin): card OverflowMenu (UX-04); filters in a SelectField; bottom sheet on phone. | Must-show: large photo-led cards, 2 a row laptop, 2 tablet, 1 phone; filter chips in a glass strip. Primary "Open conversation": one pill action per card; page action in the sticky bottom bar on phone. Visible 2/2/2 of 10/8/5. Overflow (Mute, Archive, Pin): card More popup; filters in a bottom sheet on phone. | Must-show: one-column ruled list: photo thumbnail, name, biodata line, status. Primary "Open conversation": text button at the right of each row (laptop) or under it (phone). Visible 2/2/2 of 8/7/5. Overflow (Mute, Archive, Pin): More dropdown on each row; filters as a dropdown above the list. |
| `/chat/[conversationId]` | Conversation | Must-show: conversation list left (laptop), thread right; header with name and View profile. Primary "Send": Send in the composer. Visible 3/3/3 of 12/10/6. Overflow (Edit or delete message, Mute, Report, Block): OverflowMenu in the thread header; long-press sheet on a message. | Must-show: full-height thread, glass header with portrait, rounded bubbles. Primary "Send": Send in the floating composer. Visible 3/3/3 of 10/8/5. Overflow (Edit or delete message, Mute, Report, Block): More popup in the header; bottom sheet on phone. | Must-show: centred column, letter-style messages with time stamps. Primary "Send": Send at the right of the composer. Visible 3/3/3 of 8/7/5. Overflow (Edit or delete message, Mute, Report, Block): More dropdown in the header. |
| `/photo-requests` | ListFeed | Must-show: filter bar plus first row of cards (3 a row laptop, 2 tablet, 1 phone). Primary "Approve": solid ink button on each card (card pattern) or in the page header for create actions. Visible 4/4/4 of 12/10/6. Overflow (Revoke, View profile): card OverflowMenu (UX-04); filters in a SelectField; bottom sheet on phone. | Must-show: large photo-led cards, 2 a row laptop, 2 tablet, 1 phone; filter chips in a glass strip. Primary "Approve": one pill action per card; page action in the sticky bottom bar on phone. Visible 4/4/4 of 10/8/5. Overflow (Revoke, View profile): card More popup; filters in a bottom sheet on phone. | Must-show: one-column ruled list: photo thumbnail, name, biodata line, status. Primary "Approve": text button at the right of each row (laptop) or under it (phone). Visible 4/4/4 of 8/7/5. Overflow (Revoke, View profile): More dropdown on each row; filters as a dropdown above the list. |
| `/privacy` | WorkspaceForm | Must-show: status card on top, section tabs, flat form cards (2 columns laptop). Primary "Save privacy settings": ink Save/Submit in a sticky footer of the form card. Visible 3/3/3 of 12/10/6. Overflow (Unblock, Withdraw consent, Download my data, Delete account): OverflowMenu in the status card; tabs become a SelectField on phone. | Must-show: photo header with status, segmented section tabs, one rounded form card. Primary "Save privacy settings": pill button in a sticky bottom bar (all devices). Visible 3/3/3 of 10/8/5. Overflow (Unblock, Withdraw consent, Download my data, Delete account): More popup in the header; bottom sheet on phone. | Must-show: centred column: status line, tab row, ruled label/value fields. Primary "Save privacy settings": square button at the end of each section. Visible 3/3/3 of 8/7/5. Overflow (Unblock, Withdraw consent, Download my data, Delete account): text links under the section; More dropdown. |
| `/plans` | Commerce | Must-show: plan cards in a 3-4 column grid with an accent outline on the recommended plan; checkout summary card. Primary "Choose plan": ink Choose/Pay on the card or summary. Visible 3/3/3 of 12/10/6. Overflow (Compare all features, Talk to us): Compare in an OverflowMenu. | Must-show: horizontal plan carousel (phone) or 3 large cards; recommended card raised. Primary "Choose plan": pill Choose/Pay; sticky bottom bar on phone. Visible 3/3/3 of 10/8/5. Overflow (Compare all features, Talk to us): More popup; bottom sheet on phone. | Must-show: comparison table (laptop) or ruled plan rows (phone); receipt-style summary. Primary "Choose plan": square Choose/Pay at the row end or under the summary. Visible 3/3/3 of 8/7/5. Overflow (Compare all features, Talk to us): text links under the table. |
| `/checkout` | Commerce | Must-show: plan cards in a 3-4 column grid with an accent outline on the recommended plan; checkout summary card. Primary "Pay now": ink Choose/Pay on the card or summary. Visible 2/2/2 of 12/10/6. Overflow (Pay at a branch): Compare in an OverflowMenu. | Must-show: horizontal plan carousel (phone) or 3 large cards; recommended card raised. Primary "Pay now": pill Choose/Pay; sticky bottom bar on phone. Visible 2/2/2 of 10/8/5. Overflow (Pay at a branch): More popup; bottom sheet on phone. | Must-show: comparison table (laptop) or ruled plan rows (phone); receipt-style summary. Primary "Pay now": square Choose/Pay at the row end or under the summary. Visible 2/2/2 of 8/7/5. Overflow (Pay at a branch): text links under the table. |
| `/payments/return` | Commerce | Must-show: plan cards in a 3-4 column grid with an accent outline on the recommended plan; checkout summary card. Primary "Go to my plan": ink Choose/Pay on the card or summary. Visible 2/2/2 of 12/10/6. Overflow (none): Compare in an OverflowMenu. | Must-show: horizontal plan carousel (phone) or 3 large cards; recommended card raised. Primary "Go to my plan": pill Choose/Pay; sticky bottom bar on phone. Visible 2/2/2 of 10/8/5. Overflow (none): More popup; bottom sheet on phone. | Must-show: comparison table (laptop) or ruled plan rows (phone); receipt-style summary. Primary "Go to my plan": square Choose/Pay at the row end or under the summary. Visible 2/2/2 of 8/7/5. Overflow (none): text links under the table. |
| `/payments` | ListFeed | Must-show: filter bar plus first row of cards (3 a row laptop, 2 tablet, 1 phone). Primary "View order": solid ink button on each card (card pattern) or in the page header for create actions. Visible 2/2/2 of 12/10/6. Overflow (Download receipt, Request refund): card OverflowMenu (UX-04); filters in a SelectField; bottom sheet on phone. | Must-show: large photo-led cards, 2 a row laptop, 2 tablet, 1 phone; filter chips in a glass strip. Primary "View order": one pill action per card; page action in the sticky bottom bar on phone. Visible 2/2/2 of 10/8/5. Overflow (Download receipt, Request refund): card More popup; filters in a bottom sheet on phone. | Must-show: one-column ruled list: photo thumbnail, name, biodata line, status. Primary "View order": text button at the right of each row (laptop) or under it (phone). Visible 2/2/2 of 8/7/5. Overflow (Download receipt, Request refund): More dropdown on each row; filters as a dropdown above the list. |
| `/bureau` | Hub | Must-show: header card with status, then a 2-3 column grid of flat tiles. Primary "Book bureau service": solid ink button in the header card. Visible 3/3/3 of 12/10/6. Overflow (Call branch, Directions): OverflowMenu on each tile; bottom sheet on phone. | Must-show: photo hero with status, then large rounded tiles in 2 columns. Primary "Book bureau service": pill button in the hero; sticky bottom bar on phone. Visible 3/3/3 of 10/8/5. Overflow (Call branch, Directions): More popup; bottom sheet on phone. | Must-show: masthead section title, then ruled rows (label, value, link). Primary "Book bureau service": square button after the summary rows. Visible 3/3/3 of 8/7/5. Overflow (Call branch, Directions): More dropdown at section end. |
| `/memberships` | Hub | Must-show: header card with status, then a 2-3 column grid of flat tiles. Primary "Register a family member": solid ink button in the header card. Visible 3/3/3 of 12/10/6. Overflow (Leave, Access details): OverflowMenu on each tile; bottom sheet on phone. | Must-show: photo hero with status, then large rounded tiles in 2 columns. Primary "Register a family member": pill button in the hero; sticky bottom bar on phone. Visible 3/3/3 of 10/8/5. Overflow (Leave, Access details): More popup; bottom sheet on phone. | Must-show: masthead section title, then ruled rows (label, value, link). Primary "Register a family member": square button after the summary rows. Visible 3/3/3 of 8/7/5. Overflow (Leave, Access details): More dropdown at section end. |
| `/memberships/new` | WorkspaceForm | Must-show: status card on top, section tabs, flat form cards (2 columns laptop). Primary "Register": ink Save/Submit in a sticky footer of the form card. Visible 3/3/3 of 12/10/6. Overflow (none): OverflowMenu in the status card; tabs become a SelectField on phone. | Must-show: photo header with status, segmented section tabs, one rounded form card. Primary "Register": pill button in a sticky bottom bar (all devices). Visible 3/3/3 of 10/8/5. Overflow (none): More popup in the header; bottom sheet on phone. | Must-show: centred column: status line, tab row, ruled label/value fields. Primary "Register": square button at the end of each section. Visible 3/3/3 of 8/7/5. Overflow (none): text links under the section; More dropdown. |
| `/memberships/[memberId]` | WorkspaceForm | Must-show: status card on top, section tabs, flat form cards (2 columns laptop). Primary "Open workspace": ink Save/Submit in a sticky footer of the form card. Visible 3/3/3 of 12/10/6. Overflow (Change access, Remove manager): OverflowMenu in the status card; tabs become a SelectField on phone. | Must-show: photo header with status, segmented section tabs, one rounded form card. Primary "Open workspace": pill button in a sticky bottom bar (all devices). Visible 3/3/3 of 10/8/5. Overflow (Change access, Remove manager): More popup in the header; bottom sheet on phone. | Must-show: centred column: status line, tab row, ruled label/value fields. Primary "Open workspace": square button at the end of each section. Visible 3/3/3 of 8/7/5. Overflow (Change access, Remove manager): text links under the section; More dropdown. |
| `/invitation` | Auth | Must-show: flat card in the content column; sidebar closed for guests. Primary "Accept invitation": card footer, right (laptop), full width (phone). Visible 2/2/2 of 12/10/6. Overflow (none): none or OverflowMenu in the card header. | Must-show: glass card centred over a photo band. Primary "Accept invitation": full-width pill button at the card foot. Visible 2/2/2 of 10/8/5. Overflow (none): More link under the card opens a popup. | Must-show: centred column under the masthead, ruled form. Primary "Accept invitation": full-width square button at the end of the form. Visible 2/2/2 of 8/7/5. Overflow (none): text links under the form. |
| `/account` | WorkspaceForm | Must-show: status card on top, section tabs, flat form cards (2 columns laptop). Primary "Save": ink Save/Submit in a sticky footer of the form card. Visible 4/4/4 of 12/10/6. Overflow (Sign out other sessions, Delete account): OverflowMenu in the status card; tabs become a SelectField on phone. | Must-show: photo header with status, segmented section tabs, one rounded form card. Primary "Save": pill button in a sticky bottom bar (all devices). Visible 4/4/4 of 10/8/5. Overflow (Sign out other sessions, Delete account): More popup in the header; bottom sheet on phone. | Must-show: centred column: status line, tab row, ruled label/value fields. Primary "Save": square button at the end of each section. Visible 4/4/4 of 8/7/5. Overflow (Sign out other sessions, Delete account): text links under the section; More dropdown. |

## 7. Experience configuration, resolution and caching

### 7.1 Scope decision

Who sets the experience, and at which level:

| Level | Who | Where | Stored in |
|-------|-----|-------|-----------|
| Platform default | Platform admins (`ADMIN.EXPERIENCE.MANAGE`) | Metadata Portal, Portal UI screen | `experience` property of the existing `portal-ui/public` configuration document (draft, publish, version history) |
| Tenant (bureau) | Tenant admins (`ADMIN.EXPERIENCE.TENANT.MANAGE`, tenant scope) | Data Entry Portal, Account and experience screen | New Admin entity `PortalExperienceOverride` (level Tenant) |
| Branch | Branch admins, only when the tenant allows branch overrides | Data Entry Portal | `PortalExperienceOverride` (level Branch) |
| Member | Nobody | - | Not stored |

**Decision (proposed default, R-30):** bureau staff set the experience **per tenant**, with an optional per-branch override that is off until the tenant admin allows it. Per-member choice is not offered. Reasons:

- A bureau is a brand: its members, walk-ins and matchmakers should see one structure, so training, printed guides, support scripts and screenshots match what the member sees.
- Matchmakers sit with members at the branch and guide them through the portal; a per-member structure would make every session different.
- Tenant and branch already scope staff permissions (`IStaffScopeReader`) and member placement (`IMemberPlacementReader`), so no new scope concept is needed.
- Per-tenant values are few and cacheable (one value per tenant or branch); per-member values would make every response private and multiply the QA matrix by members.
- Matchmakers and branch staff can **preview** any experience (7.4) without changing it.

### 7.2 Resolution order

1. **Staff preview**: a valid preview token in the URL (`?preview=<token>`), only for the tab that opened it.
2. **Branch override**: the member's branch, when the tenant allows branch overrides and one is set.
3. **Tenant override**: the member's tenant.
4. **Platform default**: the published `portal-ui/public` document's `experience`.
5. **Built-in default**: `lean` when nothing is published or the configuration cannot be read.

The member's tenant and branch come from `IMemberPlacementReader` (SharedKernel, implemented by Member) on the server; the portal never sends them. Guests, platform-path members (no tenant) and family managers without their own member account resolve to the platform default. A family manager sees the experience of their own placement, not of the member they manage. Guests on a bureau's own domain will resolve to that tenant once tenant domains exist (gap EXP-G07).

### 7.3 API and caching

- `GET /api/admin/portal-ui/{portal}/experience` (AllowAnonymous) returns `{ experience, source: "platform" | "tenant" | "branch" | "preview" | "default", version }` with an `ETag`.
- Anonymous calls: `Cache-Control: public, max-age=60, stale-while-revalidate=600`. Signed-in calls: `Cache-Control: private, max-age=60`, `Vary: Authorization`.
- The server caches resolved tenant and branch values in `ICacheStore` for 60 seconds and evicts them on change.
- The portal keeps the last resolved experience in local storage (`matrimony.experience`, value only, not secret) so the first paint uses it; it then revalidates with React Query (`experienceKeys.resolved`, `staleTime` 60 s, refetch on focus and after sign-in or sign-out).
- When the call fails, the portal keeps the stored value, else `lean`. It never blocks rendering on this call.

### 7.4 Staff preview

- Metadata Portal and Data Entry Portal render a **live preview** in place: an `ExperiencePreview` frame (laptop, tablet and phone tabs) showing the Public Portal shell and three sample templates (Landing, List, Detail) with sample data, using the same `@matrimony/ui` components.
- "Open the Public Portal in preview" asks `POST /api/admin/experiences/preview-tokens` for a token (time-limited data-protection token, 30 minutes, carrying only portal and experience). The Public Portal opened with `?preview=<token>` uses that experience for that browser tab only (session storage), shows a ribbon "Previewing Classic. Exit preview", and never writes it to local storage. The token grants no data access; any visitor with the link sees only the look.
- Preview never changes what members see.

### 7.5 Runtime switch

When the resolved experience changes while the portal is open (after a refetch), the shell cross-fades to the new structure (section 8): the route, scroll position, open forms and React Query cache stay; no data is refetched because of the switch. If a form has unsaved changes the switch waits until the next route change. A quiet Notice says "The look of the portal was updated."

## 8. Motion system (all three portals)

One motion system in `@matrimony/ui` (`motion` helpers and components) used by the Public, Data Entry and Metadata portals on web, Android and iOS. Tokens live in `design/tokens/tokens.json` under `motion` and are generated into `@matrimony/config` (`motion`).

### 8.1 Tokens

| Token | Value |
|-------|-------|
| `duration.instant` | 0 ms |
| `duration.xs` | 120 ms (press, hover, tab indicator) |
| `duration.sm` | 160 ms (dropdown, OverflowMenu, tooltip, validation message) |
| `duration.md` | 220 ms (page enter, skeleton to content, toast) |
| `duration.lg` | 260 ms (sidebar width, drawer, bottom sheet, modal) |
| `duration.xl` | 360 ms (experience switch cross-fade, wizard step) |
| `duration.video` | 1200 ms (welcome video cross-fade; the only token above 360 ms) |
| `easing.standard` | cubic-bezier(0.2, 0, 0, 1) |
| `easing.enter` | cubic-bezier(0, 0, 0, 1) (decelerate) |
| `easing.exit` | cubic-bezier(0.3, 0, 1, 1) (accelerate) |
| `easing.spring` | native spring damping 22, stiffness 260, mass 1 (sidebar, sheets) |
| `distance.rise` | 12 px (page enter) |
| `distance.lift` | 2 px (card hover) |
| `distance.slide` | 24 px (step change, list item enter) |
| `scale.popover` | 0.96 to 1 |
| `scale.press` | 0.98 |

Exit animations use 70% of the enter duration.

### 8.2 What moves

| Element | Motion | Duration and easing | Reduced motion |
|---------|--------|---------------------|----------------|
| Route change (enter) | Fade in and rise 12 px | md, enter | Fade 120 ms |
| Route change (exit) and back navigation | Fade out; back navigation rises from -12 px (reverse direction) | md x0.7, exit | Fade |
| Lean sidebar open / collapse / close | Width 260 / 76 / 0, labels fade; floating menu button scales in when closed | lg, spring | Instant width, fade labels |
| Drawer and Premium Menu sheet | Slide from the edge, backdrop fades to 40% | lg, enter / exit | Fade |
| Premium top-bar Menu dropdown, OverflowMenu, SelectField, tooltip | Scale 0.96 to 1 and fade from the anchor | sm, enter | Fade |
| Modal and bottom sheet | Sheet slides up, modal fades and scales 0.96 to 1; drag to close follows the finger | lg, spring | Fade |
| Tabs and SegmentedTabs; Classic tab row | Indicator slides to the new tab; content cross-fades | xs indicator, sm content | Instant indicator, fade |
| List item appear / remove / reorder (interests, shortlists, chat messages, history rows) | Appear: fade and slide 24 px up, staggered 30 ms, at most 8 items; remove: fade and collapse height; reorder: items slide to their new place | sm | Fade only, no stagger |
| Card press and hover | Press scales to 0.98; hover lifts 2 px with a deeper shadow (web and pointer devices only) | xs, standard | Shadow only |
| Skeleton to content | Skeleton fades out as content fades in | md | Same (fade is allowed) |
| Toast and Notice | Slide 12 px and fade in; auto-dismiss after 4 s with fade | md | Fade |
| Form validation message | Fade and expand height under the field | sm | Fade |
| Wizard step change | Current step slides out 24 px, next slides in from the direction of travel | xl, standard | Fade |
| Photo gallery and lightbox | Opens by scaling from the thumbnail; swipe follows the finger and snaps; pinch and double-tap zoom; close by swipe down | lg, spring | Fade open and close, no zoom transition (zoom still works) |
| Welcome video | Cross-fade between clips and from poster to video | video | Poster only, no video |
| Experience switch at runtime | Old shell fades out while the new shell fades in over it; content keeps its place | xl, standard | Instant swap |

### 8.3 Rules

- Animate **transform and opacity only**. Width changes (Lean sidebar) animate a transform on web (`translateX` of a fixed-width panel plus a content offset) and a native layout transition on Android and iOS; no layout thrash, no animating `top`, `left`, `height` on web except the collapse of a removed list item (measured once).
- Target 60 fps. On native, animations run on the UI thread with `react-native-reanimated` (install with `npx expo install react-native-reanimated`); on web, CSS transitions and the Web Animations API through react-native-web.
- No animation longer than 360 ms except the welcome video cross-fade.
- No animation on data reloads: refetches, polling (chat, payment status) and React Query background updates change content without enter animations; only items that are new to the screen animate.
- Reduced motion: honour `prefers-reduced-motion` on web and the OS settings on Android ("Remove animations") and iOS ("Reduce Motion") through `AccessibilityInfo.isReduceMotionEnabled` and reanimated's `useReducedMotion`. Movement becomes a plain fade of at most 120 ms, or nothing. A `MotionProvider` exposes `isReducedMotion` and lets tests force it.
- Motion never hides content from screen readers, never delays focus, and never blocks input for longer than the animation.

## 9. Welcome video

- **Clips:** three Pexels videos of a destination wedding in nature: "Wedding ceremony in tropical scenery" (11037944), "Elegant outdoor wedding celebration" (30147111), "Drone shot of wedding ceremony in tropical scenery" (11038003). Licence and the drone clip creator's request: R-29.
- **Files:** for each clip MP4 (H.264, High profile, yuv420p, `faststart`) and WebM (VP9), 1080p and 720p, 8-12 s loop, no audio track, each file 6 MB or less, plus a poster JPG (1920x1080 and 1280x720, 200 KB or less). Names carry a content hash (`welcome-1.<hash>.1080.mp4`).
- **Where:** static assets of the Public Portal web build (`apps/public-portal/assets/welcome/`), served by the portal image (nginx) or a CDN with `Cache-Control: public, max-age=31536000, immutable`; never through the API. Native builds bundle only the posters.
- **Playback:** one clip chosen at random per visit (kept for the session), then the other two in random order; 1.2 s cross-fade between clips and from poster to video; `muted`, `playsInline`, `loop` off (the player advances), `autoplay` with `preload="metadata"`; 720p on viewports under 1280 px or `saveData`, 1080p above. Sources listed WebM first, then MP4.
- **Pause and fallback:** pause when the tab is hidden (`visibilitychange`), when the page scrolls the video out of view, and when the user taps the pause control (44 px, labelled "Pause background video"). Show the poster only, with no download, on reduced motion, `navigator.connection.saveData`, effective type `2g`/`slow-2g`, native apps, or a playback error.
- **Accessibility:** the video is decorative (`aria-hidden`), the promise and sign-in sit on a gradient scrim with AA contrast in every experience, and the pause control is always reachable by keyboard.

## 10. Component variants by `@matrimony/ui` category

| Category | Component | Variants per experience |
|----------|-----------|-------------------------|
| layout | `ExperienceShell` | Picks LeanShell, PremiumShell, ClassicShell by experience and device; stable content slot |
| layout | `LandingTemplate`, `AuthTemplate`, `HubTemplate`, `ListTemplate`, `DetailTemplate`, `WorkspaceTemplate`, `WizardTemplate`, `ConversationTemplate`, `CommerceTemplate` | Slot placement per experience and device (section 5) |
| layout | `StickyActionBar` | Premium all devices, Lean phone card footer, Classic none |
| navigation | `SidebarNavigation` (Lean) | Open, Collapsed (icon rail), Closed with `FloatingMenuButton` |
| navigation | `TopBar` (Premium) | Glass, opaque after scroll; `TopBarMenu` dropdown and phone sheet |
| navigation | `Masthead` and `TabRow` (Classic) | Seven tabs plus More; sliding indicator |
| navigation | `MobileTabBar`, `NavigationDrawer` | Lean only |
| actions | `PremiumButton` | Solid ink (Lean), Pill (Premium), Square (Classic) |
| actions | `OverflowMenu` | Popup (laptop), bottom sheet (phone) |
| feedback | `Notice`, `Toast`, `Skeleton`, `PreviewRibbon` | Shared; skeleton shapes follow the template |
| display | `FeatureCard`, `InfoCard`, `SectionDivider` | Flat with hairline (Lean), Photo-led (Premium), Ruled section (Classic) |
| display | `BiodataRows` | Label/value rows; used by Classic everywhere and by Lean and Premium inside detail sections |
| display | `WelcomeVideo` | Clip rotation, poster fallback, pause control |
| auth | `SignInPanel`, `OtpSignInPanel` | Flat card, glass card, paper card |
| engagement | `MatchCard`, `InterestCard` | Flat grid card, photo-led card, ruled row |
| profiles | `ProfileViewCard`, `ProfileHero` | Portrait card, full-bleed hero, biodata header |
| members | `MemberWorkspace` | Tabs follow the Workspace template |
| search | `CandidateSearchPanel` | Filters as SelectField sheet; results in the List template |
| admin | `ExperienceSwitch`, `ExperiencePreview` | Used by the Metadata and Data Entry portals |

## 11. Accessibility and performance budgets

- WCAG 2.2 AA contrast for text on video scrims, glass bars and paper backgrounds in all three experiences; focus ring visible in every experience.
- Touch targets 44 px (UX-10), including the floating menu button, icon rail icons, tab row tabs and video pause control.
- Focus order follows reading order in each structure; the Lean sidebar, Premium top bar and Classic masthead are `navigation` landmarks with a "Skip to content" link first.
- Collapsed rail items and icon-only items have accessible labels and tooltips; the closed sidebar's floating button is labelled "Open menu".
- Screen readers announce route changes (page title) and experience switches ("Layout updated").
- Performance on a mid-range Android phone and a 4G connection: Largest Contentful Paint 2.5 s or less (poster counts, not video), Interaction to Next Paint 200 ms or less, Cumulative Layout Shift 0.05 or less including the experience switch; shell JavaScript for all three experiences 60 KB gzip or less extra over today (shells are code-split per experience on web); welcome video never on the critical path.

## 12. Figma frames for the design step

Every frame below exists in Light and in Dark (DM-15): the dark sections repeat the light ones under "<Experience> Dark" names, and each mode can be regenerated on its own from the plugin menu.

In the 03 Screens page, Public Portal section, one frame per experience (Lean, Premium, Classic) for each template (Landing, Auth, Hub, List/Feed, Detail, Workspace/Form, Wizard, Conversation, Commerce) at laptop 1440, tablet 834 and phone 390 (81 frames), plus per experience: the shell states (Lean sidebar Open, Collapsed and Closed; Premium top bar with Menu open on laptop and phone sheet; Classic masthead with More open on laptop and phone sheet), the empty, loading and error state of the List template, and one motion spec frame listing section 8 (3 x 1). The Metadata Portal Portal UI frame and the Data Entry Account and experience frame show the switch with preview. Screens are listed in `design/tokens/screens.json` (BL-07-08).
