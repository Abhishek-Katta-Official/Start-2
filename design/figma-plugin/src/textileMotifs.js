const TEXTILE_SVG_NAMESPACE = 'http://www.w3.org/2000/svg';

function hasTextile() {
  return Boolean(THEME && THEME.textile && TOKENS.textile);
}

function thread(key) {
  const isDark = THEME && THEME.mode === 'dark' && TOKENS.modes && TOKENS.modes.dark;
  return isDark ? TOKENS.modes.dark.textileThreads[key] : TOKENS.textile.threads[key];
}

function svgDocument(width, height, shapes) {
  return `<svg xmlns="${TEXTILE_SVG_NAMESPACE}" width="${width}" height="${height}" viewBox="0 0 ${width} ${height}">${shapes.join('')}</svg>`;
}

function ikatBorderSvg(width, height) {
  const step = height * 2;
  const middle = height / 2;
  const inner = height * 0.24;
  const shapes = [];
  for (let index = 0; index * step < width; index += 1) {
    const left = index * step;
    const centre = left + step / 2;
    shapes.push(`<path d="M${left} ${middle} L${centre} 0 L${left + step} ${middle} L${centre} ${height} Z" fill="${index % 2 ? thread('indigo') : thread('rosewood')}"/>`);
    shapes.push(`<path d="M${centre} ${middle - inner} L${centre + inner} ${middle} L${centre} ${middle + inner} L${centre - inner} ${middle} Z" fill="${thread('ivory')}"/>`);
    shapes.push(`<rect x="${left + step - 1.5}" y="${middle - 0.5}" width="3" height="1" fill="${thread('marigold')}"/>`);
  }
  return svgDocument(width, height, shapes);
}

function kanthaStitchSvg(width) {
  const shapes = [];
  for (let left = 0; left < width; left += 7) {
    shapes.push(`<path d="M${left} 2 h4" stroke="${thread('rosewood')}" stroke-width="1.2" stroke-linecap="round"/>`);
    shapes.push(`<path d="M${left + 3.5} 6 h4" stroke="${thread('marigold')}" stroke-width="1.2" stroke-linecap="round"/>`);
  }
  return svgDocument(width, 8, shapes);
}

function buttaSvg(size) {
  return `<svg xmlns="${TEXTILE_SVG_NAMESPACE}" width="${size}" height="${size}" viewBox="0 0 24 24">`
    + `<path d="M14.5 3C9 3 5 7.2 5 12.6 5 17.8 8.9 21 13 21c3.6 0 6-2.6 6-5.8 0-2.7-2-4.7-4.5-4.7-1.9 0-3.4 1.4-3.4 3.2 0 .9.3 1.6.9 2.1-2.2-.6-3.9-2.8-3.9-5.6C8.1 6.6 10.6 4 14.5 3z" fill="${thread('rosewood')}"/>`
    + `<circle cx="14.6" cy="14.7" r="1.6" fill="${thread('marigold')}"/>`
    + `<circle cx="17.4" cy="4.6" r="0.9" fill="${thread('indigo')}"/>`
    + `<circle cx="19.3" cy="6.8" r="0.9" fill="${thread('indigo')}"/>`
    + `<circle cx="20" cy="9.4" r="0.9" fill="${thread('indigo')}"/>`
    + '</svg>';
}

function jaaliLatticeSvg(size, colorKey) {
  const shapes = [];
  for (let offset = -size; offset <= size; offset += 12) {
    shapes.push(`<path d="M${offset} 0 L${offset + size} ${size}" stroke="${thread(colorKey)}" stroke-width="1"/>`);
    shapes.push(`<path d="M${offset + size} 0 L${offset} ${size}" stroke="${thread(colorKey)}" stroke-width="1"/>`);
  }
  for (let row = 0; row <= size; row += 12) {
    for (let column = 6; column <= size; column += 12) {
      shapes.push(`<circle cx="${column}" cy="${row}" r="1.6" fill="${thread(colorKey)}"/>`);
    }
  }
  return svgDocument(size, size, shapes);
}

function zariEdgeSvg(width) {
  const shapes = [`<path d="M0 1 H${width}" stroke="${thread('marigold')}" stroke-width="1"/>`];
  for (let left = 0; left + 8 <= width; left += 8) {
    shapes.push(`<path d="M${left} 1 a4 4 0 0 0 8 0" stroke="${thread('marigold')}" stroke-width="1" fill="none"/>`);
    shapes.push(`<circle cx="${left + 4}" cy="5.6" r="0.8" fill="${thread('rosewood')}"/>`);
  }
  return svgDocument(width, 7, shapes);
}

function isAutoLayoutFrame(node) {
  return 'layoutMode' in node && node.layoutMode !== 'NONE';
}

function placeTextile(parent, svg, name, placement) {
  const node = figma.createNodeFromSvg(svg);
  node.name = `Textile · ${name}`;
  node.clipsContent = true;
  if (placement && placement.index !== undefined) parent.insertChild(placement.index, node);
  else parent.appendChild(node);
  if (placement && placement.opacity !== undefined) node.opacity = placement.opacity;
  if (placement && placement.isAbsolute && isAutoLayoutFrame(parent)) node.layoutPositioning = 'ABSOLUTE';
  if (placement && placement.isAbsolute) {
    node.x = placement.x;
    node.y = placement.y;
    node.constraints = { horizontal: placement.x > 0 ? 'MAX' : 'MIN', vertical: 'MIN' };
  }
  return node;
}

async function textileOverline(content, colorKey) {
  const label = await text(content, 'overline', colorKey || 'gold');
  if (!hasTextile()) return label;
  const row = autoLayout('Overline', 'HORIZONTAL', { gap: 6, align: 'CENTER' });
  placeTextile(row, buttaSvg(14), 'Butta');
  row.appendChild(label);
  return row;
}

function addKanthaRule(parent, width, index) {
  if (!hasTextile()) return null;
  return placeTextile(parent, kanthaStitchSvg(Math.round(width)), 'Kantha stitch', { index });
}

function addIkatBand(parent, width, height, placement) {
  if (!hasTextile()) return null;
  return placeTextile(parent, ikatBorderSvg(Math.round(width), height), 'Ikat border', placement);
}

function addZariEdge(parent, width, index) {
  if (!hasTextile()) return null;
  return placeTextile(parent, zariEdgeSvg(Math.round(width)), 'Zari edge', { index });
}

function addJaaliCorner(parent, size, colorKey, opacity) {
  if (!hasTextile()) return null;
  return placeTextile(parent, jaaliLatticeSvg(size, colorKey), 'Jaali lattice', { isAbsolute: true, x: parent.width - size, y: 0, opacity });
}

function textileSampleSvg(key) {
  const samples = {
    ikatBorder: () => ikatBorderSvg(320, 12),
    kanthaStitch: () => kanthaStitchSvg(320),
    butta: () => buttaSvg(48),
    jaaliLattice: () => jaaliLatticeSvg(120, 'indigo'),
    zariEdge: () => zariEdgeSvg(320),
  };
  return samples[key]();
}

async function buildTextileBoard() {
  const board = autoLayout('Textile accents', 'VERTICAL', { gap: T.spacing.lg, padding: T.spacing.lg, radius: T.radius.md });
  board.resize(1180, 10);
  board.counterAxisSizingMode = 'FIXED';
  board.primaryAxisSizingMode = 'AUTO';
  await fill(board, 'surface');
  board.appendChild(await text('Textile accents · small areas only', 'headline', 'primaryDark'));
  const concept = await text(TOKENS.textile.concept, 'body', 'mutedText');
  append(board, concept, 'FILL');
  concept.textAutoResize = 'HEIGHT';
  for (const [key, motif] of Object.entries(TOKENS.textile.motifs)) {
    const row = autoLayout(motif.name, 'HORIZONTAL', { gap: T.spacing.lg, align: 'CENTER' });
    const sample = autoLayout('Sample', 'HORIZONTAL', { padding: T.spacing.sm, radius: T.radius.sm, align: 'CENTER' });
    await fill(sample, 'background');
    placeTextile(sample, textileSampleSvg(key), motif.name);
    row.appendChild(sample);
    const copy = autoLayout('Copy', 'VERTICAL', { gap: T.spacing.xxs });
    copy.appendChild(await text(motif.name, 'bodyStrong', 'text'));
    copy.appendChild(await text(`${motif.origin} · ${motif.use}`, 'caption', 'mutedText'));
    row.appendChild(copy);
    board.appendChild(row);
  }
  return board;
}
