# UX standards

Generated from `design/ux/uxStandards.json` (version 1.0.0) by `npm run ux:standards`. Edit the JSON, not this file. `npm run check:ux` fails when a screen has no entry, an entry has no screen (unless it is marked planned with its story ids) or a page breaks a budget.

## Rules

- **UX-01 One primary action.** Every page has exactly one primary action, drawn with the Primary or Gold button. Everything else is secondary, ghost or overflow.
- **UX-02 Action budget.** The content area of a page (navigation excluded) shows no more clickable options than the experience allows for the device. Count buttons, links, chips, tabs, toggles and card taps; a repeated card or row counts once for its pattern.
- **UX-03 Overflow, not clutter.** Options beyond the budget move into a More menu (OverflowMenu popup), a SelectField dropdown, a bottom sheet on mobile, or a details page. Never hide the primary action.
- **UX-04 Card actions.** A card or row shows at most two actions; any further actions go in its More (⋯) menu.
- **UX-05 Choices are dropdowns.** Any choice of more than three options uses SelectField; two or three options may use SegmentedTabs or a toggle.
- **UX-06 Must-show content first.** The must-show items of a page are visible without scrolling on laptop and tablet, and in the first screen and a half on mobile.
- **UX-07 Every state designed.** Each page designs loading (skeleton or spinner within 300 ms), empty (what it means and the next step), error (plain words and Try again) and success (what changed).
- **UX-08 Audience-aware.** Pages a guest cannot use are not linked for guests; a guest who opens one sees sign-in on the page, not an error.
- **UX-09 Smooth motion everywhere.** Every portal (Public, Data Entry, Metadata) on web, Android and iOS uses the shared motion tokens: page changes fade and rise (220 ms), sidebars, drawers and sheets slide (260 ms), dropdowns and menus scale in (160 ms), tab indicators slide, list items appear, leave and reorder smoothly, skeletons fade into content. Animate transform and opacity only, at 60 fps, on the UI thread, never longer than 360 ms (welcome video cross-fade excepted) and never on data reloads. Reduced-motion and the OS remove-animations settings get plain fades of at most 120 ms or none.
- **UX-10 Accessible.** Touch targets are at least 44 px, every control has an accessible label, contrast meets WCAG AA, and focus order follows reading order.
- **UX-11 Privacy first.** Photos, contact details and income appear only when the owner's privacy settings and the connection allow it; otherwise show why and how to ask.
- **UX-12 Plain copy.** Headings say what the page is for; buttons start with a verb; errors say what to do next. No internal codes on screen.
- **UX-13 One page, three structures.** Every Public Portal page uses one page template (Landing, Auth, Hub, List, Detail, Workspace, Wizard, Conversation, Commerce) and renders the same content in the Lean, Premium and Classic structures; the template, not the page, places must-show content, the primary action and overflow for the experience and device. Staff choose the experience; members never see a switch.
- **UX-14 Light and dark mode.** Every Public Portal page works in Light and Dark with identical structure, content and actions. The mode follows the device setting unless the member picks Light, Dark or System in Account; the choice is applied before the first paint. Both modes meet WCAG AA, photos are never inverted, and switching never moves layout or loses data.

## Experiences and action budgets

Visible clickable options in the content area, navigation excluded (laptop / tablet / mobile).

| Experience | Structure | Budget | Navigation | Overflow |
|------------|-----------|--------|------------|----------|
| lean | Light left sidebar that opens, collapses to an icon rail and closes completely; flat white cards with hairline borders, generous whitespace and one ink primary action per page. | 2-12 / 2-10 / 2-6 | Sidebar groups; at most 15 links, grouped under at most 5 headings. | OverflowMenu popup on cards; SelectField for choices; bottom sheet on mobile. |
| premium | Glass top bar with at most 5 links plus a Menu dropdown; full-bleed photography; large rounded photo-led cards. | 2-10 / 2-8 / 2-5 | Top bar: at most 5 links, the rest in the Menu dropdown; mobile shows the Menu only. | Everything past the budget goes into the More popup, a dropdown or a bottom sheet; cards show one action plus More. |
| classic | Editorial: centred column, a tab row under the masthead, biodata-style rows. | 2-8 / 2-7 / 2-5 | Masthead tab row: at most 7 tabs, the rest in a More tab. | Secondary options become text links under the section or a More dropdown. |

## Pages

- [Public Portal](public.md): 31 pages, for guests, members and family managers
- [Data Entry Portal](dataEntry.md): 18 pages, for brokers, matchmakers and bureau staff
- [Metadata Portal (Control Center)](metadata.md): 21 pages, for platform admins
