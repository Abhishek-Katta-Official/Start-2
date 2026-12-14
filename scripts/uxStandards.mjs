import { existsSync, mkdirSync, readdirSync, readFileSync, statSync, writeFileSync } from 'node:fs';
import { join, relative } from 'node:path';

const root = join(import.meta.dirname, '..');
const standards = JSON.parse(readFileSync(join(root, 'design', 'ux', 'uxStandards.json'), 'utf8'));
const outputFolder = join(root, 'docs', 'ux');
const mode = process.argv[2] ?? 'check';

function listRouteFiles(folder, base = folder) {
  return readdirSync(folder).flatMap((name) => {
    const path = join(folder, name);
    if (statSync(path).isDirectory()) return listRouteFiles(path, base);
    return name.endsWith('.tsx') && name !== '_layout.tsx' ? [relative(base, path).replaceAll('\\', '/')] : [];
  });
}

function strictestBudget(device) {
  return Object.values(standards.experiences).reduce(
    (budget, experience) => ({ min: Math.max(budget.min, experience.budget[device].min), max: Math.min(budget.max, experience.budget[device].max) }),
    { min: 0, max: Infinity },
  );
}

function checkPortal(portal, problems) {
  const appFolder = join(root, portal.app, 'src', 'app');
  const routeFiles = listRouteFiles(appFolder);
  const documented = new Set(portal.pages.map((page) => page.file));
  routeFiles.filter((file) => !documented.has(file)).forEach((file) => problems.push(`${portal.name}: page ${file} has no UX entry in design/ux/uxStandards.json`));
  portal.pages.filter((page) => !page.planned && !routeFiles.includes(page.file)).forEach((page) => problems.push(`${portal.name}: UX entry ${page.file} has no screen`));
  portal.pages.filter((page) => page.planned && routeFiles.includes(page.file)).forEach((page) => problems.push(`${portal.name}: UX entry ${page.file} is built; remove "planned" (${page.planned})`));
  const laptop = strictestBudget('laptop');
  portal.pages.forEach((page) => {
    if (!page.primary) problems.push(`${portal.name} ${page.route}: no primary action (UX-01)`);
    if (!page.mustShow?.length) problems.push(`${portal.name} ${page.route}: no must-show content (UX-06)`);
    if (page.visible.length < laptop.min || page.visible.length > laptop.max) {
      problems.push(`${portal.name} ${page.route}: ${page.visible.length} visible options, allowed ${laptop.min}-${laptop.max} in every experience (UX-02)`);
    }
  });
}

function describeDeviceSplit(page, budget) {
  const shown = page.visible.slice(0, budget.max);
  const moved = page.visible.slice(budget.max).concat(page.overflow);
  return `${shown.join(', ')}${moved.length ? ` · More: ${moved.join(', ')}` : ''}`;
}

function renderPage(page) {
  const premium = standards.experiences.premium.budget;
  return [
    `### ${page.title} \`${page.route}\`${page.planned ? ' (planned)' : ''}`,
    '',
    ...(page.planned ? [`- **Planned in:** ${page.planned}`] : []),
    `- **Audience:** ${page.audience}`,
    `- **Purpose:** ${page.purpose}`,
    `- **Must show:** ${page.mustShow.join('; ')}`,
    `- **Primary action:** ${page.primary}`,
    `- **Visible options (${page.visible.length}):** ${page.visible.join(', ')}`,
    `- **In popup / dropdown / sheet:** ${page.overflow.length ? page.overflow.join(', ') : 'None'}`,
    `- **Premium on mobile (max ${premium.mobile.max}):** ${describeDeviceSplit(page, premium.mobile)}`,
    `- **States:** ${Object.entries(Object.assign({}, standards.defaultStates, page.states)).map(([key, value]) => `${key}: ${value}`).join('; ')}`,
    '',
  ].join('\n');
}

function renderStandards() {
  const experienceRows = Object.entries(standards.experiences).map(([key, experience]) =>
    `| ${key} | ${experience.structure} | ${['laptop', 'tablet', 'mobile'].map((device) => `${experience.budget[device].min}-${experience.budget[device].max}`).join(' / ')} | ${experience.navigation} | ${experience.overflow} |`);
  return [
    '# UX standards',
    '',
    `Generated from \`design/ux/uxStandards.json\` (version ${standards.version}) by \`npm run ux:standards\`. Edit the JSON, not this file. \`npm run check:ux\` fails when a screen has no entry, an entry has no screen (unless it is marked planned with its story ids) or a page breaks a budget.`,
    '',
    '## Rules',
    '',
    ...standards.rules.map((rule) => `- **${rule.id} ${rule.title}.** ${rule.rule}`),
    '',
    '## Experiences and action budgets',
    '',
    'Visible clickable options in the content area, navigation excluded (laptop / tablet / mobile).',
    '',
    '| Experience | Structure | Budget | Navigation | Overflow |',
    '|------------|-----------|--------|------------|----------|',
    ...experienceRows,
    '',
    '## Pages',
    '',
    ...standards.portals.map((portal) => `- [${portal.name}](${portal.key}.md): ${portal.pages.length} pages, for ${portal.users.toLowerCase()}`),
    '',
  ].join('\n');
}

function renderPortal(portal) {
  return [`# ${portal.name}: page UX`, '', `Users: ${portal.users}. Generated from \`design/ux/uxStandards.json\`; see [UX standards](UX-STANDARDS.md).`, '', ...portal.pages.map(renderPage)].join('\n');
}

function build() {
  mkdirSync(outputFolder, { recursive: true });
  writeFileSync(join(outputFolder, 'UX-STANDARDS.md'), renderStandards());
  standards.portals.forEach((portal) => writeFileSync(join(outputFolder, `${portal.key}.md`), renderPortal(portal)));
  console.log(`Wrote docs/ux: standards and ${standards.portals.length} portal page lists`);
}

function check() {
  const problems = [];
  standards.portals.forEach((portal) => checkPortal(portal, problems));
  const generated = join(outputFolder, 'UX-STANDARDS.md');
  if (!existsSync(generated) || readFileSync(generated, 'utf8').replaceAll('\r\n', '\n') !== renderStandards()) problems.push('docs/ux is out of date: run npm run ux:standards');
  problems.forEach((problem) => console.error(problem));
  console.log(`UX check: ${problems.length} problem(s) across ${standards.portals.reduce((count, portal) => count + portal.pages.length, 0)} pages`);
  process.exitCode = problems.length ? 1 : 0;
}

if (mode === 'build') build();
else check();
