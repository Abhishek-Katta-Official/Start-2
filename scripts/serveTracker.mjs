import { createServer } from 'node:http';
import { readFileSync, existsSync, statSync, watch } from 'node:fs';
import { createHash } from 'node:crypto';
import { execFileSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';
import { dirname, join } from 'node:path';

const root = join(dirname(fileURLToPath(import.meta.url)), '..');
const port = Number(process.env.TRACKER_PORT ?? 4300);

function git(...args) {
  return gitIn(root, ...args);
}

function gitIn(cwd, ...args) {
  try {
    return execFileSync('git', args, { cwd, encoding: 'utf8', stdio: ['ignore', 'pipe', 'ignore'] }).trim();
  } catch {
    return '';
  }
}

function readStatus() {
  return JSON.parse(readFileSync(join(root, 'tracker', 'status.json'), 'utf8'));
}

function parseShortstat(text) {
  const pick = (pattern) => Number((text.match(pattern) ?? [0, 0])[1]);
  return { files: pick(/(\d+) files? changed/), insertions: pick(/(\d+) insertions?/), deletions: pick(/(\d+) deletions?/) };
}

function listWorktrees() {
  const blocks = git('worktree', 'list', '--porcelain').split(/\r?\n\r?\n/);
  return Object.fromEntries(blocks.map((block) => [(block.match(/^branch refs\/heads\/(.+)$/m) ?? [])[1], (block.match(/^worktree (.+)$/m) ?? [])[1]]).filter(([branch, path]) => branch && path));
}

function describeWorkingCopy(path) {
  if (!path || !existsSync(path)) return { uncommitted: 0, lastChangeOn: null };
  const files = gitIn(path, 'status', '--porcelain', '--untracked-files=all').split(/\r?\n/).filter(Boolean).map((line) => line.slice(3).replace(/^"|"$/g, ''));
  const times = files.map((file) => { try { return statSync(join(path, file)).mtimeMs; } catch { return 0; } });
  const latest = Math.max(0, ...times);
  return { uncommitted: files.length, lastChangeOn: latest ? new Date(latest).toISOString() : null };
}

function describeBranch(branch, base) {
  const exists = git('rev-parse', '--verify', '--quiet', branch) !== '';
  if (!exists) return { branch, exists: false, ahead: 0, files: 0, insertions: 0, deletions: 0, commits: [] };
  const log = git('log', '--format=%h%x09%cI%x09%s', `${base}..${branch}`);
  const commits = log ? log.split('\n').map((line) => { const [hash, on, subject] = line.split('\t'); return { hash, on, subject }; }) : [];
  return { branch, exists: true, ahead: commits.length, ...parseShortstat(git('diff', '--shortstat', `${base}...${branch}`)), commits };
}

function readOwnerRequests(file) {
  const path = join(root, file);
  if (!existsSync(path)) return { total: 0, open: 0, items: [] };
  const rows = readFileSync(path, 'utf8').split('\n').filter((line) => /^\|\s*R-\d+/.test(line));
  const items = rows.map((line) => { const cells = line.split('|').map((cell) => cell.trim()); return { id: cells[1], need: cells[2], status: cells[cells.length - 2] }; });
  return { total: items.length, open: items.filter((item) => !/provided|done|closed/i.test(item.status)).length, items };
}

function readAgentDefaults(names) {
  const read = (name) => {
    const path = join(root, '.claude', 'agents', `${name}.md`);
    if (!existsSync(path)) return null;
    const text = readFileSync(path, 'utf8');
    const pick = (field) => (text.match(new RegExp(`^${field}:\\s*(.+)$`, 'm')) ?? [])[1]?.trim() ?? null;
    return { model: pick('model'), effort: pick('effort') };
  };
  return Object.fromEntries(names.map((name) => [name, read(name)]));
}

function readLive() {
  const status = readStatus();
  const base = status.cycle.baseCommit;
  const worktrees = listWorktrees();
  const branches = status.agents.filter((agent) => agent.branch).map((agent) => ({ agent: agent.name, ...describeBranch(agent.branch, base), ...describeWorkingCopy(worktrees[agent.branch]) }));
  const recent = git('log', '-25', '--format=%h%x09%cI%x09%s', status.cycle.baseBranch).split('\n').filter(Boolean).map((line) => { const [hash, on, subject] = line.split('\t'); return { hash, on, subject }; });
  return { agentDefaults: readAgentDefaults(status.agents.map((agent) => agent.name)), readOn: new Date().toISOString(), head: git('rev-parse', '--short', status.cycle.baseBranch), recent, branches, ownerRequests: readOwnerRequests(status.ownerRequestsFile) };
}

function send(response, code, type, body) {
  response.writeHead(code, { 'Content-Type': type, 'Cache-Control': 'no-store' });
  response.end(body);
}

const listeners = new Set();
let lastPayload = '';

function readSnapshot() {
  return JSON.stringify({ status: readStatus(), live: readLive() });
}

function broadcast(force = false) {
  try {
    const payload = readSnapshot();
    const digest = createHash('sha1').update(payload.replace(/"readOn":"[^"]*"/, '')).digest('hex');
    if (!force && digest === lastPayload) return;
    lastPayload = digest;
    for (const response of listeners) response.write(`data: ${payload}\n\n`);
  } catch (error) {
    for (const response of listeners) response.write(`event: problem\ndata: ${JSON.stringify(String(error.message ?? error))}\n\n`);
  }
}

function openStream(request, response) {
  response.writeHead(200, { 'Content-Type': 'text/event-stream', 'Cache-Control': 'no-store', Connection: 'keep-alive' });
  response.write(`retry: 2000\ndata: ${readSnapshot()}\n\n`);
  listeners.add(response);
  request.on('close', () => listeners.delete(response));
}

watch(join(root, 'tracker'), { persistent: true }, (event, file) => setTimeout(() => (file === 'index.html' ? listeners.forEach((response) => response.write('event: reload\ndata: {}\n\n')) : broadcast()), 150));
setInterval(() => { if (listeners.size) broadcast(); }, 3000);
setInterval(() => { for (const response of listeners) response.write(': keep-alive\n\n'); }, 20000);

createServer((request, response) => {
  const path = new URL(request.url, 'http://localhost').pathname;
  try {
    if (path === '/events') return openStream(request, response);
    if (path === '/' || path === '/index.html') return send(response, 200, 'text/html; charset=utf-8', readFileSync(join(root, 'tracker', 'index.html')));
    if (path === '/status.json') return send(response, 200, 'application/json', JSON.stringify(readStatus()));
    if (path === '/live.json') return send(response, 200, 'application/json', JSON.stringify(readLive()));
    return send(response, 404, 'text/plain', 'Not found');
  } catch (error) {
    return send(response, 500, 'application/json', JSON.stringify({ error: String(error.message ?? error) }));
  }
}).listen(port, '127.0.0.1', () => console.log(`Delivery tracker: http://localhost:${port}`));
