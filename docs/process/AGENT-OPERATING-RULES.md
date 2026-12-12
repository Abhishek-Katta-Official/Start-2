# Agent operating rules

Every agent follows these rules on every task. The owner's priority is **consistent results first, then saving tokens, then speed**.

## Consistency

- **Same model for the same kind of work.** Choose it with `npm run -s route -- --agent <name> "<task>"`; never pick one by feel.
  - Code is written by sonnet; high-risk work and reviews by opus.
  - haiku only reads and searches, and never edits.
  - fable is never chosen automatically.
- **Same shape of prompt.** Every Agent prompt has four parts:
  1. **Scope:** story IDs and the files the agent owns.
  2. **Read:** the exact files and sections to read.
  3. **Done when:** the checks that must pass.
  4. **Report:** the format below.
- **Patterns over invention.** Copy how the nearest existing brick does the same thing (controller, service, mapper, test, migration) before writing anything new. If two patterns exist, use the newer one and name it in the report.
- **One story per commit.** The message is `<type>(<brick>): <story id> <what changed>`, with a body that says why, ending with the co-author line.
- **Same report every time:**
  ```
  Branch: <name>
  Stories: <ID> built | partial (<what is missing>) | not started
  Checks: build <warnings>/<errors>, tests <passed>/<failed>, typecheck <ok|n errors>, rules <n>
  Migrations: <names or none>
  Deferred or blocked: <items, or none>
  Needs from the main session: <contract changes, decisions, or none>
  ```
- **Never guess silently.** When a requirement is unclear, pick the option that matches the spec and the existing code, and list it under "Deferred or blocked".

## Saving tokens

- **Read only what the task needs.** Use Grep to find the place, then read that part with an offset and limit. Do not read whole large files, generated files, migrations, `docs/backlog/` or lock files.
- **Quiet, narrow builds while working.**
  - Build: `dotnet build <changed project>.csproj -nologo -v q 2>&1 | tail -5`.
  - Test: `dotnet test tests/Matrimony.<Brick>.Tests -nologo -v q 2>&1 | tail -5`.
  - Run the full `dotnet build Matrimony.sln` and `dotnet test Matrimony.sln` once, at the end.
- **Trim command output.** Pipe long output through `tail`, `grep` or `head`; only print errors in full.
- **No re-reading.** Do not read a file again after editing it; the edit tool already confirms the change.
- **Scripts for bookkeeping.** Use these instead of reasoning through them by hand:
  - tracker: `npm run -s tracker:set -- story <ID> <status>` or `agent <name> <status>`;
  - Markdown regeneration: `npm run jira:requirements` and `npm run jira:backlog`;
  - agent defaults: `npm run route:sync`.
- **Short prompts.** Point agents at files instead of pasting their content into the prompt.
- **Parallel only when it pays.** Run at most three implementation agents at once, so one usage limit doesn't stop all of them together. Resume a stopped agent with SendMessage; never start a new one for the same work.
- **Brief reports.** Use the report format above. No narration of each step.
