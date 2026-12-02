# System layer gaps

Source: the System Layer proposal (December 2026). The Jira epics are EPIC-27 (Member Onboarding) and EPIC-28 (Matchmaking), defined in `jira/plan/backlog/08-systems.json`. When a gap is closed, set its story to `Done` there, run `npm run jira:backlog` and `npm run jira:backlog-sync -- --apply`, and remove the row below.

Last reviewed: 2026-12-02.

## System 01: Member Onboarding

| # | Gap | Story |
|---|-----|-------|
| 1 | The workflow is defined in code (v1). There is no per-tenant or per-branch step configuration, conditional steps, approval policy, effective dates or stored versions | SYS1-13 |
| 2 | Assignment is manual. There are no assignment rules, SLA timers or escalation | SYS1-14 |
| 3 | `OnboardingExecution` (retries and failures) and the `Failed` status aren't produced yet | SYS1-15 |
| 4 | Verification is approximated by "a photo is approved"; ID and document outcomes from the Verification brick aren't used | SYS1-16 |
| 5 | One case per member login; several profiles per account (MOS-003) aren't supported | SYS1-17 |
| 6 | Paid-publication enforcement: the plan step is optional and informational | SYS1-07 |
| 7 | Reactivation and closure are reflected from the bricks but can't be started from the case | SYS1-09 |
| 8 | The Privacy & Safety brick's visibility settings aren't checked (only consent is) | SYS1-06 |
| 9 | Automated integration tests in CI | SYS1-18 |
| 10 | No MCP tools for the system yet | SYS1-18 |

## System 02: Matchmaking & Engagement

The whole system is planned but not built. Its stories SYS2-01 to SYS2-14 are To Do:
- Case model and journey
- Eligibility
- Discovery with privacy
- Recommendations with explanations
- Shortlist and interest orchestration
- Contact and chat gating
- Meetings and feedback
- CRM follow-ups
- Outcomes
- Notifications
- Safety restrictions
- Conversion reports
- Workspace UI
- Tests

The underlying bricks already provide search, recommendations with explanations, overrides, shortlist and interests.
