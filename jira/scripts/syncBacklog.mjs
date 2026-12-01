import { countRequests } from './atlassianClient.mjs';
import { createDocument } from './createDocument.mjs';
import { announceMode, createIssue, isApplyMode, projectKey, recordUpdate, searchIssues, transitionIssue, updateIssue } from './jiraOperations.mjs';
import { backlogSummary, readBacklog } from './readBacklog.mjs';

function describeStory(epic, story) {
  return createDocument([
    { paragraph: story.story },
    { heading: 'Acceptance criteria' },
    { bullets: story.acceptance.map(([given, when, then]) => `Given ${given}, when ${when}, then ${then}.`) },
    { heading: 'Tasks' },
    { bullets: story.tasks },
    ...(story.design ? [{ heading: 'Design' }, { bullets: story.design }] : []),
    ...(story.progress ? [{ heading: 'Progress' }, { bullets: story.progress }] : []),
    { heading: 'Details' },
    {
      bullets: [
        `Epic: ${epic.code} ${epic.name} (${epic.phase})`,
        `Priority: ${story.priority}; story points: ${story.points}; area: ${story.area}`,
        `Bricks: ${epic.bricks.length ? epic.bricks.join(', ') : 'none'}`,
        `Backlog file: docs/backlog/${epic.code.toLowerCase()}-*.md (source jira/plan/backlog/*.json)`,
      ],
    },
  ]);
}

const labelsFor = (epic, story) => [
  'backlog',
  epic.code.toLowerCase(),
  story.priority.toLowerCase(),
  story.area,
  ...(story.portal ? [`portal-${story.portal.toLowerCase().replace(/\s+/g, '-')}`] : []),
];

announceMode();

const epics = readBacklog();
const existing = await searchIssues(`project = ${projectKey} AND labels = backlog`, ['summary', 'status']);
const findExisting = (story) => existing.find((issue) => issue.fields.summary.startsWith(`${story.id} - `));
const refreshIndex = process.argv.indexOf('--refresh');
const refreshIds = refreshIndex >= 0 ? (process.argv[refreshIndex + 1] ?? '').split(',').filter(Boolean) : [];
const log = [];
let created = 0;
let moved = 0;

for (const epic of epics) {
  if (!epic.key) {
    console.log(`skip ${epic.code}: no epic in Jira (run npm run jira:epics -- --apply)`);
    continue;
  }

  for (const story of epic.stories) {
    const summary = backlogSummary(story);
    let issue = findExisting(story);
    let key = issue?.key;

    if (!key) {
      if (!isApplyMode) {
        console.log(`would create ${summary} under ${epic.key} -> ${story.status}`);
        continue;
      }
      key = await createIssue({ issueType: 'Story', summary, description: describeStory(epic, story), labels: labelsFor(epic, story), parentKey: epic.key });
      created += 1;
      log.push(`Created ${key} ${summary} under ${epic.key}`);
      issue = { fields: { status: { name: '' } } };
    }

    if (issue.key && refreshIds.includes(story.id)) {
      if (isApplyMode) {
        await updateIssue(key, { description: describeStory(epic, story), labels: labelsFor(epic, story) });
        log.push(`Refreshed ${key} ${summary}`);
      } else {
        console.log(`would refresh ${key} ${summary}`);
      }
    }

    if (issue.fields.status.name.toLowerCase() === story.status.toLowerCase()) {
      continue;
    }
    if (!isApplyMode) {
      console.log(`would move ${key} ${summary} from ${issue.fields.status.name} to ${story.status}`);
      continue;
    }
    await transitionIssue(key, 'Story', story.status);
    moved += 1;
    log.push(`Moved ${key} ${summary} to ${story.status}`);
  }
}

if (log.length > 0) {
  recordUpdate('Sync detailed backlog stories', log);
}

console.log(`Created ${created}, moved ${moved}, ${countRequests()} requests.`);
