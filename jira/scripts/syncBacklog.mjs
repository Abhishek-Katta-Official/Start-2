import { countRequests } from './atlassianClient.mjs';
import { createDocument } from './createDocument.mjs';
import { announceMode, createIssue, isApplyMode, projectKey, recordUpdate, searchIssues, transitionIssue, updateIssue } from './jiraOperations.mjs';
import { backlogSummary, listSpecificationSections, listSubtasks, readBacklog, taskLine } from './readBacklog.mjs';

function describeStory(epic, story) {
  return createDocument([
    { paragraph: story.story },
    { heading: 'Acceptance criteria' },
    { bullets: story.acceptance.map(([given, when, then]) => `Given ${given}, when ${when}, then ${then}.`) },
    { heading: 'Tasks' },
    { bullets: story.tasks.map(taskLine) },
    ...(story.design ? [{ heading: 'Design' }, { bullets: story.design }] : []),
    ...(story.progress ? [{ heading: 'Progress' }, { bullets: story.progress }] : []),
    ...listSpecificationSections(story).flatMap((section) => [{ heading: section.heading }, { bullets: section.bullets }]),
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
const existingSubtasks = await searchIssues(`project = ${projectKey} AND labels = backlog-task`, ['summary', 'status']);
const subtaskType = process.env.JIRA_SUBTASK_TYPE ?? 'Subtask';
let subtasksCreated = 0;

async function syncSubtasks(storyKey, story) {
  for (const task of listSubtasks(story)) {
    const summary = `${task.id} - ${task.title}`.slice(0, 250);
    let issue = existingSubtasks.find((item) => item.fields.summary.startsWith(`${task.id} - `));
    const status = task.status ?? 'To Do';
    if (!issue) {
      if (!isApplyMode || !storyKey) {
        console.log(`would create subtask ${summary} -> ${status}`);
        continue;
      }
      const key = await createIssue({ issueType: subtaskType, summary, description: createDocument([{ paragraph: task.title }]), labels: ['backlog-task'], parentKey: storyKey });
      subtasksCreated += 1;
      log.push(`Created subtask ${key} ${summary} under ${storyKey}`);
      issue = { key, fields: { status: { name: 'To Do' } } };
    }
    if (issue.fields.status.name.toLowerCase() === status.toLowerCase()) continue;
    if (!isApplyMode) {
      console.log(`would move subtask ${issue.key} ${summary} to ${status}`);
      continue;
    }
    await transitionIssue(issue.key, subtaskType, status);
    log.push(`Moved subtask ${issue.key} ${summary} to ${status}`);
  }
}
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

    await syncSubtasks(key ?? issue?.key, story);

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

console.log(`Created ${created}, moved ${moved}, subtasks created ${subtasksCreated}, ${countRequests()} requests.`);
