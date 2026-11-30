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

const plan = JSON.parse(readFileSync(join(import.meta.dirname, '..', 'plan', 'completedWork.json'), 'utf8'));

announceMode();

const epics = await searchIssues(`project = ${projectKey} AND issuetype = Epic`);
const findEpicKey = (code) => epics.find((issue) => issue.fields.summary.startsWith(`${code}:`))?.key;
const log = [];

for (const item of plan) {
  const epicKey = findEpicKey(item.epicCode);

  if (!epicKey) {
    console.log(`skip "${item.summary}": ${item.epicCode} does not exist yet (run jira:epics first)`);
    continue;
  }

  const siblings = await searchIssues(`project = ${projectKey} AND parent = ${epicKey}`);
  const existing = siblings.find((issue) => issue.fields.summary === item.summary);

  if (existing) {
    const status = existing.fields.status.name;
    if (status.toLowerCase() === item.targetStatus.toLowerCase()) {
      console.log(`already tracked: ${existing.key} ${item.summary} (${status})`);
      continue;
    }
    if (!isApplyMode) {
      console.log(`would move ${existing.key} from ${status} to ${item.targetStatus}`);
      continue;
    }
    await transitionIssue(existing.key, item.type, item.targetStatus);
    log.push(`Moved ${existing.key} ${item.summary} to ${item.targetStatus}`);
    continue;
  }

  if (!isApplyMode) {
    console.log(`would create ${item.type} "${item.summary}" under ${epicKey} and move it to ${item.targetStatus}`);
    continue;
  }

  const key = await createIssue({
    issueType: item.type,
    summary: item.summary,
    description: createDocument([{ bullets: item.description }, { paragraph: 'Logged from the repository by jira/scripts/logCompletedWork.mjs.' }]),
    labels: item.labels,
    parentKey: epicKey,
  });
  await transitionIssue(key, item.type, item.targetStatus);
  log.push(`Created ${key} ${item.summary} under ${epicKey} (${item.targetStatus})`);
  console.log(`created ${key} ${item.summary} -> ${item.targetStatus}`);
}

if (log.length > 0) {
  recordUpdate('Log completed repository work', log);
}

console.log(`Done with ${countRequests()} requests.`);
