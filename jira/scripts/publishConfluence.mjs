import { readdirSync, readFileSync } from 'node:fs';
import { join } from 'node:path';
import { countRequests, requestAtlassian } from './atlassianClient.mjs';
import { announceMode, isApplyMode, recordUpdate } from './jiraOperations.mjs';
import { convertMarkdownToStorage } from './markdownToStorage.mjs';

const repositoryRoot = join(import.meta.dirname, '..', '..');
const spaceId = (process.env.CONFLUENCE_SPACE_IDS ?? '').split(',').filter(Boolean)[0];
const rootParentId = process.env.CONFLUENCE_BACKLOG_PARENT_ID ?? '196701';
const onlyBacklog = process.argv.includes('--backlog-only');
const onlyRequirements = process.argv.includes('--requirements-only');
const readText = (...parts) => readFileSync(join(repositoryRoot, ...parts), 'utf8');
const withoutTitle = (markdown) => markdown.replace(/^# .*\r?\n/, '');
const titleOf = (markdown) => markdown.split('\n')[0].replace(/^# /, '').trim();

function buildBacklogTree() {
  const folder = join(repositoryRoot, 'docs', 'backlog');
  const files = readdirSync(folder).sort();
  const pageFiles = [...files.filter((name) => name.startsWith('portal-')), ...files.filter((name) => name.startsWith('epic-'))];
  return {
    title: 'Project Backlog & Gap Analysis',
    markdown: withoutTitle(readText('docs', 'backlog', 'README.md')),
    children: pageFiles.map((file) => {
      const markdown = readText('docs', 'backlog', file);
      return { title: `Backlog ${titleOf(markdown)}`, markdown: withoutTitle(markdown), children: [] };
    }),
  };
}

function buildBrickIndex(bricks) {
  return [
    'Requirements for each of the 20 product bricks (modular monolith modules). Generated in the repository from `jira/plan/brickRequirements.json` by `npm run jira:requirements`; each brick folder holds the same file as `REQUIREMENTS.md`.',
    '',
    '| Brick | Group | Schema | SDLC epic | MVP scope |',
    '|-------|-------|--------|-----------|-----------|',
    ...bricks.map((brick) => `| ${brick.folder} ${brick.title} | ${brick.group} | ${brick.schema} | ${brick.sdlcEpic} | ${brick.mvp} |`),
  ].join('\n');
}

function buildRequirementsTree() {
  const phaseFiles = readdirSync(join(repositoryRoot, 'docs', 'requirements')).filter((name) => name.startsWith('phase-')).sort();
  const brickData = JSON.parse(readText('jira', 'plan', 'brickRequirements.json'));
  const bricks = Array.isArray(brickData) ? brickData : brickData.bricks;
  const brickFolders = readdirSync(join(repositoryRoot, 'src', 'Bricks')).sort();
  return {
    title: 'Platform Requirements',
    markdown: withoutTitle(readText('docs', 'requirements', 'README.md')),
    children: [
      { title: 'Platform Architecture', markdown: withoutTitle(readText('docs', 'ARCHITECTURE.md')), children: [] },
      ...phaseFiles.map((file) => {
        const markdown = readText('docs', 'requirements', file);
        return { title: titleOf(markdown), markdown: withoutTitle(markdown), children: [] };
      }),
      {
        title: 'Brick Requirements',
        markdown: buildBrickIndex(bricks),
        children: brickFolders.map((folder) => {
          const markdown = readText('src', 'Bricks', folder, 'REQUIREMENTS.md');
          return { title: `${folder.slice(0, 2)} ${titleOf(markdown)}`, markdown: withoutTitle(markdown), children: [] };
        }),
      },
    ],
  };
}

async function findPage(title) {
  const result = await requestAtlassian(`/wiki/api/v2/spaces/${spaceId}/pages?title=${encodeURIComponent(title)}&limit=1`);
  return result.results[0] ?? null;
}

async function upsertPage(title, markdown, parentId) {
  const body = { representation: 'storage', value: convertMarkdownToStorage(markdown) };
  const existing = await findPage(title);
  if (!isApplyMode) {
    console.log(`would ${existing ? 'update' : 'create'} page "${title}"`);
    return existing?.id ?? `new:${title}`;
  }
  if (!existing) {
    const created = await requestAtlassian('/wiki/api/v2/pages', { method: 'POST', body: { spaceId, status: 'current', title, parentId, body } });
    return created.id;
  }
  const detail = await requestAtlassian(`/wiki/api/v2/pages/${existing.id}`);
  await requestAtlassian(`/wiki/api/v2/pages/${existing.id}`, {
    method: 'PUT',
    body: { id: existing.id, status: 'current', title, body, version: { number: detail.version.number + 1, message: 'npm run jira:confluence-publish' } },
  });
  return existing.id;
}

async function publishTree(node, parentId, log) {
  const pageId = await upsertPage(node.title, node.markdown, parentId);
  log.push(`${isApplyMode ? 'Published' : 'Planned'} "${node.title}" (${pageId})`);
  for (const child of node.children) {
    await publishTree(child, pageId, log);
  }
}

if (!spaceId) {
  throw new Error('Set CONFLUENCE_SPACE_IDS in the Atlassian section of appsettings.Secrets.json');
}

announceMode();
const trees = [...(onlyBacklog ? [] : [buildRequirementsTree()]), ...(onlyRequirements ? [] : [buildBacklogTree()])];
const log = [];
for (const tree of trees) {
  await publishTree(tree, rootParentId, log);
}

if (isApplyMode) {
  recordUpdate('Publish requirements and backlog pages to Confluence', log);
}
console.log(`${log.length} pages, ${countRequests()} requests.`);
