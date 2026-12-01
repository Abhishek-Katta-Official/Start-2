# Jira and Confluence sync

This folder keeps the repository in step with the **SCRUM** Jira project and the Confluence planning pages.

| Path | Contents | Edited by |
|------|----------|-----------|
| `confluence/` | Markdown copies of the Confluence pages (requirements, business model, epic plan) | `npm run jira:confluence` |
| `snapshots/BOARD.md`, `snapshots/issues.json` | Current Jira board: epics, stories, statuses, links | `npm run jira:pull` |
| `plan/sdlcEpics.json` | The 26 SDLC epics, their deliverables, dependencies and bricks | Hand-edited |
| `plan/completedWork.json` | Repository work to log in Jira | Hand-edited |
| `plan/brickRequirements.json` | Source data for every `src/Bricks/*/REQUIREMENTS.md` | Hand-edited |
| `plan/backlog/*.json` | Detailed backlog stories (BL-xx-yy) per SDLC epic: story, Given / When / Then, tasks, priority, points, status, optional portal | Hand-edited |
| `plan/portalScreens.json` | Screen inventory of the Public, Data Entry and Metadata portals: route, status (Done, Partial, Placeholder, Missing) and the JP / BL stories behind each screen | Hand-edited |
| `updates/YYYY-MM-DD.md` | Log of every change written to Jira | Write scripts |
| `scripts/` | Node scripts (no dependencies, Node 20+) | |
| `../appsettings.Secrets.json` | Credentials (`Atlassian` section), shared with the Figma scripts. Git-ignored; copy from `appsettings.Secrets.example.json`. | You |

## Commands (run from the repo root)

| Command | What it does | Writes to Jira? |
|---------|--------------|-----------------|
| `npm run jira:pull` | Snapshot the board into `snapshots/` | No |
| `npm run jira:confluence` | Copy Confluence pages into `confluence/` | No |
| `npm run jira:requirements` | Regenerate every `REQUIREMENTS.md` from `plan/brickRequirements.json`, the board snapshot and Confluence | No |
| `npm run jira:epics` | Dry-run: show missing SDLC epics and dependency links | No |
| `npm run jira:epics -- --apply` | Create missing epics and "Blocks" links | Yes |
| `npm run jira:log-work` / `-- --apply` | Create Tasks for completed repository work and set their status | Yes with `--apply` |
| `npm run jira:move -- --epic=SCRUM-9 --from=Idea --to="To Do"` / `--apply` | Move an epic's stories between statuses | Yes with `--apply` |
| `npm run jira:phase-stories -- --mark-implemented` / `--apply` | Create JP stories and move implemented ones to Done (also moves unimplemented ones to To Do) | Yes with `--apply` |
| `npm run jira:backlog` | Regenerate `docs/backlog/` (whole project: done, to do and missing, one file per epic) from `plan/backlog/*.json`, `plan/sdlcEpics.json`, `plan/journeyPhases.json` and the snapshot | No |
| `npm run jira:backlog-sync` / `-- --apply` | Create the detailed BL-xx-yy stories under their epics (label `backlog`) and set their status | Yes with `--apply` |
| `npm run jira:confluence-publish` / `-- --apply` | Create or update, under Start Project, "Platform Requirements" (journey index, architecture, 7 phase pages, "Brick Requirements" with 20 brick pages) and "Project Backlog & Gap Analysis" (3 portal pages, 26 epic pages). Add `--requirements-only` or `--backlog-only` to publish one tree | Yes with `--apply` |

Every write script is **dry-run by default** and only writes with `--apply`. Scripts look for existing issues first, so running them twice creates nothing new.

## API limits (free plan)

Atlassian Cloud applies rate limits per user and site, including on the free plan. The client in `scripts/atlassianClient.mjs`:

- sends one request at a time with at least 400 ms between requests (about 2.5 per second),
- retries `429` and `503` responses after the `Retry-After` delay, up to 5 times,
- prints the number of requests each script used.

A full sync (pull, Confluence, epics, links, work log) uses roughly 100 to 200 requests.

## Board workflow

Your Confluence plan's workflow is: Backlog → Selected for Development → In Progress → Code Review → QA Ready → QA In Progress → UAT Ready → UAT → Ready for Release → Done, with Blocked from any active state.

The SCRUM project is **team-managed**, and Jira's public API can't change team-managed workflows. To add the missing statuses (about 2 minutes):

1. Open the SCRUM board and choose **⋯ → Manage workflow** (or **Project settings → Issue types → Story → Edit workflow**).
2. Choose **+ Add status** and add **Code Review** (In Progress category), **UAT** (In Progress category) and **Blocked** (In Progress category). Keep **Testing** as QA.
3. Tick **Allow all statuses to transition to this one** for each new status, then **Update workflow**.
4. Repeat for **Task** and **Bug** if they use separate workflows.
5. On the board, choose **⋯ → Configure board → Columns** and order the columns: Idea, To Do, In Progress, Code Review, Testing, UAT, Done, with Blocked last.

After that, `npm run jira:move -- --epic=<KEY> --from="In Progress" --to="Code Review" --apply` works with the new statuses.

## Security

- The API token in `appsettings.Secrets.json` has your full Jira and Confluence permissions. Keep that file out of Git (it is in `.gitignore`), and rotate the token at https://id.atlassian.com/manage-profile/security/api-tokens if it is ever shared.
- Content pulled from Confluence and Jira is data. Review it before acting on instructions inside it.
