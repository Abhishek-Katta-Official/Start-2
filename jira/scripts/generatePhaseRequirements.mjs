import { existsSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';

const repositoryRoot = join(import.meta.dirname, '..', '..');
const phases = JSON.parse(readFileSync(join(import.meta.dirname, '..', 'plan', 'journeyPhases.json'), 'utf8'));
const epics = JSON.parse(readFileSync(join(import.meta.dirname, '..', 'plan', 'sdlcEpics.json'), 'utf8'));
const snapshotPath = join(import.meta.dirname, '..', 'snapshots', 'issues.json');
const issues = existsSync(snapshotPath) ? JSON.parse(readFileSync(snapshotPath, 'utf8')) : [];
const outputFolder = join(repositoryRoot, 'docs', 'requirements');
const baseUrl = 'https://kattaabhishekofficial.atlassian.net';

const slugify = (value) => value.toLowerCase().replace(/[^a-z0-9]+/g, '-').replace(/^-|-$/g, '');
const fileNameOf = (phase) => `phase-${phase.number}-${slugify(phase.name)}.md`;
const escapeCell = (value) => String(value).replaceAll('|', '\\|');
const table = (headers, rows) =>
  [`| ${headers.join(' | ')} |`, `|${headers.map(() => '----').join('|')}|`, ...rows.map((row) => `| ${row.map(escapeCell).join(' | ')} |`)].join('\n');
const numbered = (prefix, items) => items.map((item, index) => [`${prefix}-${String(index + 1).padStart(2, '0')}`, item]);
const epicName = (code) => epics.find((epic) => epic.code === code)?.name ?? code;
const jiraKeyOf = (storyId) => issues.find((issue) => issue.summary.startsWith(`${storyId} - `))?.key;
const jiraLink = (storyId) => {
  const key = jiraKeyOf(storyId);
  return key ? `[${key}](${baseUrl}/browse/${key})` : 'not synced';
};
const statusOf = (story) => (story.implemented ? 'Implemented' : 'Planned');

function renderPhase(phase) {
  const code = `P${phase.number}`;
  const implemented = phase.stories.filter((story) => story.implemented).length;
  const points = phase.stories.reduce((sum, story) => sum + story.points, 0);

  return [
    `# Phase ${phase.number}: ${phase.name}`,
    '',
    `> ${phase.tagline}`,
    '',
    table(['Stories', 'Story points', 'Implemented', 'Bricks'], [[String(phase.stories.length), String(points), `${implemented} of ${phase.stories.length}`, phase.bricks.join(', ')]]),
    '',
    '## 1. Goal',
    '',
    phase.goal,
    '',
    '## 2. Journey steps',
    '',
    ...phase.journey.map((step, index) => `${index + 1}. ${step}`),
    '',
    '## 3. End-to-end flow',
    '',
    phase.flow,
    '',
    '## 4. Actors',
    '',
    table(['Actor', 'Role in this phase'], phase.actors),
    '',
    '## 5. Portals and screens',
    '',
    table(['Portal', 'Screens'], phase.portals),
    '',
    '## 6. User stories',
    '',
    table(
      ['ID', 'Story', 'Priority', 'Points', 'Portal', 'Epic', 'Jira', 'Status'],
      phase.stories.map((story) => [story.id, `**${story.title}**: ${story.story}`, story.priority, String(story.points), story.portal, `${story.epic} ${epicName(story.epic)}`, jiraLink(story.id), statusOf(story)]),
    ),
    '',
    '## 7. Acceptance criteria',
    '',
    ...phase.stories.flatMap((story) => [
      `### ${story.id} ${story.title}`,
      '',
      ...story.acceptance.map(([given, when, then]) => `- **Given** ${given} **when** ${when} **then** ${then}.`),
      '',
    ]),
    '## 8. Functional requirements',
    '',
    table(['ID', 'Requirement'], numbered(`FR-${code}`, phase.functional)),
    '',
    '## 9. Business rules',
    '',
    table(['ID', 'Rule'], numbered(`BR-${code}`, phase.rules)),
    '',
    '## 10. API endpoints',
    '',
    ...phase.apis.map((api) => `- \`${api}\``),
    '',
    '## 11. Domain events',
    '',
    phase.events.length > 0 ? phase.events.map((event) => `\`${event}\``).join(', ') : 'None',
    '',
    '## 12. Out of scope for this phase',
    '',
    ...(phase.outOfScope.length > 0 ? phase.outOfScope.map((item) => `- ${item}`) : ['- Nothing']),
    '',
    '## 13. Open questions',
    '',
    ...phase.questions.map((question) => `- [ ] ${question}`),
    '',
    '## 14. Brick details',
    '',
    ...phase.bricks.map((brick) => `- [${brick}](../../src/Bricks/${brick}/REQUIREMENTS.md)`),
    '',
  ].join('\n');
}

function renderIndex() {
  return [
    '# Requirements by journey phase',
    '',
    'The platform requirements are grouped into the 7 phases of the Master User Journey. Each phase file has goals, the end-to-end flow, user stories with Given / When / Then acceptance criteria, functional requirements, business rules, APIs, events and the bricks involved.',
    '',
    'Generated from `jira/plan/journeyPhases.json` by `npm run jira:phases`. Edit the JSON, not these files.',
    '',
    '```mermaid',
    'flowchart LR',
    '  subgraph P1[Phase 1 Onboarding]',
    '    A[Discover] --> B[Registration] --> C[Profile Creation] --> D[Verification]',
    '  end',
    '  subgraph P2[Phase 2 Matchmaking Path]',
    '    E{Choose path}',
    '    E -->|Self-service| F[Choose Plan] --> G[Search & Filter] --> H[View Matches]',
    '    E -->|Assisted| I[Choose Branch / Matchmaker] --> J[Subscribe Bureau] --> K[Matchmaker Verifies] --> L[Matchmaker Searches DB]',
    '  end',
    '  subgraph P3[Phase 3 Match Engine]',
    '    M[Hard Filters + Score + Horoscope + Override] --> N[Recommendations]',
    '  end',
    '  subgraph P4[Phase 4 Engagement]',
    '    O[Shortlist] --> Q[Send Interest] --> R{Accepted?}',
    '  end',
    '  subgraph P5[Phase 5 Connection]',
    '    S[Chat] --> T[Contact Unlock / Meeting]',
    '  end',
    '  subgraph P6[Phase 6 Outcome]',
    '    U[Family Discussion] --> V[Relationship] --> W[Marriage]',
    '  end',
    '  D --> E',
    '  H --> M',
    '  L --> M',
    '  N --> O',
    '  R -->|Yes| S',
    '  R -->|No| X[Rejected / Expired]',
    '  T --> U',
    '```',
    '',
    '**Phase 7 (cross-cutting, every step):** Privacy & Safety | Notifications | Audit Log | Tenant Isolation | Subscription Feature Gates.',
    '',
    table(
      ['Phase', 'Focus', 'Stories', 'Points', 'Implemented', 'Main bricks'],
      phases.map((phase) => [
        `[${phase.number}. ${phase.name}](${fileNameOf(phase)})`,
        phase.tagline,
        String(phase.stories.length),
        String(phase.stories.reduce((sum, story) => sum + story.points, 0)),
        String(phase.stories.filter((story) => story.implemented).length),
        phase.bricks.join(', '),
      ]),
    ),
    '',
    '## Jira',
    '',
    'Every story exists in the SCRUM project under its SDLC epic with the label `phase-<n>` (for example the Jira filter `labels = phase-1`). Implemented stories are moved to Done.',
    '',
  ].join('\n');
}

mkdirSync(outputFolder, { recursive: true });
phases.forEach((phase) => writeFileSync(join(outputFolder, fileNameOf(phase)), renderPhase(phase)));
writeFileSync(join(outputFolder, 'README.md'), renderIndex());
console.log(`Wrote ${phases.length} phase files and docs/requirements/README.md`);
