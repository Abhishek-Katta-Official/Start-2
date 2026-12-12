import { readFileSync, writeFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { dirname, join } from 'node:path';

const path = join(dirname(fileURLToPath(import.meta.url)), '..', 'tracker', 'status.json');
const storyStatuses = ['todo', 'in_progress', 'built', 'merged', 'verified'];
const workStatuses = ['pending', 'running', 'paused', 'done', 'skipped', 'failed'];

function fail(message) {
  console.error(message);
  console.error('Usage: tracker:set -- story <ID> <status> | agent <name> <status> [note] | step <number> <status> [summary] | agent-model <name> <model> <effort> [note] | remaining-done <text fragment>');
  process.exit(1);
}

function update(list, match, status, allowed, extra) {
  const item = list.find(match);
  if (!item) fail('Not found in tracker/status.json.');
  if (!allowed.includes(status)) fail(`Status must be one of: ${allowed.join(', ')}`);
  Object.assign(item, { status }, extra);
  return item;
}

const [kind, key, status, ...rest] = process.argv.slice(2);
const tracker = JSON.parse(readFileSync(path, 'utf8'));
const now = new Date().toISOString();
const text = rest.join(' ');
if (kind === 'story') update(tracker.stories, (story) => story.id === key, status, storyStatuses, {});
else if (kind === 'agent') update(tracker.agents, (agent) => agent.name === key, status, workStatuses, { ...(status === 'running' ? { startedOn: now } : {}), ...(status === 'done' ? { finishedOn: now } : {}), ...(text ? { notes: text } : {}) });
else if (kind === 'step') update(tracker.steps, (step) => String(step.number) === key, status, workStatuses, text ? { summary: text } : {});
else if (kind === 'agent-model') { const agent = tracker.agents.find((item) => item.name === key); if (!agent) fail('Not found in tracker/status.json.'); Object.assign(agent, { model: status, effort: rest[0] ?? null, modelNote: rest.slice(1).join(' ') || null }); }
else if (kind === 'remaining-done') tracker.remaining = tracker.remaining.filter((item) => !item.toLowerCase().includes([key, status, ...rest].join(' ').toLowerCase()));
else fail(`Unknown kind: ${kind ?? '(none)'}`);
tracker.updatedOn = now;
writeFileSync(path, `${JSON.stringify(tracker, null, 2)}\n`);
console.log(`tracker: ${kind} ${key ?? ''} ${status ?? ''}`.trim());
