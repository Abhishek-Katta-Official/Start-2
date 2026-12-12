import { existsSync, readdirSync, readFileSync } from 'node:fs';
import { join } from 'node:path';

const planFolder = join(import.meta.dirname, '..', 'plan');
const readJson = (path) => JSON.parse(readFileSync(path, 'utf8'));

export const architectureComponents = [
  { layer: 'Clients', blueprint: 'Browser / Mobile (Member, Matchmaker, Admin)', implementation: 'Expo apps on web, Android and iOS', status: 'Done', backlog: 'BL-19-02' },
  { layer: 'Frontend', blueprint: 'React + TypeScript (React Query, MUI)', implementation: 'Expo SDK 58, React 19, React Native Web, React Query, @matrimony/ui (decision: Expo instead of MUI)', status: 'Done', backlog: 'BL-04-02' },
  { layer: 'Gateway', blueprint: 'API Gateway / BFF (REST + JWT + Tenant Resolution)', implementation: 'REST + JWT in the API host; no gateway, rate limiting or tenant resolution yet', status: 'Partial', backlog: 'BL-04-03, BL-20-06, BL-10-01' },
  { layer: 'Backend', blueprint: '.NET 8 Modular Monolith (Clean Architecture)', implementation: '.NET 10 modular monolith with 20 bricks of 7 projects each, plus an MCP host', status: 'Done', backlog: 'BL-04-01' },
  { layer: 'Data', blueprint: 'PostgreSQL (JSONB)', implementation: 'SQL Server with EF Core 10, schema per brick, JSON columns (decision: SQL Server)', status: 'Done', backlog: 'BL-04-02' },
  { layer: 'Supporting', blueprint: 'Redis Cache', implementation: 'ICacheStore socket with an in-memory adapter', status: 'Partial', backlog: 'BL-20-01' },
  { layer: 'Supporting', blueprint: 'SignalR (Chat)', implementation: 'Not started', status: 'To Do', backlog: 'BL-15-01, BL-15-02' },
  { layer: 'Supporting', blueprint: 'Hangfire Jobs', implementation: 'IBackgroundJobScheduler socket with an in-process adapter (runs the nightly matching job)', status: 'Partial', backlog: 'BL-20-02' },
  { layer: 'Supporting', blueprint: 'Azure Blob Storage', implementation: 'IFileStorage socket with a local-disk adapter', status: 'Partial', backlog: 'BL-20-03, BL-14-01' },
  { layer: 'Supporting', blueprint: 'Razorpay / Stripe', implementation: 'IPaymentGateway socket with a simulated adapter', status: 'Partial', backlog: 'BL-20-04, BL-17-01, BL-17-02' },
  { layer: 'Supporting', blueprint: 'Email / SMS / WhatsApp', implementation: 'INotificationChannel socket with a logging adapter; OTP shown on screen in development', status: 'Partial', backlog: 'BL-15-03, BL-15-04, BL-15-05, BL-15-06' },
  { layer: 'Cross-cutting', blueprint: 'Privacy & Safety', implementation: 'Not started (brick scaffold only)', status: 'To Do', backlog: 'JP7-01, JP7-02, JP7-03, BL-14-04' },
  { layer: 'Cross-cutting', blueprint: 'Notifications', implementation: 'Dispatcher and logging channel only', status: 'Partial', backlog: 'JP7-04, BL-15-03 to BL-15-08' },
  { layer: 'Cross-cutting', blueprint: 'Audit Log', implementation: 'Audit columns and soft delete on every entity; no audit viewer', status: 'Partial', backlog: 'BL-18-05' },
  { layer: 'Cross-cutting', blueprint: 'Tenant Isolation', implementation: 'Tenant query filters exist; PlatformTenantContext sees all tenants', status: 'Partial', backlog: 'JP7-06, BL-10-01' },
  { layer: 'Cross-cutting', blueprint: 'Subscription Feature Gates', implementation: 'IFeatureGate implemented by the Subscription brick', status: 'Done', backlog: 'JP7-07' },
];

export function readBacklog() {
  const epics = readJson(join(planFolder, 'sdlcEpics.json'));
  const phases = readJson(join(planFolder, 'journeyPhases.json'));
  const backlogFolder = join(planFolder, 'backlog');
  const backlog = readdirSync(backlogFolder).sort().flatMap((file) => readJson(join(backlogFolder, file)));
  const snapshotPath = join(import.meta.dirname, '..', 'snapshots', 'issues.json');
  const issues = existsSync(snapshotPath) ? readJson(snapshotPath) : [];
  const epicIssues = issues.filter((issue) => issue.type === 'Epic');

  return epics.map((epic) => {
    const epicIssue = epicIssues.find((issue) => issue.key === epic.existingKey || issue.summary.startsWith(`${epic.code}:`));
    const stories = backlog.filter((entry) => entry.epic === epic.code).flatMap((entry) => entry.stories);
    const jiraChildren = epicIssue ? issues.filter((issue) => issue.parent === epicIssue.key && issue.type !== 'Epic') : [];
    const journeyStories = phases.flatMap((phase) => phase.stories.filter((story) => story.epic === epic.code).map((story) => ({ ...story, phase: phase.number })));
    return { ...epic, key: epicIssue?.key ?? null, stories, jiraChildren, journeyStories };
  });
}

export function readPortals() {
  return readJson(join(planFolder, 'portalScreens.json'));
}

export function readPhases() {
  return readJson(join(planFolder, 'journeyPhases.json'));
}

export const slugify = (text) => text.toLowerCase().replace(/[^a-z0-9]+/g, '-').replace(/^-|-$/g, '');

export const isBacklogSummary = (summary) => /^BL-\d{2}-\d{2} - /.test(summary);

export const backlogSummary = (story) => `${story.id} - ${story.title}`;

export const taskText = (task) => (typeof task === 'string' ? task : task.title);

export const taskLine = (task) => (typeof task === 'string' ? task : `[${task.status === 'Done' ? 'x' : task.status === 'In Progress' ? '~' : ' '}] ${task.title}`);

export const listSubtasks = (story) => story.tasks.map((task, index) => ({ ...task, id: `${story.id}.${index + 1}` })).filter((task) => typeof task.title === 'string');

export function countStatuses(epic) {
  const existing = epic.jiraChildren.filter((issue) => !isBacklogSummary(issue.summary));
  const existingDone = existing.filter((issue) => issue.status === 'Done').length;
  const backlogDone = epic.stories.filter((story) => story.status === 'Done').length;
  return {
    existing: existing.length,
    existingDone,
    backlog: epic.stories.length,
    backlogDone,
    total: existing.length + epic.stories.length,
    done: existingDone + backlogDone,
  };
}

const describeContract = (contract) => `${contract.name} (${contract.file}): implemented by ${contract.implementedBy}; used by ${contract.usedBy}; change: ${contract.change}`;

export const layerHeadings = [
  ['ux', '1. UX'],
  ['ui', '2. UI'],
  ['frontend', '3. Frontend'],
  ['backend', '4. Backend'],
  ['database', '5. Database'],
  ['docker', '6. Docker image'],
  ['deployment', '7. Deployment'],
  ['publish', '8. Publish'],
  ['traffic', '9. Traffic controller'],
  ['resources', '10. Resource controller'],
];

export function listSpecificationSections(story) {
  const sections = [
    ...layerHeadings.map(([key, heading]) => [heading, story.layers?.[key] ?? []]),
    ['Business rules', (story.rules ?? []).map((rule) => `\`${rule.code}\`: ${rule.text}`)],
    ['Permissions and scope', story.permissions ?? []],
    ['Privacy and safety', story.privacy ?? []],
    ['Events', story.events ?? []],
    ['API error codes', story.errors ?? []],
    ['SharedKernel contracts', (story.contracts ?? []).map(describeContract)],
    ['Migrations', story.migrations ?? []],
    ['Unit tests', story.tests?.unit ?? []],
    ['API tests', story.tests?.api ?? []],
    ['Playwright end-to-end tests', story.tests?.e2e ?? []],
  ];
  return sections.filter(([, bullets]) => bullets.length > 0).map(([heading, bullets]) => ({ heading, bullets }));
}
