const escapePipe = '\u0000';

const escapeHtml = (text) => text.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;');

function renderInline(text) {
  return escapeHtml(text)
    .replace(/\[([^\]]+)\]\((https?:[^)]+)\)/g, '<a href="$2">$1</a>')
    .replace(/\[([^\]]+)\]\([^)]+\)/g, '$1')
    .replace(/\*\*([^*]+)\*\*/g, '<strong>$1</strong>')
    .replace(/`([^`]+)`/g, '<code>$1</code>')
    .replace(/^\[x\] /, '&#9989; ')
    .replace(/^\[ \] /, '&#11036; ')
    .replaceAll(escapePipe, '|');
}

function renderTable(lines) {
  const cells = (line) => line.replaceAll('\\|', escapePipe).replace(/^\||\|$/g, '').split('|').map((cell) => cell.trim());
  const [header, , ...rows] = lines;
  return [
    '<table><tbody>',
    `<tr>${cells(header).map((cell) => `<th>${renderInline(cell)}</th>`).join('')}</tr>`,
    ...rows.map((row) => `<tr>${cells(row).map((cell) => `<td>${renderInline(cell)}</td>`).join('')}</tr>`),
    '</tbody></table>',
  ].join('');
}

function renderCode(lines, language) {
  const languageParameter = language && language !== 'mermaid' ? `<ac:parameter ac:name="language">${language}</ac:parameter>` : '';
  const title = language === 'mermaid' ? '<ac:parameter ac:name="title">Mermaid diagram (paste into mermaid.live to view)</ac:parameter>' : '';
  return `<ac:structured-macro ac:name="code">${languageParameter}${title}<ac:plain-text-body><![CDATA[${lines.join('\n')}]]></ac:plain-text-body></ac:structured-macro>`;
}

function collect(lines, start, isPart) {
  const block = [];
  let index = start;
  while (index < lines.length && isPart(lines[index])) {
    block.push(lines[index]);
    index += 1;
  }
  return { block, next: index };
}

export function convertMarkdownToStorage(markdown) {
  const lines = markdown.replace(/\r\n/g, '\n').split('\n');
  const output = [];
  let index = 0;
  while (index < lines.length) {
    const line = lines[index];
    if (line.startsWith('```')) {
      const { block, next } = collect(lines, index + 1, (item) => !item.startsWith('```'));
      output.push(renderCode(block, line.slice(3).trim()));
      index = next + 1;
    } else if (line.startsWith('|')) {
      const { block, next } = collect(lines, index, (item) => item.startsWith('|'));
      output.push(renderTable(block));
      index = next;
    } else if (/^[-*] /.test(line)) {
      const { block, next } = collect(lines, index, (item) => /^[-*] /.test(item));
      output.push(`<ul>${block.map((item) => `<li>${renderInline(item.slice(2))}</li>`).join('')}</ul>`);
      index = next;
    } else if (/^\d+\. /.test(line)) {
      const { block, next } = collect(lines, index, (item) => /^\d+\. /.test(item));
      output.push(`<ol>${block.map((item) => `<li>${renderInline(item.replace(/^\d+\. /, ''))}</li>`).join('')}</ol>`);
      index = next;
    } else if (/^#{1,6} /.test(line)) {
      const level = Math.min(line.indexOf(' '), 6);
      output.push(`<h${level}>${renderInline(line.slice(level + 1))}</h${level}>`);
      index += 1;
    } else if (line.startsWith('> ')) {
      output.push(`<blockquote><p>${renderInline(line.slice(2))}</p></blockquote>`);
      index += 1;
    } else {
      if (line.trim()) output.push(`<p>${renderInline(line)}</p>`);
      index += 1;
    }
  }
  return output.join('\n');
}
