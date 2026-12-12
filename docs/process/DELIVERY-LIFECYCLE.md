# Delivery lifecycle

Every piece of work on this platform, whether a feature, a brick, a system or a portal, goes through these eight steps. Each step runs as its own job, using the agent named in the table, and leaves its result in the repository so the next step and the next session can pick it up. Steps 1 to 7 repeat until step 6 finds no open business-rule, functional, UI or UX gaps for the scope. Step 8 then produces the demo.

| Step | What | Agent (`.claude/agents/`) | Output |
|------|------|---------------------------|--------|
| 1 | Gather what competitors offer: features and facilities of matrimony sites, marriage bureaus and dating apps in the market | `market-research` | `docs/market/competitors.md` |
| 2 | Find the market gaps: what nobody does well, what users complain about, where this platform can be better | `market-research` | `docs/market/gaps.md` |
| 3 | Generate requirements from the gaps and the specs: stories with acceptance criteria and business rules, written per layer: UX, UI, frontend, backend, database, Docker image, deployment, publish, traffic controller, resource controller (Kubernetes) | `requirements-analyst` | `jira/plan/*.json` → `npm run jira:requirements` / `jira:backlog`; `docs/specs/`; `docs/gaps/` |
| 4 | Provide every integration the requirements need: a socket in `Matrimony.Integrations.Abstractions` plus a working development (mock) adapter, and a real adapter where credentials exist | `integration-architect` | `src/BuildingBlocks/Matrimony.Integrations*`; owner needs in `docs/requests/OWNER-REQUESTS.md` |
| 5 | Write the code: secure, fast, consistent data, latest stable technology, few failure paths, readable architecture, one responsibility per action, unit tests | the matching brick agent (`<brick>-brick`), plus `platform-engineer` for Docker, deployment, publish, ingress and Kubernetes, then `code-quality-reviewer` | code, `deploy/`, migrations, unit tests in `tests/`, review notes in `docs/qa/` |
| 6 | Test the complete application with Playwright and find business-rule, functional, UI and UX gaps | `e2e-tester` | `demo/` and end-to-end specs; findings in `docs/qa/findings-<date>.md` |
| 7 | Fix the findings by going round steps 1 to 7 again, scoped to what step 6 found | main session (orchestrates) | closed findings; updated gap files |
| 8 | Create a detailed demo for every flow: Playwright with visible mouse, captions and demo data | `demo-producer` | `demo/tours/`, `demo/journey/`, `demo/data/`, `demo/README.md` |

## Rules for every step

- **Start from what exists.** Read `CLAUDE.md`, the gap files, the latest report in `docs/reports/` and the last findings file before starting.
- **Each step is a job.** Run each step with its agent, in its own worktree when agents run at once. The main session only orchestrates, checks the outputs and commits.
- **Definition of done** (from CLAUDE.md): `dotnet build` with 0 warnings, `dotnet test`, `npm run typecheck`, `npm run check:rules` with 0 violations, `npm audit` with 0 vulnerabilities, `expo-doctor` passing, and the Playwright demo passing with 0 skipped steps. Today's warnings are tomorrow's errors.
- **Commit at every verified checkpoint**, one logical part per commit, with a message detailed enough to read on its own later. Push after each part.
- **Needs from the owner.** When a step needs something only the owner can give (an account, credentials, a decision, legal text, brand assets), add it to [docs/requests/OWNER-REQUESTS.md](../requests/OWNER-REQUESTS.md) and continue with a mock or a sensible default. Never wait silently, and never put secrets in code or chat.
- **Report honestly.** If something was skipped, could not be verified or is mocked, say so in the step output and in the final summary.
