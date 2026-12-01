import { appendFileSync, mkdirSync } from 'node:fs';
import { join } from 'node:path';
import { requestAtlassian } from './atlassianClient.mjs';

export const projectKey = process.env.JIRA_PROJECT_KEY ?? 'SCRUM';
export const isApplyMode = process.argv.includes('--apply');

const transitionCache = new Map();
const updatesFolder = join(import.meta.dirname, '..', 'updates');

export async function searchIssues(jql, fields = ['summary', 'issuetype', 'status', 'parent', 'issuelinks']) {
  const issues = [];
  let nextPageToken;

  do {
    const page = await requestAtlassian('/rest/api/3/search/jql', {
      method: 'POST',
      body: { jql, maxResults: 100, fields, nextPageToken },
    });
    issues.push(...page.issues);
    nextPageToken = page.isLast ? undefined : page.nextPageToken;
  } while (nextPageToken);

  return issues;
}

export async function createIssue({ issueType, summary, description, labels = [], parentKey }) {
  const created = await requestAtlassian('/rest/api/3/issue', {
    method: 'POST',
    body: {
      fields: {
        project: { key: projectKey },
        issuetype: { name: issueType },
        summary,
        description,
        labels,
        ...(parentKey ? { parent: { key: parentKey } } : {}),
      },
    },
  });

  return created.key;
}

export async function updateIssue(issueKey, { description, labels }) {
  await requestAtlassian(`/rest/api/3/issue/${issueKey}`, {
    method: 'PUT',
    body: { fields: { description, labels } },
  });
}

export async function transitionIssue(issueKey, issueType, targetStatus) {
  const cacheKey = `${issueType}:${targetStatus}`;

  if (!transitionCache.has(cacheKey)) {
    const { transitions } = await requestAtlassian(`/rest/api/3/issue/${issueKey}/transitions`);
    const transition = transitions.find((item) => item.to.name.toLowerCase() === targetStatus.toLowerCase());

    if (!transition) {
      throw new Error(`No transition to "${targetStatus}" for ${issueKey}`);
    }

    transitionCache.set(cacheKey, transition.id);
  }

  await requestAtlassian(`/rest/api/3/issue/${issueKey}/transitions`, {
    method: 'POST',
    body: { transition: { id: transitionCache.get(cacheKey) } },
  });
}

export async function linkBlockingIssue(blockingKey, blockedKey) {
  await requestAtlassian('/rest/api/3/issueLink', {
    method: 'POST',
    body: {
      type: { name: 'Blocks' },
      inwardIssue: { key: blockingKey },
      outwardIssue: { key: blockedKey },
    },
  });
}

export function describeLinks(issue) {
  return (issue.fields.issuelinks ?? []).map((link) =>
    link.outwardIssue
      ? { direction: 'outward', type: link.type.name, key: link.outwardIssue.key }
      : { direction: 'inward', type: link.type.name, key: link.inwardIssue.key },
  );
}

export function recordUpdate(title, lines) {
  mkdirSync(updatesFolder, { recursive: true });
  const date = new Date().toISOString().slice(0, 10);
  const entry = [`\n## ${new Date().toISOString()} - ${title}`, '', ...lines.map((line) => `- ${line}`), ''].join('\n');
  appendFileSync(join(updatesFolder, `${date}.md`), entry);
}

export function announceMode() {
  console.log(isApplyMode ? 'APPLY mode: changes will be written to Jira.' : 'DRY-RUN mode: nothing will be written. Add --apply to write.');
}
