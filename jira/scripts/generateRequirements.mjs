import { readFileSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';

const repositoryRoot = join(import.meta.dirname, '..', '..');
const bricks = JSON.parse(readFileSync(join(import.meta.dirname, '..', 'plan', 'brickRequirements.json'), 'utf8'));
const issues = JSON.parse(readFileSync(join(import.meta.dirname, '..', 'snapshots', 'issues.json'), 'utf8'));
const confluencePages = JSON.parse(readFileSync(join(import.meta.dirname, '..', 'confluence', 'index.json'), 'utf8'));
const journeyPhases = JSON.parse(readFileSync(join(import.meta.dirname, '..', 'plan', 'journeyPhases.json'), 'utf8'));
const sdlcPlan = JSON.parse(readFileSync(join(import.meta.dirname, '..', 'plan', 'sdlcEpics.json'), 'utf8'));
const baseUrl = 'https://kattaabhishekofficial.atlassian.net';

const platformNonFunctional = [
  'Availability 99.9% or better.',
  'API P95 under 500 ms for normal operations; search P95 under 1 s.',
  'Encryption in transit and at rest.',
  'Tenant isolation is mandatory: tenant context comes from the authenticated identity, never from a client-supplied tenantId.',
  'Every administrative and matchmaker action is audited (actor, tenant, action, entity, old and new value, IP, user agent, correlation id).',
  'Privacy is member-controlled and enforced on the server.',
  'DPDP Act (India) and applicable privacy obligations; soft delete is not legal erasure, so a separate anonymization workflow is required.',
  'WCAG-oriented accessibility; OWASP-oriented security.',
  'Logs, metrics and traces through OpenTelemetry.',
  'Works on phone, tablet and laptop, in browsers and as Android / iOS apps.',
];

const table = (headers, rows) =>
  [`| ${headers.join(' | ')} |`, `|${headers.map(() => '----').join('|')}|`, ...rows.map((row) => `| ${row.join(' | ')} |`)].join('\n');

const numbered = (prefix, items) => items.map((item, index) => [`${prefix}-${String(index + 1).padStart(2, '0')}`, item]);

const findIssue = (key) => issues.find((issue) => issue.key === key);

function renderJiraSection(brick) {
  const plannedEpic = sdlcPlan.find((epic) => brick.sdlcEpic.startsWith(`${epic.code}:`));
  const sdlcEpic = issues.find(
    (issue) => issue.type === 'Epic' && (issue.key === plannedEpic?.existingKey || issue.summary === brick.sdlcEpic),
  );
  const lines = [
    sdlcEpic
      ? `- SDLC epic: [${sdlcEpic.key} ${sdlcEpic.summary}](${baseUrl}/browse/${sdlcEpic.key}) (${sdlcEpic.status})`
      : `- SDLC epic: **${brick.sdlcEpic}** (not in Jira yet; run \`npm run jira:epics -- --apply\`).`,
  ];

  const phases = journeyPhases.filter((phase) => phase.bricks.includes(brick.folder));
  if (phases.length > 0) {
    const slug = (name) => name.toLowerCase().replace(/[^a-z0-9]+/g, '-').replace(/^-|-$/g, '');
    lines.push(`- Journey phases: ${phases.map((phase) => `[Phase ${phase.number} ${phase.name}](../../../docs/requirements/phase-${phase.number}-${slug(phase.name)}.md)`).join(', ')}`);
  }

  for (const key of brick.jiraEpics ?? []) {
    const epic = findIssue(key);
    const children = issues.filter((issue) => issue.parent === key);
    lines.push(`- Existing Jira epic: [${key} ${epic?.summary ?? ''}](${baseUrl}/browse/${key}) with ${children.length} stories.`);
  }

  for (const group of brick.jiraStoryGroups ?? []) {
    const stories = issues.filter((issue) => issue.summary.startsWith(group.prefix));
    if (stories.length > 0) {
      lines.push(`- ${group.title}: ${stories.map((story) => `[${story.key}](${baseUrl}/browse/${story.key})`).join(', ')}`);
    }
  }

  return lines.join('\n');
}

function renderSources(brick) {
  return brick.sources
    .map((id) => confluencePages.find((page) => page.id === id))
    .filter(Boolean)
    .map((page) => `- [${page.title}](${baseUrl}/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/${page.id}) (local copy: \`jira/confluence/${page.fileName}\`)`)
    .join('\n');
}

for (const brick of bricks) {
  const code = brick.folder.slice(0, 2);
  const sections = [
    `# ${brick.title} - Requirements`,
    '',
    `**Brick:** ${brick.folder} (${brick.group})`,
    `**Status:** Draft v2. Built from the Confluence planning pages; needs business review and sign-off.`,
    `**Database schema:** \`${brick.schema}\``,
    `**MVP:** ${brick.mvp}`,
    `**Last updated:** ${new Date().toISOString().slice(0, 10)}`,
    '',
    '## 1. Purpose',
    '',
    brick.purpose,
    '',
    '## 2. Actors',
    '',
    table(['Actor', 'Responsibility'], brick.actors),
    '',
    '## 3. Portal usage',
    '',
    table(['Portal', 'Usage'], [
      ['Public Portal', brick.portals.public],
      ['Data Entry Portal', brick.portals.dataEntry],
      ['Metadata Portal', brick.portals.metadata],
    ]),
    '',
    '## 4. User stories',
    '',
    table(['ID', 'Story', 'Priority'], brick.stories.map((story, index) => [`US-${code}-${String(index + 1).padStart(2, '0')}`, story.text, story.priority])),
    '',
    '## 5. Acceptance criteria',
    '',
    ...brick.acceptance.flatMap((criterion) => [
      `**${criterion.story}**`,
      '',
      ...criterion.scenarios.map((scenario) => `- **Given** ${scenario[0]} **when** ${scenario[1]} **then** ${scenario[2]}.`),
      '',
    ]),
    '## 6. Functional requirements',
    '',
    table(['ID', 'Requirement'], numbered(`FR-${code}`, brick.functional)),
    '',
    '## 7. Business rules',
    '',
    table(['ID', 'Rule'], numbered(`BR-${code}`, brick.rules)),
    '',
    '## 8. Domain model',
    '',
    `**Aggregate root:** ${brick.aggregate}`,
    '',
    table(['Entity', 'Table'], brick.entities),
    '',
    ...(brick.states
      ? ['### State machine', '', '```', brick.states, '```', '']
      : []),
    ...(brick.extra ?? []).flatMap((block) => [`### ${block.title}`, '', ...block.lines, '']),
    '## 9. Domain events',
    '',
    table(['Direction', 'Events'], [
      ['Publishes', brick.events.publishes.join(', ') || 'None'],
      ['Consumes', brick.events.consumes.join(', ') || 'None'],
    ]),
    '',
    '## 10. Non-functional requirements',
    '',
    table(['ID', 'Requirement'], numbered(`NFR-${code}`, [...brick.nonFunctional, ...platformNonFunctional])),
    '',
    '## 11. Jira traceability',
    '',
    renderJiraSection(brick),
    '',
    '## 12. Open questions',
    '',
    ...brick.questions.map((question) => `- [ ] ${question}`),
    '',
    '## 13. Sources',
    '',
    renderSources(brick),
    '',
  ];

  writeFileSync(join(repositoryRoot, 'src', 'Bricks', brick.folder, 'REQUIREMENTS.md'), sections.join('\n'));
}

console.log(`Wrote ${bricks.length} REQUIREMENTS.md files`);
