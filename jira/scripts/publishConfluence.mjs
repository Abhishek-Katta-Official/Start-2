import { readdirSync, readFileSync } from 'node:fs';
import { join } from 'node:path';
import { countRequests, requestAtlassian } from './atlassianClient.mjs';
import { announceMode, isApplyMode, recordUpdate } from './jiraOperations.mjs';

const backlogFolder = join(import.meta.dirname, '..', '..', 'docs', 'backlog');
const spaceId = (process.env.CONFLUENCE_SPACE_IDS ?? '').split(',').filter(Boolean)[0];
const rootParentId = process.env.CONFLUENCE_BACKLOG_PARENT_ID ?? '196701';
const rootTitle = 'Project Backlog & Gap Analysis';

const escapeHtml = (text) => text.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;');

function renderInline(text) {
  return escapeHtml(text)
    .replace(/\[([^\]]+)\]\((https?:[^)]+)\)/g, '<a href="$2">$1</a>')
    .replace(/\[([^\]]+)\]\([^)]+\)/g, '$1')
    .replace(/\*\*([^*]+)\*\*/g, '<strong>$1</strong>')
    .replace(/`([^`]+)`/g, '<code>$1</code>')
    .replace(/^\[x\] /, '&#9989; ')
    .replace(/^\[ \] /, '&#11036; ');
}

function renderTable(lines) {
  const cells = (line) => line.slice(1, -1).split(' | ').map((cell) => cell.trim());
  const [header, , ...rows] = lines;
  return [
    '<table><tbody>',
    `<tr>${cells(header).map((cell) => `<th>${renderInline(cell)}</th>`).join('')}</tr>`,
    ...rows.map((row) => `<tr>${cells(row).map((cell) => `<td>${renderInline(cell)}</td>`).join('')}</tr>`),
    '</tbody></table>',
  ].join('');
}

function convertMarkdown(markdown) {
  const lines = markdown.split('\n');
  const output = [];
  for (let index = 0; index < lines.length; index += 1) {
    const line = lines[index];
    if (line.startsWith('|')) {
      const block = [];
      while (index < lines.length && lines[index].startsWith('|')) block.push(lines[index++]);
      index -= 1;
      output.push(renderTable(block));
    } else if (line.startsWith('- ')) {
      const block = [];
      while (index < lines.length && lines[index].startsWith('- ')) block.push(lines[index++].slice(2));
      index -= 1;
      output.push(`<ul>${block.map((item) => `<li>${renderInline(item)}</li>`).join('')}</ul>`);
    } else if (/^#{1,3} /.test(line)) {
      const level = line.indexOf(' ');
      output.push(`<h${level}>${renderInline(line.slice(level + 1))}</h${level}>`);
    } else if (line.startsWith('> ')) {
      output.push(`<blockquote><p>${renderInline(line.slice(2))}</p></blockquote>`);
    } else if (line.trim()) {
      output.push(`<p>${renderInline(line)}</p>`);
    }
  }
  return output.join('\n');
}

async function findPage(title) {
  const result = await requestAtlassian(`/wiki/api/v2/spaces/${spaceId}/pages?title=${encodeURIComponent(title)}&limit=1`);
  return result.results[0] ?? null;
}

async function upsertPage(title, markdown, parentId) {
  const body = { representation: 'storage', value: convertMarkdown(markdown) };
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

const titleOf = (markdown) => markdown.split('\n')[0].replace(/^# /, '').trim();

if (!spaceId) {
  throw new Error('Set CONFLUENCE_SPACE_IDS in the Atlassian section of appsettings.Secrets.json');
}

announceMode();
const readme = readFileSync(join(backlogFolder, 'README.md'), 'utf8');
const rootId = await upsertPage(rootTitle, readme.replace(/^# .*\n/, ''), rootParentId);
const log = [`${isApplyMode ? 'Published' : 'Planned'} "${rootTitle}" (${rootId})`];

const backlogFiles = readdirSync(backlogFolder).sort();
const pageFiles = [...backlogFiles.filter((name) => name.startsWith('portal-')), ...backlogFiles.filter((name) => name.startsWith('epic-'))];

for (const file of pageFiles) {
  const markdown = readFileSync(join(backlogFolder, file), 'utf8');
  const title = `Backlog ${titleOf(markdown)}`;
  const pageId = await upsertPage(title, markdown.replace(/^# .*\n/, ''), rootId);
  log.push(`Published "${title}" (${pageId})`);
}

if (isApplyMode) {
  recordUpdate('Publish backlog pages to Confluence', log);
}
console.log(`${log.length} pages, ${countRequests()} requests.`);
