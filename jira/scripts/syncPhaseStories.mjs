import { readFileSync } from 'node:fs';
import { join } from 'node:path';
import { countRequests } from './atlassianClient.mjs';
import { createDocument } from './createDocument.mjs';
import {
  announceMode,
  createIssue,
  isApplyMode,
  projectKey,
  recordUpdate,
  searchIssues,
  transitionIssue,
} from './jiraOperations.mjs';

const phases = JSON.parse(readFileSync(join(import.meta.dirname, '..', 'plan', 'journeyPhases.json'), 'utf8'));
const plan = JSON.parse(readFileSync(join(import.meta.dirname, '..', 'plan', 'sdlcEpics.json'), 'utf8'));
const shouldMarkImplemented = process.argv.includes('--mark-implemented');

function describeStory(phase, story) {
  return createDocument([
    { paragraph: story.story },
    { heading: 'Acceptance criteria' },
    { bullets: story.acceptance.map(([given, when, then]) => `Given ${given}, when ${when}, then ${then}.`) },
    { heading: 'Details' },
    {
      bullets: [
        `Journey phase ${phase.number}: ${phase.name} (${phase.tagline})`,
        `Portal: ${story.portal}`,
        `Priority: ${story.priority}; story points: ${story.points}`,
        `Bricks: ${phase.bricks.join(', ')}`,
        `Requirements: docs/requirements/phase-${phase.number}-*.md`,
      ],
    },
  ]);
}

announceMode();

const epics = await searchIssues(`project = ${projectKey} AND issuetype = Epic`);
const epicKeyOf = (code) => {
  const planned = plan.find((epic) => epic.code === code);
  return epics.find((issue) => issue.key === planned?.existingKey || issue.fields.summary.startsWith(`${code}:`))?.key;
};
const existing = await searchIssues(`project = ${projectKey} AND labels = journey`);
const findExisting = (storyId) => existing.find((issue) => issue.fields.summary.startsWith(`${storyId} - `));

const log = [];
let created = 0;
let moved = 0;

for (const phase of phases) {
  for (const story of phase.stories) {
    const summary = `${story.id} - ${story.title}`;
    const targetStatus = shouldMarkImplemented && story.implemented ? 'Done' : 'To Do';
    let issue = findExisting(story.id);
    let key = issue?.key;

    if (!key) {
      const parentKey = epicKeyOf(story.epic);
      if (!isApplyMode) {
        console.log(`would create Story "${summary}" under ${parentKey} [phase-${phase.number}, ${story.priority}] -> ${targetStatus}`);
        continue;
      }

      key = await createIssue({
        issueType: 'Story',
        summary,
        description: describeStory(phase, story),
        labels: ['journey', `phase-${phase.number}`, story.priority.toLowerCase(), story.portal.toLowerCase().replace(/\s+/g, '-')],
        parentKey,
      });
      created += 1;
      log.push(`Created ${key} ${summary} under ${parentKey}`);
      issue = { fields: { status: { name: 'Idea' } } };
    }

    if (issue.fields.status.name.toLowerCase() === targetStatus.toLowerCase()) {
      continue;
    }

    if (!isApplyMode) {
      console.log(`would move ${key} ${summary} from ${issue.fields.status.name} to ${targetStatus}`);
      continue;
    }

    await transitionIssue(key, 'Story', targetStatus);
    moved += 1;
    log.push(`Moved ${key} ${summary} to ${targetStatus}`);
  }
}

if (log.length > 0) {
  recordUpdate(shouldMarkImplemented ? 'Sync journey phase stories (mark implemented)' : 'Sync journey phase stories', log);
}

console.log(`Created ${created}, moved ${moved}, ${countRequests()} requests.`);
