import { mkdirSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';
import { countRequests, requestAtlassian } from './atlassianClient.mjs';
import { convertStorageToMarkdown } from './convertStorageToMarkdown.mjs';

const outputFolder = join(import.meta.dirname, '..', 'confluence');
const spaceIds = (process.env.CONFLUENCE_SPACE_IDS ?? '').split(',').filter(Boolean);

const slugify = (title) => title.toLowerCase().replace(/[^a-z0-9]+/g, '-').replace(/^-|-$/g, '');

async function listPages(spaceId) {
  const pages = [];
  let path = `/wiki/api/v2/spaces/${spaceId}/pages?limit=100`;

  while (path) {
    const result = await requestAtlassian(path);
    pages.push(...result.results);
    path = result._links?.next ?? null;
  }

  return pages;
}

mkdirSync(outputFolder, { recursive: true });

const index = [];

for (const spaceId of spaceIds) {
  for (const page of await listPages(spaceId)) {
    const detail = await requestAtlassian(`/wiki/api/v2/pages/${page.id}?body-format=storage`);
    const fileName = `${page.id}-${slugify(page.title)}.md`;
    const markdown = convertStorageToMarkdown(detail.body?.storage?.value ?? '');

    writeFileSync(
      join(outputFolder, fileName),
      `# ${page.title}\n\n> Confluence page ${page.id}, version ${detail.version.number}, pulled ${new Date().toISOString()}\n\n${markdown}\n`,
    );

    index.push({ id: page.id, title: page.title, parentId: page.parentId, version: detail.version.number, fileName });
  }
}

writeFileSync(join(outputFolder, 'index.json'), `${JSON.stringify(index, null, 2)}\n`);
console.log(`Pulled ${index.length} Confluence pages with ${countRequests()} requests`);
