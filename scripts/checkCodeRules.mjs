import { readdirSync, readFileSync, statSync } from 'node:fs';
import { join, relative } from 'node:path';

const repositoryRoot = join(import.meta.dirname, '..');
const maximumStatements = 6;
const roots = ['src', 'tests', 'apps', 'packages'];
const excludedFolders = new Set(['bin', 'obj', 'node_modules', '.expo', 'Migrations', 'dist', 'assets']);
const excludedFiles = [/packages[\\/]config[\\/]src[\\/]/];
const controlKeywords = /^(if|else|for|foreach|while|switch|try|catch|finally|do)\b/;
const memberStart = {
  cs: /^\s*(public|private|protected|internal)\b[^=;]*\(/,
  ts: /^\s*(export\s+)?(default\s+)?(async\s+)?(function\s+\w+|const\s+\w+\s*=\s*(async\s*)?\()/,
};

function listFiles(folder, files = []) {
  for (const name of readdirSync(folder)) {
    const path = join(folder, name);
    if (statSync(path).isDirectory()) {
      if (!excludedFolders.has(name)) listFiles(path, files);
    } else if (/\.(cs|ts|tsx)$/.test(name) && !name.endsWith('.d.ts')) {
      files.push(path);
    }
  }
  return files;
}

function stripLiterals(line) {
  return line
    .replace(/\/\/.*$/, '')
    .replace(/@?\$?"(?:\\.|[^"\\])*"/g, '""')
    .replace(/'(?:\\.|[^'\\])*'/g, "''")
    .replace(/`(?:\\.|[^`\\])*`/g, '``');
}

function measureMember(lines, startIndex) {
  let braceDepth = 0;
  let parenDepth = 0;
  let statements = 0;
  let opened = false;
  let isExpressionBody = false;

  for (let index = startIndex; index < lines.length; index += 1) {
    const line = stripLiterals(lines[index]);
    const trimmed = line.trim();
    if (index > startIndex && opened && braceDepth === 1 && parenDepth === 0 && controlKeywords.test(trimmed)) statements += 1;
    for (const character of line) {
      if (character === '(' || character === '[') parenDepth += 1;
      else if (character === ')' || character === ']') parenDepth -= 1;
      else if (character === '{') {
        if (!opened && parenDepth === 0 && !isExpressionBody) opened = true;
        braceDepth += 1;
      } else if (character === '}') {
        braceDepth -= 1;
        if (opened && braceDepth === 0) return { statements, endIndex: index };
      } else if (character === ';' && parenDepth === 0) {
        if (!opened && braceDepth === 0) return { statements: Math.max(1, statements), endIndex: index };
        if (opened && braceDepth >= 1) statements += 1;
      }
    }
    if (!opened && /=>\s*$|=>\s*[^{]/.test(trimmed) && parenDepth === 0) isExpressionBody = true;
  }
  return { statements, endIndex: lines.length - 1 };
}

const violations = [];
for (const root of roots) {
  for (const file of listFiles(join(repositoryRoot, root))) {
    if (excludedFiles.some((pattern) => pattern.test(file))) continue;
    const kind = file.endsWith('.cs') ? 'cs' : 'ts';
    const lines = readFileSync(file, 'utf8').split(/\r?\n/);
    for (let index = 0; index < lines.length; index += 1) {
      if (!memberStart[kind].test(lines[index]) || /\b(class|interface|record|enum|struct)\b/.test(lines[index])) continue;
      const { statements, endIndex } = measureMember(lines, index);
      if (statements > maximumStatements) {
        violations.push({ file: relative(repositoryRoot, file), line: index + 1, statements, name: lines[index].trim().slice(0, 90) });
      }
      index = Math.max(index, kind === 'cs' ? index : endIndex);
    }
  }
}

violations.sort((left, right) => right.statements - left.statements);
for (const violation of violations) {
  console.log(`${String(violation.statements).padStart(3)}  ${violation.file}:${violation.line}  ${violation.name}`);
}
console.log(`\n${violations.length} methods or functions exceed ${maximumStatements} statements.`);
process.exitCode = violations.length > 0 ? 1 : 0;
