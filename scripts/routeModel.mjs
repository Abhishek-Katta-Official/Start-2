import { readFileSync, readdirSync, writeFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { dirname, join } from 'node:path';

const root = join(dirname(fileURLToPath(import.meta.url)), '..');
const rules = JSON.parse(readFileSync(join(root, '.claude', 'model-routing.json'), 'utf8'));

const tierIndex = (model) => rules.tiers.indexOf(model);
const effortIndex = (effort) => rules.efforts.indexOf(effort);
const clampEffort = (index) => Math.min(index, effortIndex(rules.maxAutomaticEffort));

function findDefault(agent) {
  if (!agent) return rules.fallback;
  if (rules.agentDefaults[agent]) return rules.agentDefaults[agent];
  const pattern = Object.keys(rules.agentDefaults).find((key) => key.startsWith('*') && agent.endsWith(key.slice(1)));
  return pattern ? rules.agentDefaults[pattern] : rules.fallback;
}

function detectSignals(text) {
  const lower = text.toLowerCase();
  const hits = rules.signals.map((signal) => ({ signal, matched: signal.keywords.filter((word) => lower.includes(word)) }));
  const present = hits.filter((hit) => hit.matched.length > 0);
  const names = present.map((hit) => hit.signal.name);
  return present.filter((hit) => !(hit.signal.onlyWithout ?? []).some((other) => names.includes(other)));
}

function countBricks(text) {
  const lower = text.toLowerCase();
  return rules.complexity.brickNames.filter((name) => lower.includes(name)).length;
}

export function routeModel({ text = '', agent = null, attempt = 1 } = {}) {
  const base = findDefault(agent);
  let model = tierIndex(base.model);
  let effort = effortIndex(base.effort);
  const reasons = [`start from ${agent ? `${agent} default` : 'fallback'}: ${base.model} / ${base.effort}`];
  const signals = detectSignals(text);
  for (const { signal, matched } of signals) {
    const before = `${rules.tiers[model]}/${rules.efforts[effort]}`;
    if (signal.minModel) model = Math.max(model, tierIndex(signal.minModel));
    if (signal.minEffort) effort = Math.max(effort, effortIndex(signal.minEffort));
    if (signal.maxModel) model = Math.min(model, tierIndex(signal.maxModel));
    if (signal.maxEffort) effort = Math.min(effort, effortIndex(signal.maxEffort));
    reasons.push(`${signal.name} (${matched.slice(0, 4).join(', ')}): ${before} -> ${rules.tiers[model]}/${rules.efforts[effort]}`);
  }
  const bricks = countBricks(text);
  if (bricks >= rules.complexity.manyBricksThreshold) { effort += 1; reasons.push(`touches ${bricks} bricks: effort +1`); }
  if (text.length > rules.complexity.longTaskCharacters) { effort += 1; reasons.push(`long task (${text.length} chars): effort +1`); }
  const escalation = rules.escalation;
  const isHighRisk = signals.some(({ signal }) => signal.name === escalation.topTierRequiresSignal);
  const topTier = attempt >= escalation.allowTopTierFromAttempt && isHighRisk ? rules.tiers.length - 1 : rules.tiers.length - 2;
  if (attempt >= escalation.raiseModelFromAttempt) { model = Math.min(Math.max(model, model + attempt - escalation.raiseModelFromAttempt + 1), topTier); reasons.push(`attempt ${attempt}: model raised, ceiling ${rules.tiers[topTier]}`); }
  if (attempt >= escalation.raiseEffortFromAttempt) { effort += 1; reasons.push(`attempt ${attempt}: effort +1`); }
  return { model: rules.tiers[Math.max(0, model)], effort: rules.efforts[clampEffort(Math.max(0, effort))], reasons };
}

function syncAgents() {
  const folder = join(root, '.claude', 'agents');
  const changed = [];
  for (const file of readdirSync(folder).filter((name) => name.endsWith('.md'))) {
    const path = join(folder, file);
    const content = readFileSync(path, 'utf8');
    const name = (content.match(/^name:\s*(.+)$/m) ?? [])[1]?.trim();
    const { model, effort } = findDefault(name);
    const cleaned = content.replace(/^(model|effort):.*\r?\n/gm, '');
    const updated = cleaned.replace(/^(description:.*\r?\n)/m, `$1model: ${model}\neffort: ${effort}\n`);
    if (updated !== content) { writeFileSync(path, updated); changed.push(`${name}: ${model} / ${effort}`); }
  }
  return changed;
}

function readArguments(argv) {
  const options = { agent: null, attempt: 1, json: false, sync: false, words: [] };
  for (let index = 0; index < argv.length; index += 1) {
    const value = argv[index];
    if (value === '--agent') options.agent = argv[++index];
    else if (value === '--attempt') options.attempt = Number(argv[++index]);
    else if (value === '--json') options.json = true;
    else if (value === '--sync-agents') options.sync = true;
    else options.words.push(value);
  }
  return options;
}

if (process.argv[1] && fileURLToPath(import.meta.url) === process.argv[1]) {
  const options = readArguments(process.argv.slice(2));
  if (options.sync) {
    const changed = syncAgents();
    console.log(changed.length ? changed.join('\n') : 'Agent files already match the routing defaults.');
  } else {
    const route = routeModel({ text: options.words.join(' '), agent: options.agent, attempt: options.attempt });
    console.log(options.json ? JSON.stringify(route, null, 2) : `${route.model} / ${route.effort}\n  ${route.reasons.join('\n  ')}`);
  }
}
