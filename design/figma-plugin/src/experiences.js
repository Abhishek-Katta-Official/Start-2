const EXPERIENCE_CLIPS = ['Tropical ceremony at sunset', 'Elegant garden celebration', 'Drone view over the aisle'];
const PROFILE_FACTS = [['City', 'Hyderabad'], ['Profession', 'Architect'], ['Education', 'M.Arch'], ['Religion', 'Hindu'], ['Mother tongue', 'Telugu'], ['Height', '165 cm']];
const PROFILE_SECTIONS = [
  ['Personal', [['Date of birth', '12 Mar 1997'], ['Marital status', 'Never married'], ['Diet', 'Vegetarian']]],
  ['Family', [['Father', 'Retired professor'], ['Mother', 'Homemaker'], ['Family values', 'Moderate']]],
  ['Career', [['Employer', 'Studio Arka'], ['Work city', 'Hyderabad'], ['Income', 'On request']]],
];

function experienceThemeKey(key) {
  return `experience${key.charAt(0).toUpperCase()}${key.slice(1)}`;
}

function structureOf(experienceKey) {
  const experience = TOKENS.experiences[experienceKey];
  return experience && experience.structure ? experience.structure : experienceKey;
}

function darkOverridesFor(key, experience) {
  const dark = TOKENS.modes.dark;
  const own = dark.experiences[key] || {};
  return {
    color: Object.assign({}, experience.overrides.color, dark.public.color, own.color),
    gradient: Object.assign({}, experience.overrides.gradient, dark.public.gradient, own.gradient),
    radius: experience.overrides.radius,
    shadow: Object.assign({}, experience.overrides.shadow, dark.public.shadow, own.shadow),
  };
}

function addDarkExperiences() {
  if (!TOKENS.modes || !TOKENS.modes.dark) return;
  Object.keys(TOKENS.experiences).filter((key) => !TOKENS.experiences[key].mode).forEach((key) => {
    const experience = TOKENS.experiences[key];
    TOKENS.experiences[`${key}Dark`] = Object.assign({}, experience, {
      name: `${experience.name} Dark`,
      label: `${experience.label} · Dark`,
      structure: key,
      mode: 'dark',
      drawsScreens: TOKENS.modes.dark.drawScreensFor.indexOf(key) >= 0,
      overrides: darkOverridesFor(key, experience),
    });
  });
}

function registerExperienceThemes() {
  addDarkExperiences();
  Object.keys(TOKENS.experiences || {}).forEach((key) => {
    const experience = TOKENS.experiences[key];
    TOKENS.themes[experienceThemeKey(key)] = {
      name: `${experience.name} Experience`,
      label: experience.label,
      navigation: experience.navigation,
      concept: experience.concept,
      specimen: experience.specimen || 'Where families find their perfect match',
      overrides: experience.overrides,
      textile: experience.textile !== false,
      mode: experience.mode || 'light',
      structure: experience.structure || key,
    };
  });
}

function onMedia(colorKey) {
  if (THEME.mode !== 'dark') return colorKey;
  return colorKey === 'goldLight' ? 'primary' : 'primaryDark';
}

function place(parent, node, x, y) {
  parent.appendChild(node);
  node.x = x;
  node.y = y;
  return node;
}

function plainFrame(name, width, height) {
  const frame = markGenerated(figma.createFrame());
  frame.name = name;
  frame.resize(width, height);
  frame.clipsContent = true;
  return frame;
}

async function wrappedText(content, styleKey, colorKey, width) {
  const node = await text(content, styleKey, colorKey);
  node.resize(width, node.height);
  node.textAutoResize = 'HEIGHT';
  return node;
}

function videoPaints(clipIndex, shade) {
  const palettes = [
    ['#1E3B2C', '#C9824F', '#F2CF9B'],
    ['#2F4A2A', '#9DB57A', '#F4E9D2'],
    ['#163A4A', '#5FA3A8', '#F1D7A8'],
  ];
  const stops = palettes[clipIndex % palettes.length].map((hex, index) => {
    const rgb = hexToRgb(hex);
    return { position: index / 2, color: { r: rgb.r, g: rgb.g, b: rgb.b, a: 1 } };
  });
  return [
    { type: 'GRADIENT_LINEAR', gradientTransform: [[0, 1, 0], [-1, 0, 1]], gradientStops: stops },
    solidPaint('#0B0806', shade),
  ];
}

async function buildVideoBackdrop(width, height, clipIndex, shade) {
  const video = plainFrame('Background video · loops · clips rotate at random', width, height);
  video.fills = videoPaints(clipIndex, shade);
  const badge = autoLayout('Video note', 'HORIZONTAL', { gap: T.spacing.xs, paddingX: T.spacing.sm, paddingY: T.spacing.xs, radius: T.radius.pill });
  badge.fills = [solidPaint('#000000', 0.35)];
  badge.appendChild(await text(`▶  ${EXPERIENCE_CLIPS[clipIndex % EXPERIENCE_CLIPS.length]} · 1 of 3 · muted loop`, 'caption', onMedia('onPrimary')));
  place(video, badge, 24, height - 56);
  return video;
}

async function buildSignInField(label, value) {
  const group = autoLayout(label, 'VERTICAL', { gap: T.spacing.xs });
  group.appendChild(await text(label, 'label', 'mutedText'));
  const box = autoLayout('Field', 'HORIZONTAL', { paddingX: T.spacing.md, paddingY: 12, radius: T.radius.sm });
  await fill(box, 'background');
  await box.setStrokeStyleIdAsync(paintStyles.border.id);
  box.strokeWeight = 1;
  box.appendChild(await text(value, 'body', 'text'));
  append(group, box, 'FILL');
  return group;
}

async function buildButton(variantName, label) {
  const button = variant(components.button, 'Variant', variantName).createInstance();
  await setInstanceText(button, 'Label', label);
  return button;
}

async function buildSignInCard(width, opacity) {
  const card = autoLayout('Sign in card', 'VERTICAL', { gap: T.spacing.md, padding: T.spacing.lg, radius: T.radius.md });
  card.resize(width, 10);
  card.counterAxisSizingMode = 'FIXED';
  card.primaryAxisSizingMode = 'AUTO';
  card.fills = [solidPaint(T.color.surface.value, opacity)];
  await card.setStrokeStyleIdAsync(paintStyles.gold.id);
  card.strokeWeight = 1;
  await shadow(card, 'raised');
  addIkatBand(card, width - T.spacing.lg * 2, 8);
  append(card, named(await wrappedText('Welcome back', 'headline', 'primaryDark', width - T.spacing.lg * 2), 'Card title'), 'FILL');
  append(card, named(await wrappedText('Sign in with a one-time code or your email and password.', 'body', 'mutedText', width - T.spacing.lg * 2), 'Card purpose'), 'FILL');
  const tabs = autoLayout('Tabs', 'HORIZONTAL', { gap: T.spacing.lg });
  const active = await text('Mobile code', 'bodyStrong', 'primary');
  active.textDecoration = 'UNDERLINE';
  tabs.appendChild(active);
  tabs.appendChild(await text('Email and password', 'bodyStrong', 'mutedText'));
  card.appendChild(tabs);
  append(card, await buildSignInField('Mobile number', '+91 98480 12345'), 'FILL');
  append(card, named(await buildButton('Primary', 'Send code'), 'go:/matches'), 'FILL');
  card.appendChild(await text('New here?  Create an account  ·  Visit a bureau', 'caption', 'mutedText'));
  addJaaliCorner(card, 96, 'indigo', 0.08);
  return card;
}

async function buildHeroCopy(width, align, onDark) {
  const copy = autoLayout('Hero copy', 'VERTICAL', { gap: T.spacing.md, align: align === 'CENTER' ? 'CENTER' : 'MIN' });
  copy.appendChild(await text('TRUSTED BY FAMILIES', 'overline', 'gold'));
  copy.appendChild(await text('◇  ◆  ◇', 'title', 'gold'));
  const title = await wrappedText('Where families find their perfect match', 'displayLarge', onDark ? onMedia('onPrimary') : 'primaryDark', width);
  title.textAlignHorizontal = align === 'CENTER' ? 'CENTER' : 'LEFT';
  append(copy, title, 'FILL');
  const body = await wrappedText('Verified profiles with photos, privacy you control, and matchmakers whenever you want them.', 'body', onDark ? onMedia('goldLight') : 'mutedText', width);
  body.textAlignHorizontal = align === 'CENTER' ? 'CENTER' : 'LEFT';
  append(copy, body, 'FILL');
  const actions = autoLayout('Actions', 'HORIZONTAL', { gap: T.spacing.sm });
  actions.appendChild(await buildButton('Gold', 'Begin your journey'));
  actions.appendChild(await buildButton('Secondary', 'Visit a bureau'));
  copy.appendChild(actions);
  return copy;
}

async function buildMenuSeal() {
  const seal = autoLayout('menu', 'HORIZONTAL', { gap: T.spacing.sm, paddingX: T.spacing.md, paddingY: T.spacing.sm, radius: T.radius.pill, align: 'CENTER' });
  seal.fills = [solidPaint(T.color.surface.value, 0.92)];
  await seal.setStrokeStyleIdAsync(paintStyles.border.id);
  seal.strokeWeight = 1;
  seal.appendChild(await text('☰', 'title', 'text'));
  seal.appendChild(await text(THEME.label, 'title', 'text'));
  return seal;
}

async function buildGlassTopBar(width, onDark) {
  const bar = autoLayout('Glass top bar', 'HORIZONTAL', { gap: T.spacing.xl, paddingX: T.spacing.xl, paddingY: T.spacing.md, align: 'CENTER' });
  bar.resize(width, 72);
  bar.counterAxisSizingMode = 'FIXED';
  bar.primaryAxisSizingMode = 'FIXED';
  bar.primaryAxisAlignItems = 'SPACE_BETWEEN';
  bar.fills = [solidPaint(onDark ? '#FFFFFF' : T.color.surface.value, onDark ? 0.14 : 0.92)];
  bar.appendChild(await text(THEME.label, 'title', onDark ? onMedia('onPrimary') : 'primaryDark'));
  const links = autoLayout('Menu', 'HORIZONTAL', { gap: T.spacing.lg });
  for (const [label, route] of [['Discover', '/'], ['Plans', '/plans'], ['Bureau', '/bureau'], ['Menu ▾', null]]) {
    links.appendChild(named(await text(label, 'bodyStrong', onDark ? onMedia('onPrimary') : 'text'), route ? `nav:${route}|${label}` : 'menu'));
  }
  bar.appendChild(links);
  bar.appendChild(named(await buildButton('Gold', 'Sign in'), 'nav:/sign-in|Sign in'));
  return bar;
}

async function buildEditorialTabs(width, active) {
  const header = autoLayout('Editorial header', 'VERTICAL', { gap: T.spacing.sm, paddingY: T.spacing.lg, align: 'CENTER' });
  header.resize(width, 10);
  header.counterAxisSizingMode = 'FIXED';
  header.primaryAxisSizingMode = 'AUTO';
  header.appendChild(await text(THEME.label, 'headline', 'primaryDark'));
  const tabs = autoLayout('Tabs', 'HORIZONTAL', { gap: T.spacing.xl });
  const routes = { Discover: '/', Search: '/search', Matches: '/matches', Interests: '/interests', Profile: '/profile', Plans: '/plans', 'Sign in': '/sign-in', Account: '/account' };
  for (const label of ['Discover', 'Search', 'Matches', 'Interests', 'Profile', 'Plans', active === 'Sign in' ? 'Sign in' : 'Account']) {
    const tab = named(await text(label, 'bodyStrong', label === active ? 'primary' : 'mutedText'), `nav:${routes[label]}|${label}`);
    if (label === active) {
      tab.textDecoration = 'UNDERLINE';
    }
    tabs.appendChild(tab);
  }
  header.appendChild(tabs);
  const rule = figma.createRectangle();
  rule.resize(width - 240, 1);
  await fill(rule, 'gold');
  header.appendChild(rule);
  return header;
}

async function buildLeanWelcome(key) {
  const frame = plainFrame(`${TOKENS.experiences[key].name} · Welcome (full screen, sign-in) · Laptop`, 1440, 900);
  place(frame, await buildVideoBackdrop(1440, 900, 0, 0.35), 0, 0);
  place(frame, await buildMenuSeal(), 32, 28);
  place(frame, await buildHeroCopy(620, 'MIN', true), 120, 250);
  place(frame, await buildSignInCard(420, 0.94), 900, 190);
  return frame;
}

async function buildPremiumWelcome(key) {
  const frame = plainFrame(`${TOKENS.experiences[key].name} · Welcome (full screen, sign-in) · Laptop`, 1440, 900);
  place(frame, await buildVideoBackdrop(1440, 900, 1, 0.35), 0, 0);
  place(frame, await buildGlassTopBar(1440, true), 0, 0);
  place(frame, await buildHeroCopy(680, 'MIN', true), 96, 380);
  place(frame, await buildSignInCard(400, 1), 944, 220);
  return frame;
}

async function buildClassicWelcome(key) {
  const frame = plainFrame(`${TOKENS.experiences[key].name} · Welcome (sign-in) · Laptop`, 1440, 1180);
  await fill(frame, 'background');
  place(frame, await buildEditorialTabs(1440, 'Sign in'), 0, 0);
  const panel = await buildVideoBackdrop(1100, 380, 2, 0.15);
  panel.strokes = [solidPaint(T.color.border.value)];
  panel.strokeWeight = 1;
  panel.strokeAlign = 'OUTSIDE';
  place(frame, panel, 170, 170);
  const copy = place(frame, await buildHeroCopy(760, 'CENTER', false), 340, 590);
  const card = place(frame, await buildSignInCard(460, 1), 490, copy.y + copy.height + T.spacing.xl);
  frame.resize(1440, Math.max(1180, card.y + card.height + 80));
  return frame;
}

async function buildMobileWelcome(key) {
  const frame = plainFrame(`${TOKENS.experiences[key].name} · Welcome · Mobile`, 390, 844);
  await fill(frame, 'background');
  const isClassic = structureOf(key) === 'classic';
  place(frame, await buildVideoBackdrop(390, isClassic ? 260 : 844, structureOf(key) === 'premium' ? 1 : isClassic ? 2 : 0, isClassic ? 0.15 : 0.5), 0, isClassic ? 96 : 0);
  if (structureOf(key) === 'lean') {
    place(frame, await buildMenuSeal(), 16, 20);
  } else if (structureOf(key) === 'premium') {
    const bar = autoLayout('Glass top bar', 'HORIZONTAL', { paddingX: T.spacing.md, paddingY: T.spacing.sm, align: 'CENTER' });
    bar.resize(390, 56);
    bar.primaryAxisSizingMode = 'FIXED';
    bar.primaryAxisAlignItems = 'SPACE_BETWEEN';
    bar.fills = [solidPaint('#FFFFFF', 0.14)];
    bar.appendChild(await text(THEME.label, 'bodyStrong', onMedia('onPrimary')));
    bar.appendChild(await text('☰', 'title', onMedia('onPrimary')));
    place(frame, bar, 0, 0);
  } else {
    place(frame, await wrappedText(THEME.label, 'headline', 'primaryDark', 390), 0, 32);
  }
  const title = await wrappedText('Where families find their perfect match', 'displayMedium', isClassic ? 'primaryDark' : onMedia('onPrimary'), 342);
  place(frame, title, 24, isClassic ? 380 : 170);
  place(frame, await buildSignInCard(342, 0.96), 24, isClassic ? 500 : 420);
  return frame;
}

async function buildPortrait(width, height, isOval) {
  const portrait = isOval ? figma.createEllipse() : figma.createRectangle();
  portrait.name = 'Profile photo (required)';
  portrait.resize(width, height);
  if (!isOval) {
    portrait.cornerRadius = T.radius.md;
  }
  await fill(portrait, 'gradientGold');
  portrait.strokes = [solidPaint(T.color.surface.value)];
  portrait.strokeWeight = 6;
  return portrait;
}

async function buildFactChips(onDark) {
  const chips = autoLayout('Highlights', 'HORIZONTAL', { gap: T.spacing.sm });
  chips.layoutWrap = 'WRAP';
  chips.resize(560, 10);
  chips.counterAxisSizingMode = 'AUTO';
  chips.primaryAxisSizingMode = 'FIXED';
  for (const [label, value] of PROFILE_FACTS) {
    const chip = autoLayout(label, 'VERTICAL', { gap: 0, paddingX: T.spacing.sm, paddingY: T.spacing.xs, radius: T.radius.sm });
    chip.strokes = [solidPaint(T.color.gold.value, 0.6)];
    chip.strokeWeight = 1;
    chip.appendChild(await text(label.toUpperCase(), 'overline', 'gold'));
    chip.appendChild(await text(value, 'bodyStrong', onDark ? onMedia('onPrimary') : 'text'));
    chips.appendChild(chip);
  }
  return chips;
}

async function buildDetailCard(title, rows, width) {
  const card = autoLayout(title, 'VERTICAL', { gap: T.spacing.sm, padding: T.spacing.lg, radius: T.radius.md });
  card.resize(width, 10);
  card.counterAxisSizingMode = 'FIXED';
  card.primaryAxisSizingMode = 'AUTO';
  await fill(card, 'surface');
  await card.setStrokeStyleIdAsync(paintStyles.border.id);
  card.strokeWeight = 1;
  await shadow(card, 'card');
  card.appendChild(await text(title, 'headline', 'primaryDark'));
  for (const [label, value] of rows) {
    const row = autoLayout(label, 'HORIZONTAL', { paddingY: T.spacing.xs });
    row.primaryAxisAlignItems = 'SPACE_BETWEEN';
    append(card, row, 'FILL');
    row.appendChild(await text(label, 'label', 'mutedText'));
    row.appendChild(await text(value, 'bodyStrong', 'text'));
  }
  return card;
}

async function buildGallery(count, size, columns) {
  const gallery = autoLayout('Gallery (opens full screen)', 'HORIZONTAL', { gap: T.spacing.sm });
  gallery.layoutWrap = 'WRAP';
  gallery.resize(columns * size + (columns - 1) * T.spacing.sm, 10);
  gallery.primaryAxisSizingMode = 'FIXED';
  gallery.counterAxisSizingMode = 'AUTO';
  for (let index = 0; index < count; index += 1) {
    const photo = figma.createRectangle();
    photo.name = `Gallery photo ${index + 1}`;
    photo.resize(size, index % 3 === 1 ? size * 1.3 : size);
    photo.cornerRadius = T.radius.sm;
    photo.fills = videoPaints(index, 0.05);
    photo.strokes = [solidPaint(T.color.gold.value)];
    photo.strokeWeight = 1.5;
    gallery.appendChild(photo);
  }
  return gallery;
}




const MATCH_PEOPLE = [['Ishita, 28', 'Architect · Hyderabad', '92%'], ['Sravya, 27', 'Product manager · Hyderabad', '88%'], ['Nandini, 29', 'Doctor · Hyderabad', '85%'], ['Tanvi, 26', 'Chartered accountant · Chennai', '81%'], ['Meera, 27', 'Designer · Bengaluru', '79%'], ['Kavya, 28', 'Lawyer · Pune', '76%']];

async function buildOverflowButton() {
  const more = autoLayout('More (popup)', 'HORIZONTAL', { paddingX: T.spacing.md, paddingY: 10, radius: T.radius.pill, align: 'CENTER' });
  await more.setStrokeStyleIdAsync(paintStyles.border.id);
  more.strokeWeight = 1;
  more.appendChild(await text('⋯  More', 'bodyStrong', 'primary'));
  return more;
}

async function buildMatchCard(person, width, photoHeight, index) {
  const card = autoLayout(person[0], 'VERTICAL', { gap: T.spacing.sm, radius: T.radius.lg });
  card.resize(width, 10);
  card.counterAxisSizingMode = 'FIXED';
  card.primaryAxisSizingMode = 'AUTO';
  card.clipsContent = true;
  await fill(card, 'surface');
  await shadow(card, 'card');
  const photo = figma.createRectangle();
  photo.resize(width, photoHeight);
  photo.fills = videoPaints(index, 0.05);
  card.appendChild(photo);
  const body = autoLayout('Body', 'VERTICAL', { gap: T.spacing.xs, paddingX: T.spacing.md, paddingY: T.spacing.sm });
  append(card, body, 'FILL');
  body.appendChild(await text(person[0], 'headline', 'primaryDark'));
  body.appendChild(await text(`${person[1]}  ·  ${person[2]} match`, 'body', 'mutedText'));
  const actions = autoLayout('Card actions (max 2 + More)', 'HORIZONTAL', { gap: T.spacing.sm, align: 'CENTER' });
  actions.appendChild(await buildButton('Primary', 'Send interest'));
  actions.appendChild(await buildOverflowButton());
  body.appendChild(actions);
  return card;
}

async function buildFilterBar(width) {
  const bar = autoLayout('Filters (dropdowns)', 'HORIZONTAL', { gap: T.spacing.sm, align: 'CENTER' });
  for (const label of ['Age 25-30 ▾', 'City ▾', 'Community ▾', 'More filters ▾']) {
    const chip = autoLayout(label, 'HORIZONTAL', { paddingX: T.spacing.md, paddingY: 10, radius: T.radius.pill });
    await chip.setStrokeStyleIdAsync(paintStyles.border.id);
    chip.strokeWeight = 1;
    await fill(chip, 'surface');
    chip.appendChild(await text(label, 'bodyStrong', 'text'));
    bar.appendChild(chip);
  }
  return bar;
}

async function buildMatchGrid(name, columns, width, photoHeight) {
  const grid = autoLayout(name, 'HORIZONTAL', { gap: T.spacing.lg });
  grid.layoutWrap = 'WRAP';
  grid.counterAxisSpacing = T.spacing.lg;
  grid.resize(columns * width + (columns - 1) * T.spacing.lg, 10);
  grid.primaryAxisSizingMode = 'FIXED';
  grid.counterAxisSizingMode = 'AUTO';
  for (let index = 0; index < columns * 2; index += 1) {
    grid.appendChild(await buildMatchCard(MATCH_PEOPLE[index % MATCH_PEOPLE.length], width, photoHeight, index));
  }
  return grid;
}






async function buildExperiences(page) {
  const top = page.children.reduce((edge, node) => Math.max(edge, node.y + node.height), 0) + 400;
  return buildPublicPortalExperiences(page, top);
}
