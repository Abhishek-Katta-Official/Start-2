const entities = { '&nbsp;': ' ', '&amp;': '&', '&lt;': '<', '&gt;': '>', '&quot;': '"', '&#39;': "'", '&rsquo;': "'", '&lsquo;': "'", '&rdquo;': '"', '&ldquo;': '"', '&ndash;': '-', '&mdash;': '-', '&rarr;': '->', '&hellip;': '...' };

const decodeEntities = (text) =>
  text
    .replace(/&[a-z#0-9]+;/gi, (entity) => entities[entity] ?? entity)
    .replace(/&#(\d+);/g, (_, code) => String.fromCharCode(Number(code)));

export function convertStorageToMarkdown(storage) {
  const codeBlocks = [];
  const withPlaceholders = storage.replace(
    /<ac:plain-text-body><!\[CDATA\[([\s\S]*?)\]\]><\/ac:plain-text-body>/g,
    (_, code) => {
      codeBlocks.push(code.trim());
      return `@@CODE${codeBlocks.length - 1}@@`;
    },
  );

  const withFlatTables = withPlaceholders.replace(/<table[\s\S]*?<\/table>/g, (table) =>
    table.replace(/<\/?p[^>]*>/g, ' ').replace(/\s*\n\s*/g, ' '),
  );

  return decodeEntities(
    withFlatTables
      .replace(/<ac:image[\s\S]*?<\/ac:image>/g, '[image]')
      .replace(/<ac:parameter[^>]*>[\s\S]*?<\/ac:parameter>/g, '')
      .replace(/<h([1-6])[^>]*>/g, (_, level) => `\n\n${'#'.repeat(Number(level))} `)
      .replace(/<\/h[1-6]>/g, '\n')
      .replace(/<li[^>]*>/g, '\n- ')
      .replace(/<tr[^>]*>/g, '\n|')
      .replace(/<\/t[hd]>/g, ' |')
      .replace(/<br\s*\/?>/g, '\n')
      .replace(/<\/p>/g, '\n')
      .replace(/<p[^>]*>/g, '\n')
      .replace(/<(strong|b)>/g, '**')
      .replace(/<\/(strong|b)>/g, '**')
      .replace(/<[^>]+>/g, ''),
  )
    .replace(/[ \t]+\n/g, '\n')
    .replace(/\n{3,}/g, '\n\n')
    .replace(/@@CODE(\d+)@@/g, (_, index) => `\n\`\`\`\n${codeBlocks[Number(index)]}\n\`\`\`\n`)
    .trim();
}
