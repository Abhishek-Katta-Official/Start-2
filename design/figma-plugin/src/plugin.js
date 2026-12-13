const GENERATED_KEY = 'matrimony';
const PAGE_NAMES = ['01 Foundations', '02 Components', '03 Screens'];
const WEIGHT_STYLE_NAMES = {
  400: ['Regular'],
  500: ['Medium'],
  600: ['SemiBold', 'Semi Bold', 'Semibold'],
  700: ['Bold'],
};
const DEVICES = ['mobile', 'tablet', 'laptop'];
const COLUMNS = { mobile: 1, tablet: 2, laptop: 3 };

const ASIDE_WIDTH = 360;
const registry = {};
let T = TOKENS;
let RUN_MODE = 'all';
let THEME = null;
let fonts = {};
let paintStyles = {};
let textStyles = {};
let effectStyles = {};
let components = {};

function mergeColors(base, overrides) {
  const merged = {};
  Object.keys(base).forEach((key) => {
    merged[key] = overrides && overrides[key] ? { value: overrides[key], description: base[key].description } : base[key];
  });
  return merged;
}

function resolveTheme(key) {
  const theme = TOKENS.themes[key];
  const overrides = theme.overrides || {};
  return Object.assign({}, TOKENS, {
    color: mergeColors(TOKENS.color, overrides.color),
    gradient: Object.assign({}, TOKENS.gradient, overrides.gradient),
    font: Object.assign({}, TOKENS.font, overrides.font),
    spacing: Object.assign({}, TOKENS.spacing, overrides.spacing),
    radius: Object.assign({}, TOKENS.radius, overrides.radius),
    shadow: Object.assign({}, TOKENS.shadow, overrides.shadow),
    navigation: theme.navigation,
  });
}

function activateTheme(key) {
  if (!registry[key]) {
    registry[key] = { key, theme: TOKENS.themes[key], tokens: resolveTheme(key), fonts: {}, paint: {}, text: {}, effect: {}, components: {} };
  }
  const entry = registry[key];
  THEME = entry.theme;
  T = entry.tokens;
  fonts = entry.fonts;
  paintStyles = entry.paint;
  textStyles = entry.text;
  effectStyles = entry.effect;
  components = entry.components;
}

function isLightNavigation() {
  return T.navigation === 'light';
}

function hexToRgb(hex) {
  const value = hex.replace('#', '');
  return {
    r: parseInt(value.slice(0, 2), 16) / 255,
    g: parseInt(value.slice(2, 4), 16) / 255,
    b: parseInt(value.slice(4, 6), 16) / 255,
  };
}

function solidPaint(hex, opacity) {
  return { type: 'SOLID', color: hexToRgb(hex), opacity: opacity === undefined ? 1 : opacity };
}

function gradientPaint(spec) {
  const from = hexToRgb(spec.from);
  const to = hexToRgb(spec.to);
  return {
    type: 'GRADIENT_LINEAR',
    gradientTransform: [
      [0.7071, 0.7071, 0],
      [-0.7071, 0.7071, 0.5],
    ],
    gradientStops: [
      { position: 0, color: { r: from.r, g: from.g, b: from.b, a: 1 } },
      { position: 1, color: { r: to.r, g: to.g, b: to.b, a: 1 } },
    ],
  };
}

function themeMode() {
  return THEME && THEME.mode === 'dark' ? 'dark' : 'light';
}

function isInRun(mode) {
  return RUN_MODE === 'all' || (mode || 'light') === RUN_MODE;
}

function markGenerated(node) {
  node.setPluginData(GENERATED_KEY, 'generated');
  node.setPluginData('mode', themeMode());
  return node;
}

function isGenerated(item) {
  return item.getPluginData(GENERATED_KEY) === 'generated';
}

function isGeneratedInRun(item) {
  return isGenerated(item) && isInRun(item.getPluginData('mode'));
}

function isCollectionInRun(collection) {
  return collection.name.indexOf(TOKENS.name) === 0 && isInRun(collection.name.indexOf(' Dark ') >= 0 ? 'dark' : 'light');
}

function rightEdgeOf(page) {
  const edge = page.children.filter(isGenerated).reduce((right, node) => Math.max(right, node.x + node.width), 0);
  return edge ? edge + 400 : 0;
}

async function resolveFont(family, weight) {
  const candidates = [];
  (WEIGHT_STYLE_NAMES[weight] || ['Regular']).forEach((style) => candidates.push({ family, style }));
  (WEIGHT_STYLE_NAMES[weight] || []).forEach((style) => candidates.push({ family: 'Inter', style }));
  candidates.push({ family: 'Inter', style: 'Regular' }, { family: 'Roboto', style: 'Regular' });

  for (const fontName of candidates) {
    try {
      await figma.loadFontAsync(fontName);
      return fontName;
    } catch (error) {
      continue;
    }
  }

  throw new Error(`No usable font for ${family} ${weight}`);
}

async function loadFonts() {
  for (const key of Object.keys(T.typography)) {
    const spec = T.typography[key];
    fonts[key] = await resolveFont(T.font[spec.font].family, spec.weight);
  }
}

async function removeGeneratedStyles() {
  const styleGroups = [
    await figma.getLocalPaintStylesAsync(),
    await figma.getLocalTextStylesAsync(),
    await figma.getLocalEffectStylesAsync(),
  ];

  styleGroups.forEach((styles) => styles.filter(isGeneratedInRun).forEach((style) => style.remove()));

  try {
    const collections = await figma.variables.getLocalVariableCollectionsAsync();
    collections.filter(isCollectionInRun).forEach((collection) => collection.remove());
  } catch (error) {
    figma.notify('Variables are not available on this plan; styles are still created.');
  }
}

function titleCase(key) {
  return key.replace(/([A-Z])/g, ' $1').replace(/^./, (letter) => letter.toUpperCase());
}

function createStyles() {
  Object.keys(T.color).forEach((key) => {
    const style = markGenerated(figma.createPaintStyle());
    style.name = `${THEME.name}/Color/${titleCase(key)}`;
    style.description = T.color[key].description;
    style.paints = [solidPaint(T.color[key].value)];
    paintStyles[key] = style;
  });

  Object.keys(T.gradient).forEach((key) => {
    const style = markGenerated(figma.createPaintStyle());
    style.name = `${THEME.name}/Gradient/${titleCase(key)}`;
    style.paints = [gradientPaint(T.gradient[key])];
    paintStyles[`gradient${titleCase(key)}`] = style;
  });

  Object.keys(T.typography).forEach((key) => {
    const spec = T.typography[key];
    const style = markGenerated(figma.createTextStyle());
    style.name = `${THEME.name}/Type/${titleCase(key)}`;
    style.fontName = fonts[key];
    style.fontSize = spec.size;
    style.lineHeight = { unit: 'PIXELS', value: spec.lineHeight };
    style.letterSpacing = { unit: 'PIXELS', value: spec.letterSpacing };
    if (key === 'overline') {
      style.textCase = 'UPPER';
    }
    textStyles[key] = style;
  });

  Object.keys(T.shadow).forEach((key) => {
    const spec = T.shadow[key];
    const rgb = hexToRgb(spec.color);
    const style = markGenerated(figma.createEffectStyle());
    style.name = `${THEME.name}/Shadow/${titleCase(key)}`;
    style.effects = [
      {
        type: 'DROP_SHADOW',
        color: { r: rgb.r, g: rgb.g, b: rgb.b, a: spec.opacity },
        offset: { x: spec.x, y: spec.y },
        radius: spec.blur,
        spread: spec.spread,
        visible: true,
        blendMode: 'NORMAL',
      },
    ];
    effectStyles[key] = style;
  });
}

function createVariables() {
  try {
    const collection = figma.variables.createVariableCollection(`${TOKENS.name} · ${THEME.name}`);
    const modeId = collection.modes[0].modeId;
    collection.renameMode(modeId, THEME.mode === 'dark' ? 'Dark' : 'Light');

    Object.keys(T.color).forEach((key) => {
      const variable = figma.variables.createVariable(`color/${key}`, collection, 'COLOR');
      const rgb = hexToRgb(T.color[key].value);
      variable.setValueForMode(modeId, { r: rgb.r, g: rgb.g, b: rgb.b, a: 1 });
    });

    [['spacing', T.spacing], ['radius', T.radius]].forEach(([group, values]) => {
      Object.keys(values).forEach((key) => {
        const variable = figma.variables.createVariable(`${group}/${key}`, collection, 'FLOAT');
        variable.setValueForMode(modeId, values[key]);
      });
    });
  } catch (error) {
    figma.notify('Skipped variables (plan limit); paint, text and effect styles were created.');
  }
}

async function getOrCreatePage(name, index) {
  const existing = figma.root.children.find((page) => page.name === name);
  if (existing) {
    return existing;
  }

  const claimable = figma.root.children.find(
    (page, position) => position === index && PAGE_NAMES.indexOf(page.name) === -1,
  );
  if (claimable) {
    await claimable.loadAsync();
    if (claimable.children.length === 0) {
      claimable.name = name;
      return claimable;
    }
  }

  try {
    const page = figma.createPage();
    page.name = name;
    return page;
  } catch (error) {
    figma.notify(`Page limit reached; "${name}" content goes on the current page.`);
    return figma.currentPage;
  }
}

async function clearGeneratedNodes(page) {
  await page.loadAsync();
  page.children.filter((node) => isGeneratedInRun(node) || /^Options · \d+ visible$/.test(node.name)).forEach((node) => node.remove());
}

async function text(content, styleKey, colorKey) {
  const node = figma.createText();
  node.fontName = fonts[styleKey];
  node.characters = content;
  await node.setTextStyleIdAsync(textStyles[styleKey].id);
  await node.setFillStyleIdAsync(paintStyles[colorKey || 'text'].id);
  return node;
}

function autoLayout(name, direction, options) {
  const settings = options || {};
  const frame = figma.createFrame();
  frame.name = name;
  frame.layoutMode = direction;
  frame.primaryAxisSizingMode = 'AUTO';
  frame.counterAxisSizingMode = 'AUTO';
  frame.itemSpacing = settings.gap === undefined ? T.spacing.sm : settings.gap;
  const padding = settings.padding === undefined ? 0 : settings.padding;
  frame.paddingTop = settings.paddingY === undefined ? padding : settings.paddingY;
  frame.paddingBottom = settings.paddingY === undefined ? padding : settings.paddingY;
  frame.paddingLeft = settings.paddingX === undefined ? padding : settings.paddingX;
  frame.paddingRight = settings.paddingX === undefined ? padding : settings.paddingX;
  frame.cornerRadius = settings.radius || 0;
  frame.fills = [];
  if (settings.align) {
    frame.counterAxisAlignItems = settings.align;
  }
  return frame;
}

async function fill(node, colorKey) {
  await node.setFillStyleIdAsync(paintStyles[colorKey].id);
}

async function shadow(node, shadowKey) {
  await node.setEffectStyleIdAsync(effectStyles[shadowKey].id);
}

function append(parent, child, horizontal, vertical) {
  parent.appendChild(child);
  if (horizontal) {
    child.layoutSizingHorizontal = horizontal;
  }
  if (vertical) {
    child.layoutSizingVertical = vertical;
  }
  return child;
}

async function setInstanceText(instance, layerName, value) {
  const node = instance.findOne((child) => child.type === 'TEXT' && child.name === layerName);
  if (node) {
    node.characters = value;
  }
}

async function createButtonComponents() {
  const variants = [
    { name: 'Primary', fill: 'primary', text: 'onPrimary' },
    { name: 'Gold', fill: 'gradientGold', text: 'onPrimary' },
    { name: 'Secondary', fill: 'surface', text: 'primary', stroke: 'primary' },
    { name: 'Ghost', fill: null, text: 'primary' },
  ];
  const built = [];

  for (const variant of variants) {
    const component = figma.createComponent();
    component.name = `Variant=${variant.name}`;
    component.layoutMode = 'HORIZONTAL';
    component.primaryAxisSizingMode = 'AUTO';
    component.counterAxisSizingMode = 'AUTO';
    component.primaryAxisAlignItems = 'CENTER';
    component.counterAxisAlignItems = 'CENTER';
    component.paddingLeft = T.spacing.lg;
    component.paddingRight = T.spacing.lg;
    component.paddingTop = 12;
    component.paddingBottom = 12;
    component.cornerRadius = T.radius.pill;
    component.fills = [];
    if (variant.fill) {
      await fill(component, variant.fill);
    }
    if (variant.stroke) {
      await component.setStrokeStyleIdAsync(paintStyles[variant.stroke].id);
      component.strokeWeight = 1.5;
    }
    const label = await text('Button', 'bodyStrong', variant.text);
    label.name = 'Label';
    component.appendChild(label);
    built.push(component);
    if (hoverPatternKey(variant.name)) built.push(await createHoverVariant(component, variant.name));
  }

  return built;
}

async function createBadgeComponents() {
  const variants = [
    { name: 'Verified', fill: 'success', text: 'onPrimary' },
    { name: 'Premium', fill: 'goldLight', text: 'gold' },
    { name: 'Pending', fill: 'goldLight', text: 'warning' },
    { name: 'Rejected', fill: 'primaryLight', text: 'danger' },
  ];
  const built = [];

  for (const variant of variants) {
    const component = figma.createComponent();
    component.name = `Status=${variant.name}`;
    component.layoutMode = 'HORIZONTAL';
    component.primaryAxisSizingMode = 'AUTO';
    component.counterAxisSizingMode = 'AUTO';
    component.paddingLeft = 10;
    component.paddingRight = 10;
    component.paddingTop = 4;
    component.paddingBottom = 4;
    component.cornerRadius = T.radius.pill;
    await fill(component, variant.fill);
    const label = await text(variant.name, 'label', variant.text);
    label.name = 'Label';
    component.appendChild(label);
    built.push(component);
  }

  return built;
}

async function createStatCardComponent() {
  const component = figma.createComponent();
  component.name = 'Stat Card';
  component.layoutMode = 'VERTICAL';
  component.resize(320, 160);
  component.counterAxisSizingMode = 'FIXED';
  component.primaryAxisSizingMode = 'AUTO';
  component.itemSpacing = T.spacing.sm;
  component.paddingLeft = T.spacing.lg;
  component.paddingRight = T.spacing.lg;
  component.paddingTop = T.spacing.lg;
  component.paddingBottom = T.spacing.lg;
  component.cornerRadius = T.radius.md;
  await fill(component, 'surface');
  await shadow(component, 'card');

  const accent = figma.createRectangle();
  accent.name = 'Accent';
  accent.resize(40, 4);
  accent.cornerRadius = 2;
  await fill(accent, 'gold');
  component.appendChild(accent);

  const title = await text('Title', 'overline', 'mutedText');
  title.name = 'Title';
  const value = await text('0', 'displayMedium', 'primary');
  value.name = 'Value';
  const description = await text('Description', 'body', 'mutedText');
  description.name = 'Description';
  [title, value, description].forEach((node) => append(component, node, 'FILL'));
  description.textAutoResize = 'HEIGHT';

  return component;
}

async function createProfileCardComponent(badgeSet, buttonSet) {
  const component = figma.createComponent();
  component.name = 'Profile Card';
  component.layoutMode = 'HORIZONTAL';
  component.resize(520, 140);
  component.primaryAxisSizingMode = 'FIXED';
  component.counterAxisSizingMode = 'AUTO';
  component.itemSpacing = T.spacing.md;
  component.paddingLeft = T.spacing.lg;
  component.paddingRight = T.spacing.lg;
  component.paddingTop = T.spacing.lg;
  component.paddingBottom = T.spacing.lg;
  component.cornerRadius = T.radius.lg;
  component.counterAxisAlignItems = 'CENTER';
  await fill(component, 'surface');
  await shadow(component, 'card');

  const avatar = autoLayout('Avatar', 'HORIZONTAL', {});
  avatar.resize(72, 72);
  avatar.primaryAxisSizingMode = 'FIXED';
  avatar.counterAxisSizingMode = 'FIXED';
  avatar.primaryAxisAlignItems = 'CENTER';
  avatar.counterAxisAlignItems = 'CENTER';
  avatar.cornerRadius = 36;
  await fill(avatar, 'gradientHero');
  const initials = await text('AR', 'headline', 'onPrimary');
  initials.name = 'Initials';
  avatar.appendChild(initials);
  component.appendChild(avatar);

  const details = autoLayout('Details', 'VERTICAL', { gap: T.spacing.xs });
  append(component, details, 'FILL');
  const name = await text('Name', 'headline', 'text');
  name.name = 'Name';
  const meta = await text('Age · City · Profession', 'body', 'mutedText');
  meta.name = 'Meta';
  const match = await text('90% match', 'bodyStrong', 'gold');
  match.name = 'Match';
  [name, meta, match].forEach((node) => append(details, node, 'FILL'));

  const badges = autoLayout('Badges', 'HORIZONTAL', { gap: T.spacing.xs });
  badges.appendChild(badgeSet.children[0].createInstance());
  badges.appendChild(badgeSet.children[1].createInstance());
  details.appendChild(badges);

  const actions = autoLayout('Actions', 'VERTICAL', { gap: T.spacing.xs, align: 'MAX' });
  const sendInterest = variant(buttonSet, 'Variant', 'Primary').createInstance();
  await setInstanceText(sendInterest, 'Label', 'Send interest');
  const shortlist = variant(buttonSet, 'Variant', 'Ghost').createInstance();
  await setInstanceText(shortlist, 'Label', 'Shortlist');
  actions.appendChild(sendInterest);
  actions.appendChild(shortlist);
  component.appendChild(actions);

  return component;
}

async function createNavItemComponents() {
  const built = [];

  for (const state of ['Active', 'Default']) {
    const component = figma.createComponent();
    component.name = `State=${state}`;
    component.layoutMode = 'HORIZONTAL';
    component.resize(216, 40);
    component.primaryAxisSizingMode = 'FIXED';
    component.counterAxisSizingMode = 'AUTO';
    component.itemSpacing = T.spacing.sm;
    component.counterAxisAlignItems = 'CENTER';
    component.paddingLeft = T.spacing.md;
    component.paddingRight = T.spacing.md;
    component.paddingTop = 10;
    component.paddingBottom = 10;
    component.cornerRadius = T.radius.sm;
    component.fills = [];
    if (state === 'Active') {
      if (isLightNavigation()) {
        await fill(component, 'primaryLight');
      } else {
        component.fills = [solidPaint('#FFFFFF', 0.08)];
      }
    }

    const marker = figma.createRectangle();
    marker.name = 'Marker';
    marker.resize(3, 18);
    marker.cornerRadius = 2;
    if (state === 'Active') {
      await fill(marker, 'gold');
    } else {
      marker.fills = [];
    }
    component.appendChild(marker);

    const activeColor = isLightNavigation() ? 'primary' : 'goldLight';
    const defaultColor = isLightNavigation() ? 'mutedText' : 'onPrimary';
    const label = await text('Navigation', 'bodyStrong', state === 'Active' ? activeColor : defaultColor);
    label.name = 'Label';
    label.opacity = state === 'Active' || isLightNavigation() ? 1 : 0.78;
    component.appendChild(label);
    built.push(component);
  }

  return built;
}

async function createInputComponent() {
  const component = figma.createComponent();
  component.name = 'Text Field';
  component.layoutMode = 'VERTICAL';
  component.resize(320, 72);
  component.counterAxisSizingMode = 'FIXED';
  component.primaryAxisSizingMode = 'AUTO';
  component.itemSpacing = T.spacing.xs;
  component.fills = [];

  const label = await text('Label', 'label', 'mutedText');
  label.name = 'Label';
  append(component, label, 'FILL');

  const field = autoLayout('Field', 'HORIZONTAL', { paddingX: T.spacing.md, paddingY: 12, radius: T.radius.sm });
  await fill(field, 'surface');
  await field.setStrokeStyleIdAsync(paintStyles.border.id);
  field.strokeWeight = 1;
  const value = await text('Placeholder', 'body', 'mutedText');
  value.name = 'Value';
  field.appendChild(value);
  append(component, field, 'FILL');

  return component;
}

async function placeInSection(page, name, x, y, content) {
  const section = markGenerated(figma.createSection());
  section.name = THEME ? `${THEME.name} · ${name}` : name;
  page.appendChild(section);
  section.x = x;
  section.y = y;
  section.appendChild(content);
  content.x = 80;
  content.y = 120;
  section.resizeWithoutConstraints(content.width + 160, content.height + 200);
  await fill(section, 'background');
  return section;
}

async function buildFoundations(page, x) {
  const colors = autoLayout('Colors', 'HORIZONTAL', { gap: T.spacing.md });
  colors.layoutWrap = 'WRAP';
  colors.resize(1180, 10);
  colors.primaryAxisSizingMode = 'FIXED';
  colors.counterAxisSizingMode = 'AUTO';
  colors.counterAxisSpacing = T.spacing.md;

  for (const key of Object.keys(T.color).concat(['gradientHero', 'gradientGold'])) {
    const swatch = autoLayout(key, 'VERTICAL', { gap: T.spacing.xs, padding: T.spacing.sm, radius: T.radius.md });
    await fill(swatch, 'surface');
    await shadow(swatch, 'card');
    const chip = figma.createRectangle();
    chip.resize(160, 88);
    chip.cornerRadius = T.radius.sm;
    await fill(chip, key);
    swatch.appendChild(chip);
    swatch.appendChild(await text(titleCase(key.replace('gradient', ''))
      + (key.indexOf('gradient') === 0 ? ' gradient' : ''), 'bodyStrong', 'text'));
    const hex = key.indexOf('gradient') === 0
      ? `${T.gradient[key.replace('gradient', '').toLowerCase()].from} → ${T.gradient[key.replace('gradient', '').toLowerCase()].to}`
      : T.color[key].value;
    swatch.appendChild(await text(hex, 'caption', 'mutedText'));
    colors.appendChild(swatch);
  }

  const typography = autoLayout('Typography', 'VERTICAL', { gap: T.spacing.lg });
  for (const key of Object.keys(T.typography)) {
    const spec = T.typography[key];
    const row = autoLayout(key, 'HORIZONTAL', { gap: T.spacing.xl, align: 'CENTER' });
    const meta = await text(`${titleCase(key)} · ${T.font[spec.font].family} ${spec.weight} · ${spec.size}/${spec.lineHeight}`, 'caption', 'mutedText');
    meta.resize(320, meta.height);
    meta.textAutoResize = 'HEIGHT';
    row.appendChild(meta);
    row.appendChild(await text(THEME.specimen, key, key.indexOf('display') === 0 ? 'primaryDark' : 'text'));
    typography.appendChild(row);
  }

  const scales = autoLayout('Spacing, radius and shadows', 'HORIZONTAL', { gap: T.spacing.xxl });
  const spacing = autoLayout('Spacing', 'VERTICAL', { gap: T.spacing.sm });
  for (const key of Object.keys(T.spacing)) {
    const row = autoLayout(key, 'HORIZONTAL', { gap: T.spacing.md, align: 'CENTER' });
    const bar = figma.createRectangle();
    bar.resize(Math.max(T.spacing[key] * 4, 2), 12);
    bar.cornerRadius = 2;
    await fill(bar, 'gold');
    row.appendChild(bar);
    row.appendChild(await text(`${key} · ${T.spacing[key]}px`, 'caption', 'mutedText'));
    spacing.appendChild(row);
  }
  scales.appendChild(spacing);

  const radius = autoLayout('Radius', 'HORIZONTAL', { gap: T.spacing.md });
  for (const key of Object.keys(T.radius)) {
    const tile = autoLayout(key, 'VERTICAL', { gap: T.spacing.xs, align: 'CENTER' });
    const shape = figma.createRectangle();
    shape.resize(88, 88);
    shape.cornerRadius = Math.min(T.radius[key], 44);
    await fill(shape, 'primaryLight');
    tile.appendChild(shape);
    tile.appendChild(await text(`${key} · ${T.radius[key]}`, 'caption', 'mutedText'));
    radius.appendChild(tile);
  }
  scales.appendChild(radius);

  const shadows = autoLayout('Shadows', 'HORIZONTAL', { gap: T.spacing.xl });
  for (const key of Object.keys(T.shadow)) {
    const tile = autoLayout(key, 'VERTICAL', { padding: T.spacing.lg, radius: T.radius.md });
    tile.resize(160, 96);
    tile.primaryAxisSizingMode = 'FIXED';
    tile.counterAxisSizingMode = 'FIXED';
    await fill(tile, 'surface');
    await shadow(tile, key);
    tile.appendChild(await text(titleCase(key), 'bodyStrong', 'text'));
    shadows.appendChild(tile);
  }
  scales.appendChild(shadows);

  let y = 0;
  const boards = [['Colors', colors], ['Typography', typography], ['Spacing · Radius · Shadows', scales]];
  if (hasTextile()) boards.push(['Textile accents', await buildTextileBoard()]);
  if (hasTextile() && TOKENS.buttonHover) boards.push(['Button hover backgrounds', await buildHoverBoard()]);
  for (const [name, content] of boards) {
    const section = await placeInSection(page, name, x, y, markGenerated(content));
    y += section.height + 120;
  }
  return x + 1500;
}

async function buildComponents(page, x) {
  const buttonSet = figma.combineAsVariants(await createButtonComponents(), page);
  buttonSet.name = 'Button';
  await wireButtonHover(buttonSet);
  const badgeSet = figma.combineAsVariants(await createBadgeComponents(), page);
  badgeSet.name = 'Badge';
  const navSet = figma.combineAsVariants(await createNavItemComponents(), page);
  navSet.name = 'Nav Item';
  [buttonSet, badgeSet, navSet].forEach((set) => {
    set.layoutMode = 'HORIZONTAL';
    set.itemSpacing = T.spacing.md;
    set.paddingLeft = T.spacing.lg;
    set.paddingRight = T.spacing.lg;
    set.paddingTop = T.spacing.lg;
    set.paddingBottom = T.spacing.lg;
    set.primaryAxisSizingMode = 'AUTO';
    set.counterAxisSizingMode = 'AUTO';
  });
  await fill(navSet, isLightNavigation() ? 'surface' : 'primaryDark');

  const statCard = await createStatCardComponent();
  const profileCard = await createProfileCardComponent(badgeSet, buttonSet);
  const textField = await createInputComponent();

  components.button = buttonSet;
  components.badge = badgeSet;
  components.nav = navSet;
  components.statCard = statCard;
  components.profileCard = profileCard;
  components.textField = textField;

  const groups = [
    ['Buttons', [buttonSet]],
    ['Badges', [badgeSet]],
    ['Navigation', [navSet]],
    ['Cards', [statCard, profileCard]],
    ['Forms', [textField]],
  ];

  let y = 0;
  let maxWidth = 0;
  for (const [name, nodes] of groups) {
    const holder = markGenerated(autoLayout(name, 'HORIZONTAL', { gap: T.spacing.xl, align: 'MIN' }));
    nodes.forEach((node) => holder.appendChild(node));
    const section = await placeInSection(page, name, x, y, holder);
    maxWidth = Math.max(maxWidth, section.width);
    y += section.height + 120;
  }
  return x + maxWidth + 200;
}

function variant(set, property, value) {
  const matches = set.children.filter((child) => child.name.split(', ').indexOf(`${property}=${value}`) >= 0);
  return matches.find((child) => child.name.indexOf('State=Hover') < 0) || matches[0] || set.children[0];
}

function shellText() {
  return isLightNavigation() ? 'primaryDark' : 'onPrimary';
}

async function paintShell(node, edge) {
  if (!isLightNavigation()) {
    await fill(node, 'gradientHero');
    return;
  }
  await fill(node, 'surface');
  await node.setStrokeStyleIdAsync(paintStyles.border.id);
  node.strokeTopWeight = 0;
  node.strokeBottomWeight = edge === 'BOTTOM' ? 1 : 0;
  node.strokeLeftWeight = 0;
  node.strokeRightWeight = edge === 'RIGHT' ? 1 : 0;
}

function isNavGroup(label) {
  return label.indexOf('# ') === 0;
}

function navItems(portal) {
  return portal.navigation.filter((label) => !isNavGroup(label));
}

function shortNav(portal, screen, limit) {
  const items = navItems(portal);
  if (items.length <= limit) {
    return items;
  }
  const current = screen.navActive || screen.name;
  const visible = items.slice(0, limit - 1);
  if (items.indexOf(current) >= limit - 1) {
    visible[visible.length - 1] = current;
  }
  return visible.concat(['More']);
}

async function buildSidebar(portal, screen) {
  const sidebar = autoLayout('Sidebar', 'VERTICAL', { gap: T.spacing.xs, paddingX: T.spacing.md, paddingY: T.spacing.xl });
  await paintShell(sidebar, 'RIGHT');
  sidebar.appendChild(await text(THEME.label, 'headline', shellText()));
  const portalLabel = await textileOverline(portal.portal, 'gold');
  sidebar.appendChild(portalLabel);
  addKanthaRule(sidebar, T.layout.sidebarWidth - T.spacing.md * 2);
  const spacer = figma.createFrame();
  spacer.resize(10, T.spacing.lg);
  spacer.fills = [];
  sidebar.appendChild(spacer);

  for (const label of portal.navigation) {
    if (isNavGroup(label)) {
      const group = await text(label.slice(2).toUpperCase(), 'overline', isLightNavigation() ? 'mutedText' : 'goldLight');
      group.opacity = 0.8;
      sidebar.appendChild(group);
      continue;
    }
    const item = variant(components.nav, 'State', label === (screen.navActive || screen.name) ? 'Active' : 'Default').createInstance();
    await setInstanceText(item, 'Label', label);
    sidebar.appendChild(item);
  }

  return sidebar;
}

async function buildTopBar(portal, screen, showLinks) {
  const bar = autoLayout('Top Bar', 'HORIZONTAL', { gap: T.spacing.lg, paddingX: T.spacing.lg, paddingY: T.spacing.md, align: 'CENTER' });
  await paintShell(bar, 'BOTTOM');
  const brand = autoLayout('Brand', 'VERTICAL', { gap: 0 });
  brand.appendChild(await text(THEME.label, 'title', shellText()));
  brand.appendChild(await text(portal.portal, 'overline', 'gold'));
  bar.appendChild(brand);

  if (showLinks) {
    const links = autoLayout('Links', 'HORIZONTAL', { gap: T.spacing.lg });
    for (const label of shortNav(portal, screen, 6)) {
      const isCurrent = label === (screen.navActive || screen.name);
      const link = await text(label, 'bodyStrong', isCurrent ? (isLightNavigation() ? 'primary' : 'goldLight') : (isLightNavigation() ? 'mutedText' : 'onPrimary'));
      link.opacity = isCurrent || isLightNavigation() ? 1 : 0.78;
      if (isCurrent) {
        link.textDecoration = 'UNDERLINE';
      }
      links.appendChild(link);
    }
    append(bar, links);
    bar.primaryAxisAlignItems = 'SPACE_BETWEEN';
  }

  return bar;
}

async function buildBottomBar(portal, screen) {
  const bar = autoLayout('Bottom Bar', 'HORIZONTAL', { paddingY: T.spacing.sm });
  await fill(bar, 'surface');
  await shadow(bar, 'raised');
  addIkatBand(bar, T.device.mobile.width, 4, { isAbsolute: true, x: 0, y: 0 });

  const items = navItems(portal);
  const tabs = items.length > 5 ? items.slice(0, 4).concat(['More']) : items;
  const isActiveHidden = tabs.indexOf(screen.navActive || screen.name) === -1;
  for (const label of tabs) {
    const isActive = label === (screen.navActive || screen.name) || (label === 'More' && isActiveHidden);
    const tab = autoLayout(label, 'VERTICAL', { gap: T.spacing.xxs, paddingY: T.spacing.xs, align: 'CENTER' });
    const dot = figma.createEllipse();
    dot.resize(6, 6);
    if (isActive) {
      await fill(dot, 'gold');
    } else {
      dot.fills = [];
    }
    tab.appendChild(dot);
    tab.appendChild(await text(label, 'caption', isActive ? 'primary' : 'mutedText'));
    append(bar, tab, 'FILL');
  }

  return bar;
}

async function buildHero(hero, deviceKey) {
  const banner = autoLayout('Hero', 'VERTICAL', { gap: T.spacing.md, padding: deviceKey === 'mobile' ? T.spacing.lg : T.spacing.xxl, radius: T.radius.lg });
  await fill(banner, 'gradientHero');
  await shadow(banner, 'raised');
  banner.appendChild(await textileOverline(hero.overline, 'gold'));
  const title = await text(hero.title, deviceKey === 'mobile' ? 'displayMedium' : 'displayLarge', 'onPrimary');
  append(banner, title, 'FILL');
  title.textAutoResize = 'HEIGHT';
  const body = await text(hero.body, 'body', 'goldLight');
  append(banner, body, 'FILL');
  body.textAutoResize = 'HEIGHT';

  const actions = autoLayout('Actions', 'HORIZONTAL', { gap: T.spacing.sm });
  const primary = variant(components.button, 'Variant', 'Gold').createInstance();
  await setInstanceText(primary, 'Label', hero.primary);
  const secondary = variant(components.button, 'Variant', 'Secondary').createInstance();
  await setInstanceText(secondary, 'Label', hero.secondary);
  actions.appendChild(primary);
  actions.appendChild(secondary);
  banner.appendChild(actions);
  addJaaliCorner(banner, 120, 'ivory', 0.12);
  return banner;
}

async function buildCardGrid(cards, deviceKey, contentWidth) {
  const columns = COLUMNS[deviceKey];
  const cardWidth = Math.floor((contentWidth - T.spacing.md * (columns - 1)) / columns);
  const grid = autoLayout('Cards', 'HORIZONTAL', { gap: T.spacing.md });
  grid.layoutWrap = 'WRAP';
  grid.counterAxisSpacing = T.spacing.md;

  for (const card of cards) {
    const instance = components.statCard.createInstance();
    await setInstanceText(instance, 'Title', card.title);
    await setInstanceText(instance, 'Value', card.value);
    await setInstanceText(instance, 'Description', card.description);
    const accent = instance.findOne((child) => child.name === 'Accent');
    if (accent) {
      await fill(accent, card.accent);
    }
    grid.appendChild(instance);
    instance.layoutSizingHorizontal = 'FIXED';
    instance.resize(cardWidth, instance.height);
    instance.layoutSizingVertical = 'HUG';
  }

  if (columns > 1) {
    const tallest = Math.max(...grid.children.map((child) => child.height));
    grid.children.forEach((child) => {
      child.layoutSizingVertical = 'FIXED';
      child.resize(cardWidth, tallest);
    });
  }

  return grid;
}

async function buildProfiles(profiles, deviceKey) {
  const list = autoLayout('Profiles', 'VERTICAL', { gap: T.spacing.md });
  list.appendChild(await text('Today\'s recommendations', 'headline', 'primaryDark'));

  for (const profile of profiles) {
    const instance = components.profileCard.createInstance();
    await setInstanceText(instance, 'Initials', profile.initials);
    await setInstanceText(instance, 'Name', profile.name);
    await setInstanceText(instance, 'Meta', profile.meta);
    await setInstanceText(instance, 'Match', profile.match);
    const badgeHolder = instance.findOne((child) => child.name === 'Badges');
    if (badgeHolder) {
      badgeHolder.children.forEach((badge, index) => {
        const label = profile.badges[index];
        if (label) {
          badge.swapComponent(variant(components.badge, 'Status', label));
        } else {
          badge.visible = false;
        }
      });
    }

    const card = deviceKey === 'mobile' ? instance.detachInstance() : instance;
    if (deviceKey === 'mobile') {
      card.layoutMode = 'VERTICAL';
      card.primaryAxisSizingMode = 'AUTO';
      card.counterAxisAlignItems = 'MIN';
    }
    append(list, card, 'FILL', 'HUG');
    if (deviceKey === 'mobile') {
      const details = card.findChild((child) => child.name === 'Details');
      const actions = card.findChild((child) => child.name === 'Actions');
      details.layoutGrow = 0;
      details.layoutSizingHorizontal = 'FILL';
      details.layoutSizingVertical = 'HUG';
      actions.layoutMode = 'HORIZONTAL';
      actions.counterAxisAlignItems = 'CENTER';
      actions.layoutSizingHorizontal = 'FILL';
      actions.layoutSizingVertical = 'HUG';
    }
  }

  return list;
}

function statusColor(status) {
  const value = status.toLowerCase();
  if (['active', 'approved', 'done', 'scheduled'].indexOf(value) >= 0) {
    return 'success';
  }
  if (['published', 'paid', 'verified', 'on', 'yes', 'captured', 'succeeded', 'processed', 'delivered', 'accepted', 'connected', 'completed', 'won', 'granted', 'read'].indexOf(value) >= 0) {
    return 'success';
  }
  if (['overdue', 'rejected', 'needs information', 'disabled', 'flagged', 'failed', 'off', 'declined', 'suspended', 'expired', 'blocked', 'bounced', 'revoked', 'closed', 'lost', 'withdrawn', 'mismatch', 'high', 'denied'].indexOf(value) >= 0) {
    return 'danger';
  }
  return 'warning';
}

async function buildTable(table, deviceKey) {
  const panel = autoLayout(table.title, 'VERTICAL', { gap: 0, radius: T.radius.md });
  await fill(panel, 'surface');
  await shadow(panel, 'card');
  panel.clipsContent = true;

  const heading = autoLayout('Heading', 'HORIZONTAL', { paddingX: T.spacing.lg, paddingY: T.spacing.md });
  heading.appendChild(await text(table.title, 'title', 'primaryDark'));
  append(panel, heading, 'FILL');

  const columns = deviceKey === 'mobile' ? [0, table.columns.length - 1] : table.columns.map((_, index) => index);
  const header = autoLayout('Header', 'HORIZONTAL', { paddingX: T.spacing.lg, paddingY: 10, gap: T.spacing.md });
  await fill(header, 'surfaceMuted');
  for (const index of columns) {
    append(header, await text(table.columns[index], 'overline', 'mutedText'), 'FILL');
  }
  append(panel, header, 'FILL');

  for (const row of table.rows) {
    const line = autoLayout('Row', 'HORIZONTAL', { paddingX: T.spacing.lg, paddingY: 14, gap: T.spacing.md, align: 'CENTER' });
    line.strokeBottomWeight = 1;
    line.strokeTopWeight = 0;
    line.strokeLeftWeight = 0;
    line.strokeRightWeight = 0;
    await line.setStrokeStyleIdAsync(paintStyles.border.id);
    for (const index of columns) {
      const isStatus = index === table.columns.length - 1;
      if (isStatus) {
        const pill = autoLayout('Status', 'HORIZONTAL', { paddingX: 10, paddingY: 4, radius: T.radius.pill });
        pill.fills = [solidPaint(T.color[statusColor(row[index])].value, 0.12)];
        pill.appendChild(await text(row[index], 'label', statusColor(row[index])));
        const cell = autoLayout('Cell', 'HORIZONTAL', {});
        cell.appendChild(pill);
        append(line, cell, 'FILL');
      } else {
        append(line, await text(row[index], index === 0 ? 'bodyStrong' : 'body', 'text'), 'FILL');
      }
    }
    append(panel, line, 'FILL');
  }

  return panel;
}

async function buildChecklist(checklist) {
  const panel = autoLayout(checklist.title, 'VERTICAL', { gap: T.spacing.sm, padding: T.spacing.lg, radius: T.radius.md });
  await fill(panel, 'surface');
  await shadow(panel, 'card');
  panel.appendChild(await text(checklist.title, 'title', 'primaryDark'));

  for (const item of checklist.items) {
    const row = autoLayout(item.label, 'HORIZONTAL', { gap: T.spacing.md, paddingY: 6, align: 'CENTER' });
    const dot = figma.createEllipse();
    dot.resize(10, 10);
    await fill(dot, item.status === 'Done' ? 'success' : 'gold');
    row.appendChild(dot);
    append(row, await text(item.label, 'body', 'text'), 'FILL');
    row.appendChild(await text(item.status, 'label', item.status === 'Done' ? 'success' : 'warning'));
    append(panel, row, 'FILL');
  }

  return panel;
}

async function buildPlans(plans, deviceKey, contentWidth) {
  const columns = COLUMNS[deviceKey];
  const width = Math.floor((contentWidth - T.spacing.md * (columns - 1)) / columns);
  const grid = autoLayout('Plans', 'HORIZONTAL', { gap: T.spacing.md });
  grid.layoutWrap = 'WRAP';
  grid.counterAxisSpacing = T.spacing.md;

  for (const plan of plans) {
    const isFeatured = plan.name === 'Premium';
    const isLuxury = plan.name.indexOf('Luxury') >= 0;
    const card = autoLayout(plan.name, 'VERTICAL', { gap: T.spacing.sm, padding: T.spacing.lg, radius: T.radius.lg });
    card.resize(width, 10);
    card.counterAxisSizingMode = 'FIXED';
    card.primaryAxisSizingMode = 'AUTO';
    await fill(card, isLuxury ? 'gradientHero' : 'surface');
    await shadow(card, isFeatured ? 'raised' : 'card');
    if (isFeatured) {
      await card.setStrokeStyleIdAsync(paintStyles.gold.id);
      card.strokeWeight = 2;
      addZariEdge(card, width - T.spacing.lg * 2, 0);
    }
    const onDark = isLuxury ? 'onPrimary' : 'text';
    card.appendChild(await text(plan.tagline, 'overline', 'gold'));
    card.appendChild(await text(plan.name, 'headline', isLuxury ? 'onPrimary' : 'primaryDark'));
    card.appendChild(await text(plan.price, 'displayMedium', isLuxury ? 'goldLight' : 'primary'));
    for (const feature of plan.features) {
      append(card, await text(`✓  ${feature}`, 'body', onDark), 'FILL');
    }
    grid.appendChild(card);
  }

  return grid;
}


async function buildActions(labels) {
  const row = autoLayout('Actions', 'HORIZONTAL', { gap: T.spacing.sm });
  row.layoutWrap = 'WRAP';
  row.counterAxisSpacing = T.spacing.sm;
  for (let index = 0; index < labels.length; index += 1) {
    const button = variant(components.button, 'Variant', index === 0 ? 'Primary' : 'Secondary').createInstance();
    await setInstanceText(button, 'Label', labels[index]);
    row.appendChild(button);
  }
  return row;
}

async function buildTabs(tabs, deviceKey, activeTab, width) {
  const row = autoLayout('Tabs', 'HORIZONTAL', { gap: T.spacing.xs, padding: T.spacing.xxs, radius: T.radius.md });
  await fill(row, 'surfaceMuted');
  const active = activeTab || tabs[0];
  const rest = tabs.filter((tab) => tab !== active);
  const visible = deviceKey === 'mobile' ? [active].concat(rest.slice(0, 2), rest.length > 2 ? [`+${rest.length - 2}`] : []) : tabs;
  for (const label of visible) {
    const isActive = label === active;
    const tab = autoLayout(label, 'HORIZONTAL', { paddingX: T.spacing.md, paddingY: T.spacing.xs + 2, radius: T.radius.sm });
    if (isActive) {
      await fill(tab, 'surface');
      await shadow(tab, 'card');
    }
    tab.appendChild(await text(label, isActive ? 'bodyStrong' : 'body', isActive ? 'primary' : 'mutedText'));
    row.appendChild(tab);
  }
  if (row.width > width) {
    row.layoutWrap = 'WRAP';
    row.primaryAxisSizingMode = 'FIXED';
    row.resize(width, row.height);
    row.counterAxisSpacing = T.spacing.xs;
  }
  return row;
}

async function buildField(field, width) {
  const holder = autoLayout(field.label, 'VERTICAL', { gap: T.spacing.xs });
  const labelRow = autoLayout('Label', 'HORIZONTAL', { gap: T.spacing.xs, align: 'CENTER' });
  labelRow.appendChild(await text(field.label + (field.required ? ' *' : ''), 'label', 'mutedText'));
  if (field.changed) {
    const tag = autoLayout('Edited', 'HORIZONTAL', { paddingX: 6, paddingY: 1, radius: T.radius.pill });
    await fill(tag, 'goldLight');
    tag.appendChild(await text('Edited', 'caption', 'gold'));
    labelRow.appendChild(tag);
  }
  append(holder, labelRow, 'FILL');
  const box = autoLayout('Field', 'HORIZONTAL', { paddingX: T.spacing.md, paddingY: T.spacing.sm + 2, radius: T.radius.sm });
  await fill(box, field.readOnly ? 'surfaceMuted' : 'surface');
  await box.setStrokeStyleIdAsync(paintStyles[field.changed ? 'gold' : 'border'].id);
  box.strokeWeight = field.changed ? 1.5 : 1;
  const value = await text(field.value, 'body', field.value ? 'text' : 'mutedText');
  box.appendChild(value);
  append(holder, box, 'FILL');
  holder.resize(width, holder.height);
  holder.counterAxisSizingMode = 'FIXED';
  value.layoutSizingHorizontal = 'FILL';
  value.textAutoResize = 'HEIGHT';
  return holder;
}

async function buildForm(form, deviceKey, width) {
  const panel = autoLayout(form.title, 'VERTICAL', { gap: T.spacing.lg, padding: T.spacing.lg, radius: T.radius.md });
  await fill(panel, 'surface');
  await shadow(panel, 'card');
  const columns = deviceKey === 'mobile' ? 1 : 2;
  const innerWidth = width - T.spacing.lg * 2;
  const fieldWidth = Math.floor((innerWidth - T.spacing.md * (columns - 1)) / columns);
  for (const section of form.sections) {
    const group = autoLayout(section.title, 'VERTICAL', { gap: T.spacing.md });
    group.appendChild(await text(section.title, 'title', 'primaryDark'));
    const grid = autoLayout('Fields', 'HORIZONTAL', { gap: T.spacing.md });
    grid.layoutWrap = 'WRAP';
    grid.counterAxisSpacing = T.spacing.md;
    for (const field of section.fields) {
      grid.appendChild(await buildField(field, field.wide ? innerWidth : fieldWidth));
    }
    append(group, grid, 'FILL');
    append(panel, group, 'FILL');
  }
  if (form.footer) {
    append(panel, await buildActions(form.footer), 'FILL');
  }
  return panel;
}

async function buildTimeline(timeline) {
  const panel = autoLayout(timeline.title, 'VERTICAL', { gap: T.spacing.md, padding: T.spacing.lg, radius: T.radius.md });
  await fill(panel, 'surface');
  await shadow(panel, 'card');
  panel.appendChild(await text(timeline.title, 'title', 'primaryDark'));
  for (const item of timeline.items) {
    const row = autoLayout('Entry', 'HORIZONTAL', { gap: T.spacing.md, align: 'MIN' });
    const dot = figma.createEllipse();
    dot.resize(10, 10);
    await fill(dot, 'gold');
    row.appendChild(dot);
    const body = autoLayout('Body', 'VERTICAL', { gap: T.spacing.xxs });
    const what = await text(item.what, 'bodyStrong', 'text');
    append(body, what, 'FILL');
    what.textAutoResize = 'HEIGHT';
    if (item.detail) {
      const detail = await text(item.detail, 'body', 'mutedText');
      append(body, detail, 'FILL');
      detail.textAutoResize = 'HEIGHT';
    }
    append(body, await text(`${item.who} · ${item.when}`, 'caption', 'mutedText'), 'FILL');
    append(row, body, 'FILL');
    append(panel, row, 'FILL');
  }
  return panel;
}

async function buildConversation(conversation) {
  const panel = autoLayout(conversation.title, 'VERTICAL', { gap: T.spacing.sm, padding: T.spacing.lg, radius: T.radius.md });
  await fill(panel, 'surface');
  await shadow(panel, 'card');
  const heading = autoLayout('Heading', 'HORIZONTAL', { gap: T.spacing.sm, align: 'CENTER' });
  heading.appendChild(await text(conversation.title, 'title', 'primaryDark'));
  if (conversation.status) {
    heading.appendChild(await text(conversation.status, 'caption', 'success'));
  }
  append(panel, heading, 'FILL');
  for (const message of conversation.messages) {
    const isMine = message.from === 'me';
    const row = autoLayout('Message', 'HORIZONTAL', {});
    row.primaryAxisAlignItems = isMine ? 'MAX' : 'MIN';
    const bubble = autoLayout(isMine ? 'Sent' : 'Received', 'VERTICAL', { gap: T.spacing.xxs, paddingX: T.spacing.md, paddingY: T.spacing.sm, radius: T.radius.md });
    await fill(bubble, isMine ? 'primary' : 'surfaceMuted');
    bubble.appendChild(await text(message.text, 'body', isMine ? 'onPrimary' : 'text'));
    bubble.appendChild(await text(message.time, 'caption', isMine ? 'goldLight' : 'mutedText'));
    row.appendChild(bubble);
    append(panel, row, 'FILL');
  }
  if (conversation.composer) {
    const composer = autoLayout('Composer', 'HORIZONTAL', { gap: T.spacing.sm, align: 'CENTER' });
    const box = autoLayout('Field', 'HORIZONTAL', { paddingX: T.spacing.md, paddingY: T.spacing.sm + 2, radius: T.radius.pill });
    await fill(box, 'surface');
    await box.setStrokeStyleIdAsync(paintStyles.border.id);
    box.strokeWeight = 1;
    box.appendChild(await text(conversation.composer, 'body', 'mutedText'));
    append(composer, box, 'FILL');
    composer.appendChild(await buildActions(['Send']));
    append(panel, composer, 'FILL');
  }
  return panel;
}

function matrixColor(value) {
  if (value === '✓' || value === 'All') {
    return 'success';
  }
  return value === '—' ? 'mutedText' : 'warning';
}

async function buildMatrix(matrix, deviceKey) {
  const panel = autoLayout(matrix.title, 'VERTICAL', { gap: 0, radius: T.radius.md });
  await fill(panel, 'surface');
  await shadow(panel, 'card');
  panel.clipsContent = true;
  const heading = autoLayout('Heading', 'VERTICAL', { gap: T.spacing.xxs, paddingX: T.spacing.lg, paddingY: T.spacing.md });
  heading.appendChild(await text(matrix.title, 'title', 'primaryDark'));
  if (matrix.legend) {
    heading.appendChild(await text(matrix.legend, 'caption', 'mutedText'));
  }
  append(panel, heading, 'FILL');
  const columnIndexes = deviceKey === 'mobile' ? [matrix.focus || 0] : matrix.columns.map((_, index) => index);
  const header = autoLayout('Header', 'HORIZONTAL', { paddingX: T.spacing.lg, paddingY: 10, gap: T.spacing.md });
  await fill(header, 'surfaceMuted');
  append(header, await text('Permission', 'overline', 'mutedText'), 'FILL');
  for (const index of columnIndexes) {
    append(header, await text(matrix.columns[index], 'overline', 'mutedText'), 'FILL');
  }
  append(panel, header, 'FILL');
  for (const row of matrix.rows) {
    const line = autoLayout('Row', 'HORIZONTAL', { paddingX: T.spacing.lg, paddingY: 12, gap: T.spacing.md, align: 'CENTER' });
    line.strokeTopWeight = 0;
    line.strokeLeftWeight = 0;
    line.strokeRightWeight = 0;
    line.strokeBottomWeight = 1;
    await line.setStrokeStyleIdAsync(paintStyles.border.id);
    append(line, await text(row.label, 'bodyStrong', 'text'), 'FILL');
    for (const index of columnIndexes) {
      append(line, await text(row.values[index], 'bodyStrong', matrixColor(row.values[index])), 'FILL');
    }
    append(panel, line, 'FILL');
  }
  return panel;
}

async function buildToggle(isOn) {
  const track = autoLayout('Toggle', 'HORIZONTAL', { padding: 3, radius: T.radius.pill });
  track.primaryAxisSizingMode = 'FIXED';
  track.resize(40, 22);
  track.primaryAxisAlignItems = isOn ? 'MAX' : 'MIN';
  await fill(track, isOn ? 'primary' : 'border');
  const knob = figma.createEllipse();
  knob.resize(16, 16);
  await fill(knob, 'surface');
  track.appendChild(knob);
  return track;
}

async function buildSettingValue(value) {
  if (value === 'On' || value === 'Off') {
    return buildToggle(value === 'On');
  }
  const pill = autoLayout('Value', 'HORIZONTAL', { paddingX: T.spacing.sm + 2, paddingY: T.spacing.xs, radius: T.radius.sm });
  await fill(pill, 'surfaceMuted');
  await pill.setStrokeStyleIdAsync(paintStyles.border.id);
  pill.strokeWeight = 1;
  pill.appendChild(await text(value, 'label', 'text'));
  return pill;
}

async function buildSettings(settings) {
  const panel = autoLayout(settings.title, 'VERTICAL', { gap: 0, radius: T.radius.md });
  await fill(panel, 'surface');
  await shadow(panel, 'card');
  const heading = autoLayout('Heading', 'VERTICAL', { gap: T.spacing.xxs, paddingX: T.spacing.lg, paddingY: T.spacing.md });
  heading.appendChild(await text(settings.title, 'title', 'primaryDark'));
  if (settings.subtitle) {
    heading.appendChild(await text(settings.subtitle, 'caption', 'mutedText'));
  }
  append(panel, heading, 'FILL');
  for (const item of settings.items) {
    const row = autoLayout(item.label, 'HORIZONTAL', { gap: T.spacing.md, paddingX: T.spacing.lg, paddingY: T.spacing.md, align: 'CENTER' });
    row.strokeTopWeight = 1;
    row.strokeLeftWeight = 0;
    row.strokeRightWeight = 0;
    row.strokeBottomWeight = 0;
    await row.setStrokeStyleIdAsync(paintStyles.border.id);
    const copy = autoLayout('Copy', 'VERTICAL', { gap: T.spacing.xxs });
    append(copy, await text(item.label, 'bodyStrong', 'text'), 'FILL');
    if (item.description) {
      const description = await text(item.description, 'caption', 'mutedText');
      append(copy, description, 'FILL');
      description.textAutoResize = 'HEIGHT';
    }
    append(row, copy, 'FILL');
    row.appendChild(await buildSettingValue(item.value));
    append(panel, row, 'FILL');
  }
  if (settings.footer) {
    const footer = autoLayout('Footer', 'HORIZONTAL', { paddingX: T.spacing.lg, paddingY: T.spacing.md });
    footer.appendChild(await buildActions(settings.footer));
    append(panel, footer, 'FILL');
  }
  return panel;
}

async function buildThemes(themes, deviceKey, width) {
  const columns = COLUMNS[deviceKey];
  const cardWidth = Math.floor((width - T.spacing.md * (columns - 1)) / columns);
  const grid = autoLayout('Themes', 'HORIZONTAL', { gap: T.spacing.md });
  grid.layoutWrap = 'WRAP';
  grid.counterAxisSpacing = T.spacing.md;
  for (const key of themes) {
    const theme = TOKENS.themes[key];
    const palette = resolveTheme(key).color;
    const card = autoLayout(theme.name, 'VERTICAL', { gap: T.spacing.sm, padding: T.spacing.lg, radius: T.radius.md });
    card.resize(cardWidth, 10);
    card.counterAxisSizingMode = 'FIXED';
    card.primaryAxisSizingMode = 'AUTO';
    await fill(card, 'surface');
    await shadow(card, 'card');
    card.appendChild(await text(`${theme.name} Portal`, 'overline', 'gold'));
    card.appendChild(await text(theme.label, 'title', 'primaryDark'));
    const chips = autoLayout('Palette', 'HORIZONTAL', { gap: T.spacing.xs });
    for (const colorKey of ['primaryDark', 'primary', 'gold', 'primaryLight', 'background']) {
      const chip = figma.createRectangle();
      chip.resize(36, 36);
      chip.cornerRadius = T.radius.sm;
      chip.fills = [solidPaint(palette[colorKey].value)];
      chip.strokes = [solidPaint('#000000', 0.08)];
      chips.appendChild(chip);
    }
    card.appendChild(chips);
    const concept = await text(theme.concept, 'caption', 'mutedText');
    append(card, concept, 'FILL');
    concept.textAutoResize = 'HEIGHT';
    grid.appendChild(card);
  }
  return grid;
}

async function renderBlocks(blocks, container, deviceKey, width) {
  const builders = [
    ['hero', (value) => buildHero(value, deviceKey)],
    ['cards', (value) => buildCardGrid(value, deviceKey, width)],
    ['tabs', (value) => buildTabs(value, deviceKey, blocks.activeTab, width)],
    ['themes', (value) => buildThemes(value, deviceKey, width)],
    ['form', (value) => buildForm(value, deviceKey, width)],
    ['profiles', (value) => buildProfiles(value, deviceKey)],
    ['checklist', (value) => buildChecklist(value)],
    ['matrix', (value) => buildMatrix(value, deviceKey)],
    ['settings', (value) => buildSettings(value)],
    ['table', (value) => buildTable(value, deviceKey)],
    ['secondTable', (value) => buildTable(value, deviceKey)],
    ['timeline', (value) => buildTimeline(value)],
    ['conversation', (value) => buildConversation(value)],
    ['plans', (value) => buildPlans(value, deviceKey, width)],
  ];
  for (const [key, build] of builders) {
    if (blocks[key]) {
      const node = await build(blocks[key]);
      append(container, node, key === 'tabs' ? undefined : 'FILL');
    }
  }
}

async function buildScreen(portal, screen, deviceKey) {
  const device = T.device[deviceKey];
  const isLaptop = deviceKey === 'laptop';
  const frame = markGenerated(figma.createFrame());
  frame.name = `${portal.portal} / ${screen.name} / ${titleCase(deviceKey)}`;
  frame.resize(device.width, device.height);
  frame.layoutMode = isLaptop ? 'HORIZONTAL' : 'VERTICAL';
  frame.primaryAxisSizingMode = isLaptop ? 'FIXED' : 'AUTO';
  frame.counterAxisSizingMode = isLaptop ? 'AUTO' : 'FIXED';
  frame.minHeight = device.height;
  frame.clipsContent = true;
  await fill(frame, 'background');

  const padding = deviceKey === 'mobile' ? T.spacing.md : T.spacing.xl;
  const contentWidth = device.width - (isLaptop ? T.layout.sidebarWidth : 0) - padding * 2;

  if (isLaptop) {
    const sidebar = await buildSidebar(portal, screen);
    sidebar.resize(T.layout.sidebarWidth, sidebar.height);
    append(frame, sidebar, 'FIXED', 'FILL');
  } else {
    append(frame, await buildTopBar(portal, screen, deviceKey === 'tablet'), 'FILL');
  }

  const content = autoLayout('Content', 'VERTICAL', { gap: T.spacing.lg, padding });
  append(frame, content, 'FILL', 'HUG');

  const heading = autoLayout('Heading', 'VERTICAL', { gap: T.spacing.xs });
  heading.appendChild(await textileOverline(screen.overline, 'gold'));
  heading.appendChild(await text(screen.title, deviceKey === 'mobile' ? 'displayMedium' : 'displayLarge', 'primaryDark'));
  const subtitle = await text(screen.subtitle, 'body', 'mutedText');
  append(heading, subtitle, 'FILL');
  subtitle.textAutoResize = 'HEIGHT';
  if (screen.actions) {
    heading.appendChild(await buildActions(deviceKey === 'mobile' ? screen.actions.slice(0, 1) : screen.actions));
  }
  append(content, heading, 'FILL');

  if (screen.aside && isLaptop) {
    const columns = autoLayout('Columns', 'HORIZONTAL', { gap: T.spacing.lg, align: 'MIN' });
    append(content, columns, 'FILL');
    const main = autoLayout('Main', 'VERTICAL', { gap: T.spacing.lg });
    append(columns, main, 'FILL');
    const aside = autoLayout('Aside', 'VERTICAL', { gap: T.spacing.lg });
    columns.appendChild(aside);
    aside.resize(ASIDE_WIDTH, aside.height);
    aside.counterAxisSizingMode = 'FIXED';
    await renderBlocks(screen, main, deviceKey, contentWidth - ASIDE_WIDTH - T.spacing.lg);
    await renderBlocks(screen.aside, aside, deviceKey, ASIDE_WIDTH);
  } else {
    await renderBlocks(screen, content, deviceKey, contentWidth);
    if (screen.aside) {
      await renderBlocks(screen.aside, content, deviceKey, contentWidth);
    }
  }

  if (deviceKey === 'mobile') {
    append(frame, await buildBottomBar(portal, screen), 'FILL');
  }

  return frame;
}

async function buildBrickHeading(brick, portal) {
  const heading = autoLayout(`Brick · ${brick}`, 'VERTICAL', { gap: T.spacing.xs, paddingY: T.spacing.lg });
  heading.appendChild(await text(portal.portal.toUpperCase(), 'overline', 'gold'));
  heading.appendChild(await text(brick, 'displayLarge', 'primaryDark'));
  const screens = portal.screens.filter((screen) => screen.brick === brick).map((screen) => screen.name);
  heading.appendChild(await text(`${screens.length} screen${screens.length === 1 ? '' : 's'}: ${screens.join(' · ')}`, 'body', 'mutedText'));
  return heading;
}

async function buildScreens(page) {
  let y = 0;
  let screenCount = 0;

  for (const portal of SCREENS) {
    activateTheme(portal.theme || 'public');
    const board = markGenerated(autoLayout(portal.portal, 'VERTICAL', { gap: T.spacing.xxl }));

    let brick = null;
    for (const screen of portal.screens) {
      if (screen.brick && screen.brick !== brick) {
        brick = screen.brick;
        board.appendChild(await buildBrickHeading(brick, portal));
      }
      const row = autoLayout(screen.name, 'HORIZONTAL', { gap: 120, align: 'MIN' });
      for (const deviceKey of DEVICES) {
        const frame = await buildScreen(portal, screen, deviceKey);
        row.appendChild(frame);
        screenCount += 1;
      }
      board.appendChild(row);
    }

    const section = await placeInSection(page, `${portal.portal} · ${portal.users}`, 0, y, board);
    section.name = `${portal.portal} · ${THEME.label} · ${portal.users}`;
    y += section.height + 200;
  }

  return screenCount;
}

async function generate() {
  RUN_MODE = ['light', 'dark'].indexOf(figma.command) >= 0 ? figma.command : 'all';
  figma.notify(`Building Matrimony design system (${RUN_MODE === 'all' ? 'light and dark' : `${RUN_MODE} only`})…`, { timeout: 2000 });
  await removeGeneratedStyles();
  registerExperienceThemes();
  const themeKeys = Object.keys(TOKENS.themes).filter((key) => isInRun(TOKENS.themes[key].mode));
  for (const key of themeKeys) {
    activateTheme(key);
    await loadFonts();
    createStyles();
    createVariables();
  }

  const pages = [];
  for (let index = 0; index < PAGE_NAMES.length; index += 1) {
    const page = await getOrCreatePage(PAGE_NAMES[index], index);
    await clearGeneratedNodes(page);
    pages.push(page);
  }

  await figma.setCurrentPageAsync(pages[0]);
  let x = rightEdgeOf(pages[0]);
  for (const key of themeKeys) {
    activateTheme(key);
    x = await buildFoundations(pages[0], x);
  }
  await figma.setCurrentPageAsync(pages[1]);
  x = rightEdgeOf(pages[1]);
  for (const key of themeKeys) {
    activateTheme(key);
    x = await buildComponents(pages[1], x);
  }
  await figma.setCurrentPageAsync(pages[2]);
  const screenCount = (RUN_MODE === 'dark' ? 0 : await buildScreens(pages[2])) + await buildExperiences(pages[2]);

  figma.viewport.scrollAndZoomIntoView(pages[2].children.filter(isGenerated));
  const wiring = WIRING_FAILURES.length ? ` ${WIRING_FAILURES.length} prototype links skipped, first: ${WIRING_FAILURES[0]}` : ' All prototype links wired.';
  figma.closePlugin(`Matrimony (${RUN_MODE === 'all' ? 'light and dark' : `${RUN_MODE} only`}): ${themeKeys.length} themes, ${screenCount} screens.${wiring}`);
}

generate().catch((error) => {
  figma.closePlugin(`Design generation failed: ${error.message}`);
});
