# QA findings: cycle 4 (2026-12-24)

Lifecycle steps 5 to 7 for cycle 4 "A matchmaker who works with your permission". An independent code review found most of these; the browser tests found the rest.

## Results

| Suite | Tests | Result |
|-------|-------|--------|
| Search (01, 02) | 20 | 20 passed |
| Interests and photo requests (03, 04) | 21 | 21 passed |
| Privacy, walk-in, access control (05 to 07) | 21 | 21 passed |
| Phone width, notifications, live chat, every screen, verification (08 to 12) | 35 | 34 passed; the staff "every screen" test failed on QA-20261224-31 and passed after the fix |
| Matchmaker (13), new | 17 | 17 passed |
| **All** | **114** | **114 passed**, over the full run and one rerun |

## Findings

| ID | Area | Severity | Problem | Status |
|----|------|----------|---------|--------|
| QA-20261224-22 | Security | High | Staff could give themselves, a colleague or a second account the right to write in a member's name. | Fixed (MEM-35): only the member gives that right, and a staff account never writes for a member |
| QA-20261224-23 | Privacy | High | With permission to send only, a matchmaker's interest accepted a waiting interest and opened the connection. | Fixed (INT-46): answering needs its own permission |
| QA-20261224-24 | Privacy | High | Any matchmaker of the branch could approve photo requests for a member. | Fixed: staff can read them; only the member or a relative with profile access decides |
| QA-20261224-25 | Security | Medium | After staff moved a member to another branch, the old matchmaker kept the permission. | Fixed (MM-02): the move ends both |
| QA-20261224-26 | Functional | Medium | When saving a matchmaker failed halfway, the member could show a matchmaker they did not have. | Fixed for refusals and errors. A crash between the two saves is still possible (gap file) |
| QA-20261224-27 | Security | Medium | Staff could move a member into a branch outside their scope through the older bureau route. | Fixed (MEM-35) |
| QA-20261224-28 | Privacy | Medium | The matchmaker could read why a member asked for someone else. | Fixed: only supervisors read it |
| QA-20261224-29 | Functional | Medium | Closing a connection was listed for both people when one matchmaker served both. | Fixed (MM-15) |
| QA-20261224-30 | UX | Medium | Desk, Curate and Interests knew only the first 50 profiles. | Fixed (MM-04): own members are loaded by id and candidates are searched on the server |
| QA-20261224-31 | UI | Low | The workload page asked for data a matchmaker may not see. | Fixed: it says only supervisors see it |
| QA-20261224-32 | Performance | Low | Opening a member on the desk read each candidate one by one. | Fixed: one read for all |
| QA-20261224-33 | UX | Low | Three texts promised or hid something: the reassignment reason, a dead end after withdrawal, and "the branch will get back to you". | Fixed |
| QA-20261224-21 | Functional | Low | Reading a chat did not mark its notification as read. | Fixed (CHAT-18) |

Screenshots: `docs/qa/screenshots/2026-12-24-cycle-4/`.

## Not covered

- Android and iOS builds; only the web portals were driven.
- Not automated: a permission withdrawn at the same instant as staff record one, an interrupted save between the Member and Matchmaker bricks, and the notification store being down while a chat is read.
- An invitation code made by staff still reaches staff first; see `docs/gaps/member-brick.md`.
