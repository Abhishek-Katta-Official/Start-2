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

const fonts = {};
const paintStyles = {};
const textStyles = {};
const effectStyles = {};
const components = {};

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

function markGenerated(node) {
  node.setPluginData(GENERATED_KEY, 'generated');
  return node;
}

function isGenerated(item) {
  return item.getPluginData(GENERATED_KEY) === 'generated';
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
  for (const key of Object.keys(TOKENS.typography)) {
    const spec = TOKENS.typography[key];
    fonts[key] = await resolveFont(TOKENS.font[spec.font].family, spec.weight);
  }
}

async function removeGeneratedStyles() {
  const styleGroups = [
    await figma.getLocalPaintStylesAsync(),
    await figma.getLocalTextStylesAsync(),
    await figma.getLocalEffectStylesAsync(),
  ];

  styleGroups.forEach((styles) => styles.filter(isGenerated).forEach((style) => style.remove()));

  try {
    const collections = await figma.variables.getLocalVariableCollectionsAsync();
    collections.filter((collection) => collection.name === TOKENS.name).forEach((collection) => collection.remove());
  } catch (error) {
    figma.notify('Variables are not available on this plan; styles are still created.');
  }
}

function titleCase(key) {
  return key.replace(/([A-Z])/g, ' $1').replace(/^./, (letter) => letter.toUpperCase());
}

function createStyles() {
  Object.keys(TOKENS.color).forEach((key) => {
    const style = markGenerated(figma.createPaintStyle());
    style.name = `Color/${titleCase(key)}`;
    style.description = TOKENS.color[key].description;
    style.paints = [solidPaint(TOKENS.color[key].value)];
    paintStyles[key] = style;
  });

  Object.keys(TOKENS.gradient).forEach((key) => {
    const style = markGenerated(figma.createPaintStyle());
    style.name = `Gradient/${titleCase(key)}`;
    style.paints = [gradientPaint(TOKENS.gradient[key])];
    paintStyles[`gradient${titleCase(key)}`] = style;
  });

  Object.keys(TOKENS.typography).forEach((key) => {
    const spec = TOKENS.typography[key];
    const style = markGenerated(figma.createTextStyle());
    style.name = `Type/${titleCase(key)}`;
    style.fontName = fonts[key];
    style.fontSize = spec.size;
    style.lineHeight = { unit: 'PIXELS', value: spec.lineHeight };
    style.letterSpacing = { unit: 'PIXELS', value: spec.letterSpacing };
    if (key === 'overline') {
      style.textCase = 'UPPER';
    }
    textStyles[key] = style;
  });

  Object.keys(TOKENS.shadow).forEach((key) => {
    const spec = TOKENS.shadow[key];
    const rgb = hexToRgb(spec.color);
    const style = markGenerated(figma.createEffectStyle());
    style.name = `Shadow/${titleCase(key)}`;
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
    const collection = figma.variables.createVariableCollection(TOKENS.name);
    const modeId = collection.modes[0].modeId;
    collection.renameMode(modeId, 'Light');

    Object.keys(TOKENS.color).forEach((key) => {
      const variable = figma.variables.createVariable(`color/${key}`, collection, 'COLOR');
      const rgb = hexToRgb(TOKENS.color[key].value);
      variable.setValueForMode(modeId, { r: rgb.r, g: rgb.g, b: rgb.b, a: 1 });
    });

    [['spacing', TOKENS.spacing], ['radius', TOKENS.radius]].forEach(([group, values]) => {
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
  page.children.filter(isGenerated).forEach((node) => node.remove());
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
  frame.itemSpacing = settings.gap === undefined ? TOKENS.spacing.sm : settings.gap;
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
    component.paddingLeft = TOKENS.spacing.lg;
    component.paddingRight = TOKENS.spacing.lg;
    component.paddingTop = 12;
    component.paddingBottom = 12;
    component.cornerRadius = TOKENS.radius.pill;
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
    component.cornerRadius = TOKENS.radius.pill;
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
  component.itemSpacing = TOKENS.spacing.sm;
  component.paddingLeft = TOKENS.spacing.lg;
  component.paddingRight = TOKENS.spacing.lg;
  component.paddingTop = TOKENS.spacing.lg;
  component.paddingBottom = TOKENS.spacing.lg;
  component.cornerRadius = TOKENS.radius.md;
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
  component.itemSpacing = TOKENS.spacing.md;
  component.paddingLeft = TOKENS.spacing.lg;
  component.paddingRight = TOKENS.spacing.lg;
  component.paddingTop = TOKENS.spacing.lg;
  component.paddingBottom = TOKENS.spacing.lg;
  component.cornerRadius = TOKENS.radius.lg;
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

  const details = autoLayout('Details', 'VERTICAL', { gap: TOKENS.spacing.xs });
  append(component, details, 'FILL');
  const name = await text('Name', 'headline', 'text');
  name.name = 'Name';
  const meta = await text('Age · City · Profession', 'body', 'mutedText');
  meta.name = 'Meta';
  const match = await text('90% match', 'bodyStrong', 'gold');
  match.name = 'Match';
  [name, meta, match].forEach((node) => append(details, node, 'FILL'));

  const badges = autoLayout('Badges', 'HORIZONTAL', { gap: TOKENS.spacing.xs });
  badges.appendChild(badgeSet.children[0].createInstance());
  badges.appendChild(badgeSet.children[1].createInstance());
  details.appendChild(badges);

  const actions = autoLayout('Actions', 'VERTICAL', { gap: TOKENS.spacing.xs, align: 'MAX' });
  const sendInterest = buttonSet.children[0].createInstance();
  await setInstanceText(sendInterest, 'Label', 'Send interest');
  const shortlist = buttonSet.children[3].createInstance();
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
    component.itemSpacing = TOKENS.spacing.sm;
    component.counterAxisAlignItems = 'CENTER';
    component.paddingLeft = TOKENS.spacing.md;
    component.paddingRight = TOKENS.spacing.md;
    component.paddingTop = 10;
    component.paddingBottom = 10;
    component.cornerRadius = TOKENS.radius.sm;
    component.fills = state === 'Active' ? [solidPaint('#FFFFFF', 0.08)] : [];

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

    const label = await text('Navigation', 'bodyStrong', state === 'Active' ? 'goldLight' : 'onPrimary');
    label.name = 'Label';
    label.opacity = state === 'Active' ? 1 : 0.78;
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
  component.itemSpacing = TOKENS.spacing.xs;
  component.fills = [];

  const label = await text('Label', 'label', 'mutedText');
  label.name = 'Label';
  append(component, label, 'FILL');

  const field = autoLayout('Field', 'HORIZONTAL', { paddingX: TOKENS.spacing.md, paddingY: 12, radius: TOKENS.radius.sm });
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
  section.name = name;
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

async function buildFoundations(page) {
  const colors = autoLayout('Colors', 'HORIZONTAL', { gap: TOKENS.spacing.md });
  colors.layoutWrap = 'WRAP';
  colors.resize(1180, 10);
  colors.primaryAxisSizingMode = 'FIXED';
  colors.counterAxisSizingMode = 'AUTO';
  colors.counterAxisSpacing = TOKENS.spacing.md;

  for (const key of Object.keys(TOKENS.color).concat(['gradientHero', 'gradientGold'])) {
    const swatch = autoLayout(key, 'VERTICAL', { gap: TOKENS.spacing.xs, padding: TOKENS.spacing.sm, radius: TOKENS.radius.md });
    await fill(swatch, 'surface');
    await shadow(swatch, 'card');
    const chip = figma.createRectangle();
    chip.resize(160, 88);
    chip.cornerRadius = TOKENS.radius.sm;
    await fill(chip, key);
    swatch.appendChild(chip);
    swatch.appendChild(await text(titleCase(key.replace('gradient', ''))
      + (key.indexOf('gradient') === 0 ? ' gradient' : ''), 'bodyStrong', 'text'));
    const hex = key.indexOf('gradient') === 0
      ? `${TOKENS.gradient[key.replace('gradient', '').toLowerCase()].from} → ${TOKENS.gradient[key.replace('gradient', '').toLowerCase()].to}`
      : TOKENS.color[key].value;
    swatch.appendChild(await text(hex, 'caption', 'mutedText'));
    colors.appendChild(swatch);
  }

  const typography = autoLayout('Typography', 'VERTICAL', { gap: TOKENS.spacing.lg });
  for (const key of Object.keys(TOKENS.typography)) {
    const spec = TOKENS.typography[key];
    const row = autoLayout(key, 'HORIZONTAL', { gap: TOKENS.spacing.xl, align: 'CENTER' });
    const meta = await text(`${titleCase(key)} · ${TOKENS.font[spec.font].family} ${spec.weight} · ${spec.size}/${spec.lineHeight}`, 'caption', 'mutedText');
    meta.resize(320, meta.height);
    meta.textAutoResize = 'HEIGHT';
    row.appendChild(meta);
    row.appendChild(await text('Find a partner who shares your values', key, key.indexOf('display') === 0 ? 'primaryDark' : 'text'));
    typography.appendChild(row);
  }

  const scales = autoLayout('Spacing, radius and shadows', 'HORIZONTAL', { gap: TOKENS.spacing.xxl });
  const spacing = autoLayout('Spacing', 'VERTICAL', { gap: TOKENS.spacing.sm });
  for (const key of Object.keys(TOKENS.spacing)) {
    const row = autoLayout(key, 'HORIZONTAL', { gap: TOKENS.spacing.md, align: 'CENTER' });
    const bar = figma.createRectangle();
    bar.resize(Math.max(TOKENS.spacing[key] * 4, 2), 12);
    bar.cornerRadius = 2;
    await fill(bar, 'gold');
    row.appendChild(bar);
    row.appendChild(await text(`${key} · ${TOKENS.spacing[key]}px`, 'caption', 'mutedText'));
    spacing.appendChild(row);
  }
  scales.appendChild(spacing);

  const radius = autoLayout('Radius', 'HORIZONTAL', { gap: TOKENS.spacing.md });
  for (const key of Object.keys(TOKENS.radius)) {
    const tile = autoLayout(key, 'VERTICAL', { gap: TOKENS.spacing.xs, align: 'CENTER' });
    const shape = figma.createRectangle();
    shape.resize(88, 88);
    shape.cornerRadius = Math.min(TOKENS.radius[key], 44);
    await fill(shape, 'primaryLight');
    tile.appendChild(shape);
    tile.appendChild(await text(`${key} · ${TOKENS.radius[key]}`, 'caption', 'mutedText'));
    radius.appendChild(tile);
  }
  scales.appendChild(radius);

  const shadows = autoLayout('Shadows', 'HORIZONTAL', { gap: TOKENS.spacing.xl });
  for (const key of Object.keys(TOKENS.shadow)) {
    const tile = autoLayout(key, 'VERTICAL', { padding: TOKENS.spacing.lg, radius: TOKENS.radius.md });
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
  for (const [name, content] of [['Colors', colors], ['Typography', typography], ['Spacing · Radius · Shadows', scales]]) {
    const section = await placeInSection(page, name, 0, y, markGenerated(content));
    y += section.height + 120;
  }
}

async function buildComponents(page) {
  const buttonSet = figma.combineAsVariants(await createButtonComponents(), page);
  buttonSet.name = 'Button';
  const badgeSet = figma.combineAsVariants(await createBadgeComponents(), page);
  badgeSet.name = 'Badge';
  const navSet = figma.combineAsVariants(await createNavItemComponents(), page);
  navSet.name = 'Nav Item';
  [buttonSet, badgeSet, navSet].forEach((set) => {
    set.layoutMode = 'HORIZONTAL';
    set.itemSpacing = TOKENS.spacing.md;
    set.paddingLeft = TOKENS.spacing.lg;
    set.paddingRight = TOKENS.spacing.lg;
    set.paddingTop = TOKENS.spacing.lg;
    set.paddingBottom = TOKENS.spacing.lg;
    set.primaryAxisSizingMode = 'AUTO';
    set.counterAxisSizingMode = 'AUTO';
  });
  await fill(navSet, 'primaryDark');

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
  for (const [name, nodes] of groups) {
    const holder = markGenerated(autoLayout(name, 'HORIZONTAL', { gap: TOKENS.spacing.xl, align: 'MIN' }));
    nodes.forEach((node) => holder.appendChild(node));
    const section = await placeInSection(page, name, 0, y, holder);
    y += section.height + 120;
  }
}

function variant(set, property, value) {
  return set.children.find((child) => child.name === `${property}=${value}`) || set.children[0];
}

async function buildSidebar(portal, screen) {
  const sidebar = autoLayout('Sidebar', 'VERTICAL', { gap: TOKENS.spacing.xs, paddingX: TOKENS.spacing.md, paddingY: TOKENS.spacing.xl });
  await fill(sidebar, 'gradientHero');
  sidebar.appendChild(await text('Matrimony', 'headline', 'onPrimary'));
  const portalLabel = await text(portal.portal, 'overline', 'gold');
  sidebar.appendChild(portalLabel);
  const spacer = figma.createFrame();
  spacer.resize(10, TOKENS.spacing.lg);
  spacer.fills = [];
  sidebar.appendChild(spacer);

  for (const label of portal.navigation) {
    const item = variant(components.nav, 'State', label === screen.name ? 'Active' : 'Default').createInstance();
    await setInstanceText(item, 'Label', label);
    sidebar.appendChild(item);
  }

  return sidebar;
}

async function buildTopBar(portal, screen, showLinks) {
  const bar = autoLayout('Top Bar', 'HORIZONTAL', { gap: TOKENS.spacing.lg, paddingX: TOKENS.spacing.lg, paddingY: TOKENS.spacing.md, align: 'CENTER' });
  await fill(bar, 'gradientHero');
  const brand = autoLayout('Brand', 'VERTICAL', { gap: 0 });
  brand.appendChild(await text('Matrimony', 'title', 'onPrimary'));
  brand.appendChild(await text(portal.portal, 'overline', 'gold'));
  bar.appendChild(brand);

  if (showLinks) {
    const links = autoLayout('Links', 'HORIZONTAL', { gap: TOKENS.spacing.lg });
    for (const label of portal.navigation) {
      const link = await text(label, 'bodyStrong', label === screen.name ? 'goldLight' : 'onPrimary');
      link.opacity = label === screen.name ? 1 : 0.78;
      if (label === screen.name) {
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
  const bar = autoLayout('Bottom Bar', 'HORIZONTAL', { paddingY: TOKENS.spacing.sm });
  await fill(bar, 'surface');
  await shadow(bar, 'raised');

  for (const label of portal.navigation) {
    const tab = autoLayout(label, 'VERTICAL', { gap: TOKENS.spacing.xxs, paddingY: TOKENS.spacing.xs, align: 'CENTER' });
    const dot = figma.createEllipse();
    dot.resize(6, 6);
    if (label === screen.name) {
      await fill(dot, 'gold');
    } else {
      dot.fills = [];
    }
    tab.appendChild(dot);
    tab.appendChild(await text(label, 'caption', label === screen.name ? 'primary' : 'mutedText'));
    append(bar, tab, 'FILL');
  }

  return bar;
}

async function buildHero(hero, deviceKey) {
  const banner = autoLayout('Hero', 'VERTICAL', { gap: TOKENS.spacing.md, padding: deviceKey === 'mobile' ? TOKENS.spacing.lg : TOKENS.spacing.xxl, radius: TOKENS.radius.lg });
  await fill(banner, 'gradientHero');
  await shadow(banner, 'raised');
  banner.appendChild(await text(hero.overline, 'overline', 'gold'));
  const title = await text(hero.title, deviceKey === 'mobile' ? 'displayMedium' : 'displayLarge', 'onPrimary');
  append(banner, title, 'FILL');
  title.textAutoResize = 'HEIGHT';
  const body = await text(hero.body, 'body', 'goldLight');
  append(banner, body, 'FILL');
  body.textAutoResize = 'HEIGHT';

  const actions = autoLayout('Actions', 'HORIZONTAL', { gap: TOKENS.spacing.sm });
  const primary = variant(components.button, 'Variant', 'Gold').createInstance();
  await setInstanceText(primary, 'Label', hero.primary);
  const secondary = variant(components.button, 'Variant', 'Secondary').createInstance();
  await setInstanceText(secondary, 'Label', hero.secondary);
  actions.appendChild(primary);
  actions.appendChild(secondary);
  banner.appendChild(actions);
  return banner;
}

async function buildCardGrid(cards, deviceKey, contentWidth) {
  const columns = COLUMNS[deviceKey];
  const cardWidth = Math.floor((contentWidth - TOKENS.spacing.md * (columns - 1)) / columns);
  const grid = autoLayout('Cards', 'HORIZONTAL', { gap: TOKENS.spacing.md });
  grid.layoutWrap = 'WRAP';
  grid.counterAxisSpacing = TOKENS.spacing.md;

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
  const list = autoLayout('Profiles', 'VERTICAL', { gap: TOKENS.spacing.md });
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
  if (['overdue', 'rejected', 'needs information'].indexOf(value) >= 0) {
    return 'danger';
  }
  return 'warning';
}

async function buildTable(table, deviceKey) {
  const panel = autoLayout(table.title, 'VERTICAL', { gap: 0, radius: TOKENS.radius.md });
  await fill(panel, 'surface');
  await shadow(panel, 'card');
  panel.clipsContent = true;

  const heading = autoLayout('Heading', 'HORIZONTAL', { paddingX: TOKENS.spacing.lg, paddingY: TOKENS.spacing.md });
  heading.appendChild(await text(table.title, 'title', 'primaryDark'));
  append(panel, heading, 'FILL');

  const columns = deviceKey === 'mobile' ? [0, table.columns.length - 1] : table.columns.map((_, index) => index);
  const header = autoLayout('Header', 'HORIZONTAL', { paddingX: TOKENS.spacing.lg, paddingY: 10, gap: TOKENS.spacing.md });
  await fill(header, 'surfaceMuted');
  for (const index of columns) {
    append(header, await text(table.columns[index], 'overline', 'mutedText'), 'FILL');
  }
  append(panel, header, 'FILL');

  for (const row of table.rows) {
    const line = autoLayout('Row', 'HORIZONTAL', { paddingX: TOKENS.spacing.lg, paddingY: 14, gap: TOKENS.spacing.md, align: 'CENTER' });
    line.strokeBottomWeight = 1;
    line.strokeTopWeight = 0;
    line.strokeLeftWeight = 0;
    line.strokeRightWeight = 0;
    await line.setStrokeStyleIdAsync(paintStyles.border.id);
    for (const index of columns) {
      const isStatus = index === table.columns.length - 1;
      if (isStatus) {
        const pill = autoLayout('Status', 'HORIZONTAL', { paddingX: 10, paddingY: 4, radius: TOKENS.radius.pill });
        pill.fills = [solidPaint(TOKENS.color[statusColor(row[index])].value, 0.12)];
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
  const panel = autoLayout(checklist.title, 'VERTICAL', { gap: TOKENS.spacing.sm, padding: TOKENS.spacing.lg, radius: TOKENS.radius.md });
  await fill(panel, 'surface');
  await shadow(panel, 'card');
  panel.appendChild(await text(checklist.title, 'title', 'primaryDark'));

  for (const item of checklist.items) {
    const row = autoLayout(item.label, 'HORIZONTAL', { gap: TOKENS.spacing.md, paddingY: 6, align: 'CENTER' });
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
  const width = Math.floor((contentWidth - TOKENS.spacing.md * (columns - 1)) / columns);
  const grid = autoLayout('Plans', 'HORIZONTAL', { gap: TOKENS.spacing.md });
  grid.layoutWrap = 'WRAP';
  grid.counterAxisSpacing = TOKENS.spacing.md;

  for (const plan of plans) {
    const isFeatured = plan.name === 'Premium';
    const isLuxury = plan.name.indexOf('Luxury') >= 0;
    const card = autoLayout(plan.name, 'VERTICAL', { gap: TOKENS.spacing.sm, padding: TOKENS.spacing.lg, radius: TOKENS.radius.lg });
    card.resize(width, 10);
    card.counterAxisSizingMode = 'FIXED';
    card.primaryAxisSizingMode = 'AUTO';
    await fill(card, isLuxury ? 'gradientHero' : 'surface');
    await shadow(card, isFeatured ? 'raised' : 'card');
    if (isFeatured) {
      await card.setStrokeStyleIdAsync(paintStyles.gold.id);
      card.strokeWeight = 2;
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

async function buildScreen(portal, screen, deviceKey) {
  const device = TOKENS.device[deviceKey];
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

  const padding = deviceKey === 'mobile' ? TOKENS.spacing.md : TOKENS.spacing.xl;
  const contentWidth = device.width - (isLaptop ? TOKENS.layout.sidebarWidth : 0) - padding * 2;

  if (isLaptop) {
    const sidebar = await buildSidebar(portal, screen);
    sidebar.resize(TOKENS.layout.sidebarWidth, sidebar.height);
    append(frame, sidebar, 'FIXED', 'FILL');
  } else {
    append(frame, await buildTopBar(portal, screen, deviceKey === 'tablet'), 'FILL');
  }

  const content = autoLayout('Content', 'VERTICAL', { gap: TOKENS.spacing.lg, padding });
  append(frame, content, 'FILL', 'HUG');

  const heading = autoLayout('Heading', 'VERTICAL', { gap: TOKENS.spacing.xs });
  heading.appendChild(await text(screen.overline, 'overline', 'gold'));
  heading.appendChild(await text(screen.title, deviceKey === 'mobile' ? 'displayMedium' : 'displayLarge', 'primaryDark'));
  const subtitle = await text(screen.subtitle, 'body', 'mutedText');
  append(heading, subtitle, 'FILL');
  subtitle.textAutoResize = 'HEIGHT';
  append(content, heading, 'FILL');

  if (screen.hero) {
    append(content, await buildHero(screen.hero, deviceKey), 'FILL');
  }
  if (screen.cards) {
    append(content, await buildCardGrid(screen.cards, deviceKey, contentWidth), 'FILL');
  }
  if (screen.profiles) {
    append(content, await buildProfiles(screen.profiles, deviceKey), 'FILL');
  }
  if (screen.checklist) {
    append(content, await buildChecklist(screen.checklist), 'FILL');
  }
  if (screen.table) {
    append(content, await buildTable(screen.table, deviceKey), 'FILL');
  }
  if (screen.plans) {
    append(content, await buildPlans(screen.plans, deviceKey, contentWidth), 'FILL');
  }

  if (deviceKey === 'mobile') {
    append(frame, await buildBottomBar(portal, screen), 'FILL');
  }

  return frame;
}

async function buildScreens(page) {
  let y = 0;
  let screenCount = 0;

  for (const portal of SCREENS) {
    const board = markGenerated(autoLayout(portal.portal, 'VERTICAL', { gap: TOKENS.spacing.xxl }));

    for (const screen of portal.screens) {
      const row = autoLayout(screen.name, 'HORIZONTAL', { gap: 120, align: 'MIN' });
      for (const deviceKey of DEVICES) {
        const frame = await buildScreen(portal, screen, deviceKey);
        row.appendChild(frame);
        screenCount += 1;
      }
      board.appendChild(row);
    }

    const section = await placeInSection(page, `${portal.portal} · ${portal.users}`, 0, y, board);
    y += section.height + 200;
  }

  return screenCount;
}

async function generate() {
  figma.notify('Building Matrimony Premium design system…', { timeout: 2000 });
  await loadFonts();
  await removeGeneratedStyles();
  createStyles();
  createVariables();

  const pages = [];
  for (let index = 0; index < PAGE_NAMES.length; index += 1) {
    const page = await getOrCreatePage(PAGE_NAMES[index], index);
    await clearGeneratedNodes(page);
    pages.push(page);
  }

  await figma.setCurrentPageAsync(pages[0]);
  await buildFoundations(pages[0]);
  await figma.setCurrentPageAsync(pages[1]);
  await buildComponents(pages[1]);
  await figma.setCurrentPageAsync(pages[2]);
  const screenCount = await buildScreens(pages[2]);

  figma.viewport.scrollAndZoomIntoView(pages[2].children.filter(isGenerated));
  figma.closePlugin(`Matrimony Premium: ${Object.keys(paintStyles).length} colors, ${Object.keys(textStyles).length} text styles, 6 components, ${screenCount} screens.`);
}

generate().catch((error) => {
  figma.closePlugin(`Design generation failed: ${error.message}`);
});
