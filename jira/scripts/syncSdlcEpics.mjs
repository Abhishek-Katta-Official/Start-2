import { readFileSync } from 'node:fs';
import { join } from 'node:path';
import { countRequests } from './atlassianClient.mjs';
import { createDocument } from './createDocument.mjs';
import {
  announceMode,
  createIssue,
  describeLinks,
  isApplyMode,
  linkBlockingIssue,
  projectKey,
  recordUpdate,
  searchIssues,
} from './jiraOperations.mjs';

const plan = JSON.parse(readFileSync(join(import.meta.dirname, '..', 'plan', 'sdlcEpics.json'), 'utf8'));
const confluenceSource = 'Source: Confluence page "ChatGPT Prompt for Epic Creation" (491521) and docs/ARCHITECTURE.md.';

function describeEpic(epic) {
  return createDocument([
    { paragraph: epic.purpose },
    { heading: 'Deliverables' },
    { bullets: epic.deliverables },
    { heading: 'Depends on' },
    { bullets: epic.dependsOn.length > 0 ? epic.dependsOn.map((code) => `${code}: ${plan.find((item) => item.code === code).name}`) : ['None'] },
    { heading: 'Repository bricks' },
    { bullets: epic.bricks.length > 0 ? epic.bricks : ['Not brick-specific'] },
    { paragraph: `Phase: ${epic.phase}. ${confluenceSource}` },
  ]);
}

announceMode();

const existingEpics = await searchIssues(`project = ${projectKey} AND issuetype = Epic`);
const keysByCode = new Map();

for (const epic of plan) {
  const match = existingEpics.find(
    (issue) => issue.key === epic.existingKey || issue.fields.summary.startsWith(`${epic.code}:`),
  );
  if (match) {
    keysByCode.set(epic.code, match.key);
  }
}

const log = [];

for (const epic of plan.filter((item) => !keysByCode.has(item.code))) {
  const summary = `${epic.code}: ${epic.name}`;

  if (!isApplyMode) {
    console.log(`would create Epic "${summary}" [${epic.labels.join(', ')}]`);
    keysByCode.set(epic.code, `(new ${epic.code})`);
    continue;
  }

  const key = await createIssue({
    issueType: 'Epic',
    summary,
    description: describeEpic(epic),
    labels: ['sdlc', ...epic.labels],
  });
  keysByCode.set(epic.code, key);
  log.push(`Created ${key} ${summary}`);
  console.log(`created ${key} ${summary}`);
}

const refreshedEpics = isApplyMode ? await searchIssues(`project = ${projectKey} AND issuetype = Epic`) : existingEpics;
const isAlreadyLinked = (blockingKey, blockedKey) => {
  const blocked = refreshedEpics.find((issue) => issue.key === blockedKey);
  return blocked
    ? describeLinks(blocked).some((link) => link.type === 'Blocks' && link.key === blockingKey)
    : false;
};

let verifiedDirection = false;

for (const epic of plan) {
  for (const dependencyCode of epic.dependsOn) {
    const blockingKey = keysByCode.get(dependencyCode);
    const blockedKey = keysByCode.get(epic.code);

    if (isAlreadyLinked(blockingKey, blockedKey)) {
      continue;
    }

    if (!isApplyMode) {
      console.log(`would link ${blockingKey} (${dependencyCode}) blocks ${blockedKey} (${epic.code})`);
      continue;
    }

    await linkBlockingIssue(blockingKey, blockedKey);
    log.push(`Linked ${blockingKey} blocks ${blockedKey}`);

    if (!verifiedDirection) {
      const [blocked] = await searchIssues(`key = ${blockedKey}`);
      const link = describeLinks(blocked).find((item) => item.key === blockingKey);
      if (link?.direction !== 'inward') {
        throw new Error(`Link direction check failed for ${blockingKey} -> ${blockedKey}; stopping so it can be fixed.`);
      }
      verifiedDirection = true;
    }
  }
}

if (log.length > 0) {
  recordUpdate('Sync SDLC epics', log);
}

console.log(`Done with ${countRequests()} requests.`);
