const HOVER_IMAGE_HASHES = {};

function hoverPatternKey(variantName) {
  if (!THEME || !THEME.textile || !TOKENS.buttonHover) return null;
  const hover = TOKENS.buttonHover;
  return variantName === 'Gold' ? hover.celebration : hover.signature[THEME.structure || 'public'];
}

function hoverImageHash(patternKey) {
  if (!HOVER_IMAGE_HASHES[patternKey]) HOVER_IMAGE_HASHES[patternKey] = figma.createImage(figma.base64Decode(TEXTILE_HOVER_IMAGES[patternKey])).hash;
  return HOVER_IMAGE_HASHES[patternKey];
}

function hoverOverlay() {
  return TOKENS.buttonHover.overlay[THEME.mode === 'dark' ? 'dark' : 'light'];
}

function hoverFills(patternKey) {
  const overlay = hoverOverlay();
  return [
    { type: 'IMAGE', imageHash: hoverImageHash(patternKey), scaleMode: 'FILL' },
    solidPaint(overlay.color, overlay.opacity),
  ];
}

async function paintHoverLabel(node) {
  const label = node.findOne((child) => child.type === 'TEXT' && child.name === 'Label');
  if (!label) return;
  await label.setFillStyleIdAsync('');
  label.fills = [solidPaint(hoverOverlay().text)];
}

async function createHoverVariant(base, variantName) {
  base.name = `Variant=${variantName}, State=Default`;
  const hover = base.clone();
  hover.name = `Variant=${variantName}, State=Hover`;
  await hover.setFillStyleIdAsync('');
  hover.fills = hoverFills(hoverPatternKey(variantName));
  await paintHoverLabel(hover);
  return hover;
}

async function wireButtonHover(set) {
  for (const base of set.children.filter((child) => child.name.indexOf('State=Default') >= 0)) {
    const hover = set.children.find((child) => child.name === base.name.replace('State=Default', 'State=Hover'));
    if (!hover) continue;
    await base.setReactionsAsync([{
      trigger: { type: 'ON_HOVER' },
      actions: [{ type: 'NODE', destinationId: hover.id, navigation: 'CHANGE_TO', transition: { type: 'DISSOLVE', easing: { type: 'EASE_OUT' }, duration: TOKENS.buttonHover.motion.durationMs / 1000 } }],
    }]);
  }
}

async function buildHoverSample(patternKey) {
  const pattern = TOKENS.buttonHover.patterns[patternKey];
  const sample = autoLayout(pattern.name, 'HORIZONTAL', { paddingX: T.spacing.lg, paddingY: 18, radius: 12, align: 'CENTER' });
  sample.resize(268, 62);
  sample.primaryAxisSizingMode = 'FIXED';
  sample.counterAxisSizingMode = 'FIXED';
  sample.primaryAxisAlignItems = 'CENTER';
  sample.fills = hoverFills(patternKey);
  const label = await text(pattern.sampleLabel, 'bodyStrong', 'text');
  label.name = 'Label';
  sample.appendChild(label);
  await paintHoverLabel(sample);
  return sample;
}

async function buildHoverBoard() {
  const board = autoLayout('Button hover backgrounds', 'VERTICAL', { gap: T.spacing.md, padding: T.spacing.lg, radius: T.radius.md });
  board.resize(1180, 10);
  board.counterAxisSizingMode = 'FIXED';
  board.primaryAxisSizingMode = 'AUTO';
  await fill(board, 'surface');
  board.appendChild(await text(`Button hover backgrounds · ${THEME.mode === 'dark' ? 'dark' : 'light'} mode`, 'headline', 'primaryDark'));
  for (const [patternKey, pattern] of Object.entries(TOKENS.buttonHover.patterns)) {
    const row = autoLayout(pattern.name, 'HORIZONTAL', { gap: T.spacing.lg, align: 'CENTER' });
    row.appendChild(await buildHoverSample(patternKey));
    row.appendChild(await text(`${pattern.name} · ${pattern.fabric} · ${pattern.use}`, 'caption', 'mutedText'));
    board.appendChild(row);
  }
  return board;
}
