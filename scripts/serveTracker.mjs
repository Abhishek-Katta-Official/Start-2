import { createServer } from 'node:http';
import { readFileSync, existsSync } from 'node:fs';
import { execFileSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';
import { dirname, join } from 'node:path';

const root = join(dirname(fileURLToPath(import.meta.url)), '..');
const port = Number(process.env.TRACKER_PORT ?? 4300);

function git(...args) {
  try {
    return execFileSync('git', args, { cwd: root, encoding: 'utf8', stdio: ['ignore', 'pipe', 'ignore'] }).trim();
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

function readLive() {
  const status = readStatus();
  const base = status.cycle.baseCommit;
  const branches = status.agents.filter((agent) => agent.branch).map((agent) => ({ agent: agent.name, ...describeBranch(agent.branch, base) }));
  const recent = git('log', '-25', '--format=%h%x09%cI%x09%s', status.cycle.baseBranch).split('\n').filter(Boolean).map((line) => { const [hash, on, subject] = line.split('\t'); return { hash, on, subject }; });
  return { readOn: new Date().toISOString(), head: git('rev-parse', '--short', status.cycle.baseBranch), recent, branches, ownerRequests: readOwnerRequests(status.ownerRequestsFile) };
}

function send(response, code, type, body) {
  response.writeHead(code, { 'Content-Type': type, 'Cache-Control': 'no-store' });
  response.end(body);
}

createServer((request, response) => {
  const path = new URL(request.url, 'http://localhost').pathname;
  try {
    if (path === '/' || path === '/index.html') return send(response, 200, 'text/html; charset=utf-8', readFileSync(join(root, 'tracker', 'index.html')));
    if (path === '/status.json') return send(response, 200, 'application/json', JSON.stringify(readStatus()));
    if (path === '/live.json') return send(response, 200, 'application/json', JSON.stringify(readLive()));
    return send(response, 404, 'text/plain', 'Not found');
  } catch (error) {
    return send(response, 500, 'application/json', JSON.stringify({ error: String(error.message ?? error) }));
  }
}).listen(port, '127.0.0.1', () => console.log(`Delivery tracker: http://localhost:${port}`));
