# QA findings: cycle 5 (2026-12-24)

Lifecycle steps 5 to 7 for cycle 5 "Branches that are run properly". An independent code review found most of these; the browser tests found the rest.

## Results

| Suite | Tests | Result |
|-------|-------|--------|
| Search (01, 02) | 20 | 20 passed |
| Interests, photo requests, privacy (03 to 05) | 30 | 30 passed |
| Walk-in, access control, phone width (06 to 08) | 19 | 19 passed |
| Notifications, live chat, every screen, verification (09 to 12) | 28 | 28 passed |
| Matchmaker (13) | 17 | 17 passed |
| Branches (14), new | 12 | The full run stopped on QA-20261224-47; 12 passed after the fix |
| **All** | **126** | **All passed**, over the full run and one rerun of the suites that depend on events (03, 04, 10, 12, 13, 14) |

## Findings

| ID | Area | Severity | Problem | Status |
|----|------|----------|---------|--------|
| QA-20261224-34 | Functional | High | An accepted move that met another change at the same moment was marked as failed for good. | Fixed (BR-05): it stays accepted and the hourly job finishes it |
| QA-20261224-35 | Functional | Medium | Staff could transfer a member to the bureau they were already in and skip the member's right to stay. | Fixed (BR-05): refused with `member.move_needs_request` |
| QA-20261224-36 | Functional | Medium | A move could be accepted into a branch that had been paused or closed since it was asked. | Fixed (BR-05) |
| QA-20261224-37 | Functional | Medium | A move stayed open after the member changed branch themselves or left. | Fixed (BR-05): it ends by itself |
| QA-20261224-38 | Functional | Medium | A member whose main bureau was outside the staff member's bureau looked as if they had none. | Fixed |
| QA-20261224-39 | Functional | Medium | One broken record stopped the hourly repair for everyone after it. | Fixed (MM-16) |
| QA-20261224-40 | Functional | Low | Choosing self-service left the old branch open in the member's history. | Fixed |
| QA-20261224-41 | UX | Low | When two people edited one branch, the second lost what they had typed. | Fixed (BR-08): the form keeps it and offers the latest version |
| QA-20261224-42 | Functional | Low | Two people editing one matchmaker record overwrote each other. | Fixed (MM-01): an old copy is refused |
| QA-20261224-43 | Performance | Low | The hourly repair read every member, and branch counts had no index. | Fixed |
| QA-20261224-44 | Tests | Low | Interrupted moves and refused transfers had no unit tests. | Fixed: 17 tests |
| QA-20261224-45 | UX | Low | With one bureau the new branch form hid the bureau field and could not be saved. | Fixed (BR-08) |
| QA-20261224-46 | UX | Low | The older staff form still offered a direct move that the server now refuses. | Fixed (BR-09): it asks for a move |
| QA-20261224-47 | Functional | High | Older defect in six bricks: after a change, the follow-up work of several bricks ran at the same time on one database connection. Under load it failed, so a moved member kept the old matchmaker and permission until the hourly repair. | Fixed: every brick now runs follow-up work one after the other, and one failure does not stop the others |

Screenshots: `docs/qa/screenshots/2026-12-24-cycle-5/`.

## Not covered

- Android and iOS builds; only the web portals were driven.
- Not automated in a browser: a crash between the two saves of an accepted move, and the hourly repair. Unit tests cover both.
- Follow-up work that keeps failing waits for the next change in that brick or a restart; there is no timer that retries it.
