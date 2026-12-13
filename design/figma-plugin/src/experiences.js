const EXPERIENCE_CLIPS = ['Tropical ceremony at sunset', 'Elegant garden celebration', 'Drone view over the aisle'];
const MOTION_SPEC = [
  'Page change: fade and rise 12 px, 220 ms, ease-out',
  'Sidebar: width open 260 / seals 76 / closed 0, spring 260 ms',
  'Drawer and menu: slide from the edge with a fading backdrop, 240 ms',
  'Dropdown: scale 0.96 to 1 and fade, 160 ms',
  'Welcome video: three clips in random order, 1.2 s cross-fade, muted, loops',
  'Cards: lift 2 px with a deeper shadow on hover, 150 ms',
  'Reduced motion: every movement becomes a plain fade',
];
const PROFILE_FACTS = [['City', 'Hyderabad'], ['Profession', 'Architect'], ['Education', 'M.Arch'], ['Religion', 'Hindu'], ['Mother tongue', 'Telugu'], ['Height', '165 cm']];
const PROFILE_SECTIONS = [
  ['Personal', [['Date of birth', '12 Mar 1997'], ['Marital status', 'Never married'], ['Diet', 'Vegetarian']]],
  ['Family', [['Father', 'Retired professor'], ['Mother', 'Homemaker'], ['Family values', 'Moderate']]],
  ['Career', [['Employer', 'Studio Arka'], ['Work city', 'Hyderabad'], ['Income', 'On request']]],
];
const PUBLIC_NAVIGATION = ['# Discover', 'Discover', 'Search', 'Matches', '# Connect', 'Interests', 'Chat', 'Shortlists', '# My profile', 'Profile', 'Preferences', '# Membership', 'Plans', 'Payments', 'Account'];

function experienceThemeKey(key) {
  return `experience${key.charAt(0).toUpperCase()}${key.slice(1)}`;
}

function registerExperienceThemes() {
  Object.keys(TOKENS.experiences || {}).forEach((key) => {
    const experience = TOKENS.experiences[key];
    TOKENS.themes[experienceThemeKey(key)] = {
      name: `${experience.name} Experience`,
      label: experience.label,
      navigation: experience.navigation,
      concept: experience.concept,
      specimen: experience.specimen || 'Where families find their perfect match',
      overrides: experience.overrides,
    };
  });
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
  badge.appendChild(await text(`▶  ${EXPERIENCE_CLIPS[clipIndex % EXPERIENCE_CLIPS.length]} · 1 of 3 · muted loop`, 'caption', 'onPrimary'));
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
  card.fills = [solidPaint(T.color.surface.value, opacity)];
  await card.setStrokeStyleIdAsync(paintStyles.gold.id);
  card.strokeWeight = 1;
  await shadow(card, 'raised');
  append(card, await wrappedText('Welcome back', 'headline', 'primaryDark', width - T.spacing.lg * 2), 'FILL');
  append(card, await wrappedText('Sign in with a one-time code or your email and password.', 'body', 'mutedText', width - T.spacing.lg * 2), 'FILL');
  const tabs = autoLayout('Tabs', 'HORIZONTAL', { gap: T.spacing.lg });
  const active = await text('Mobile code', 'bodyStrong', 'primary');
  active.textDecoration = 'UNDERLINE';
  tabs.appendChild(active);
  tabs.appendChild(await text('Email and password', 'bodyStrong', 'mutedText'));
  card.appendChild(tabs);
  append(card, await buildSignInField('Mobile number', '+91 98480 12345'), 'FILL');
  append(card, await buildButton('Primary', 'Send code'), 'FILL');
  card.appendChild(await text('New here?  Create an account  ·  Visit a bureau', 'caption', 'mutedText'));
  return card;
}

async function buildHeroCopy(width, align, onDark) {
  const copy = autoLayout('Hero copy', 'VERTICAL', { gap: T.spacing.md, align: align === 'CENTER' ? 'CENTER' : 'MIN' });
  copy.appendChild(await text('TRUSTED BY FAMILIES', 'overline', 'gold'));
  copy.appendChild(await text('◇  ◆  ◇', 'title', 'gold'));
  const title = await wrappedText('Where families find their perfect match', 'displayLarge', onDark ? 'onPrimary' : 'primaryDark', width);
  title.textAlignHorizontal = align === 'CENTER' ? 'CENTER' : 'LEFT';
  append(copy, title, 'FILL');
  const body = await wrappedText('Verified profiles with photos, privacy you control, and matchmakers whenever you want them.', 'body', onDark ? 'goldLight' : 'mutedText', width);
  body.textAlignHorizontal = align === 'CENTER' ? 'CENTER' : 'LEFT';
  append(copy, body, 'FILL');
  const actions = autoLayout('Actions', 'HORIZONTAL', { gap: T.spacing.sm });
  actions.appendChild(await buildButton('Gold', 'Begin your journey'));
  actions.appendChild(await buildButton('Secondary', 'Visit a bureau'));
  copy.appendChild(actions);
  return copy;
}

async function buildMenuSeal() {
  const seal = autoLayout('Menu (sidebar fully closed)', 'HORIZONTAL', { gap: T.spacing.sm, paddingX: T.spacing.md, paddingY: T.spacing.sm, radius: T.radius.pill, align: 'CENTER' });
  seal.fills = [solidPaint('#000000', 0.3)];
  await seal.setStrokeStyleIdAsync(paintStyles.gold.id);
  seal.strokeWeight = 1.5;
  seal.appendChild(await text('☰', 'title', 'gold'));
  seal.appendChild(await text(THEME.label, 'title', 'onPrimary'));
  return seal;
}

async function buildGlassTopBar(width, onDark) {
  const bar = autoLayout('Glass top bar', 'HORIZONTAL', { gap: T.spacing.xl, paddingX: T.spacing.xl, paddingY: T.spacing.md, align: 'CENTER' });
  bar.resize(width, 72);
  bar.counterAxisSizingMode = 'FIXED';
  bar.primaryAxisSizingMode = 'FIXED';
  bar.primaryAxisAlignItems = 'SPACE_BETWEEN';
  bar.fills = [solidPaint(onDark ? '#FFFFFF' : T.color.surface.value, onDark ? 0.14 : 0.92)];
  bar.appendChild(await text(THEME.label, 'title', onDark ? 'onPrimary' : 'primaryDark'));
  const links = autoLayout('Menu', 'HORIZONTAL', { gap: T.spacing.lg });
  for (const label of ['Discover', 'Plans', 'Bureau', 'Stories', 'Menu ▾']) {
    links.appendChild(await text(label, 'bodyStrong', onDark ? 'onPrimary' : 'text'));
  }
  bar.appendChild(links);
  bar.appendChild(await buildButton('Gold', 'Sign in'));
  return bar;
}

async function buildEditorialTabs(width, active) {
  const header = autoLayout('Editorial header', 'VERTICAL', { gap: T.spacing.sm, paddingY: T.spacing.lg, align: 'CENTER' });
  header.resize(width, 10);
  header.counterAxisSizingMode = 'FIXED';
  header.appendChild(await text(THEME.label, 'headline', 'primaryDark'));
  const tabs = autoLayout('Tabs', 'HORIZONTAL', { gap: T.spacing.xl });
  for (const label of ['Discover', 'Search', 'Matches', 'Interests', 'Profile', 'Plans', active === 'Sign in' ? 'Sign in' : 'Account']) {
    const tab = await text(label, 'bodyStrong', label === active ? 'primary' : 'mutedText');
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

async function buildRoyalWelcome() {
  const frame = plainFrame('Royal · Welcome (full screen, sign-in) · Laptop', 1440, 900);
  place(frame, await buildVideoBackdrop(1440, 900, 0, 0.5), 0, 0);
  place(frame, await buildMenuSeal(), 32, 28);
  place(frame, await buildHeroCopy(620, 'MIN', true), 120, 250);
  place(frame, await buildSignInCard(420, 0.94), 900, 190);
  return frame;
}

async function buildPremiumWelcome() {
  const frame = plainFrame('Premium · Welcome (full screen, sign-in) · Laptop', 1440, 900);
  place(frame, await buildVideoBackdrop(1440, 900, 1, 0.35), 0, 0);
  place(frame, await buildGlassTopBar(1440, true), 0, 0);
  place(frame, await buildHeroCopy(680, 'MIN', true), 96, 380);
  place(frame, await buildSignInCard(400, 1), 944, 220);
  return frame;
}

async function buildClassicWelcome() {
  const frame = plainFrame('Classic · Welcome (sign-in) · Laptop', 1440, 1180);
  await fill(frame, 'background');
  place(frame, await buildEditorialTabs(1440, 'Sign in'), 0, 0);
  const panel = await buildVideoBackdrop(1100, 380, 2, 0.15);
  panel.strokes = [solidPaint(T.color.gold.value)];
  panel.strokeWeight = 3;
  panel.strokeAlign = 'OUTSIDE';
  place(frame, panel, 170, 170);
  place(frame, await buildHeroCopy(760, 'CENTER', false), 340, 590);
  place(frame, await buildSignInCard(460, 1), 490, 900);
  return frame;
}

async function buildMobileWelcome(key) {
  const frame = plainFrame(`${TOKENS.experiences[key].name} · Welcome · Mobile`, 390, 844);
  await fill(frame, 'background');
  const isClassic = key === 'classic';
  place(frame, await buildVideoBackdrop(390, isClassic ? 260 : 844, key === 'premium' ? 1 : key === 'classic' ? 2 : 0, isClassic ? 0.15 : 0.5), 0, isClassic ? 96 : 0);
  if (key === 'royal') {
    place(frame, await buildMenuSeal(), 16, 20);
  } else if (key === 'premium') {
    const bar = autoLayout('Glass top bar', 'HORIZONTAL', { paddingX: T.spacing.md, paddingY: T.spacing.sm, align: 'CENTER' });
    bar.resize(390, 56);
    bar.primaryAxisSizingMode = 'FIXED';
    bar.primaryAxisAlignItems = 'SPACE_BETWEEN';
    bar.fills = [solidPaint('#FFFFFF', 0.14)];
    bar.appendChild(await text(THEME.label, 'bodyStrong', 'onPrimary'));
    bar.appendChild(await text('☰', 'title', 'onPrimary'));
    place(frame, bar, 0, 0);
  } else {
    place(frame, await wrappedText(THEME.label, 'headline', 'primaryDark', 390), 0, 32);
  }
  const title = await wrappedText('Where families find their perfect match', 'displayMedium', isClassic ? 'primaryDark' : 'onPrimary', 342);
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
    chip.appendChild(await text(value, 'bodyStrong', onDark ? 'onPrimary' : 'text'));
    chips.appendChild(chip);
  }
  return chips;
}

async function buildDetailCard(title, rows, width) {
  const card = autoLayout(title, 'VERTICAL', { gap: T.spacing.sm, padding: T.spacing.lg, radius: T.radius.md });
  card.resize(width, 10);
  card.counterAxisSizingMode = 'FIXED';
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

async function buildRoyalProfile() {
  const frame = plainFrame('Royal · Member profile · Laptop', 1440, 1100);
  await fill(frame, 'background');
  const sidebar = await buildSidebar({ portal: 'Public Portal', navigation: PUBLIC_NAVIGATION }, { name: 'Search', navActive: 'Search' });
  place(frame, sidebar, 0, 0);
  sidebar.primaryAxisSizingMode = 'FIXED';
  sidebar.counterAxisSizingMode = 'FIXED';
  sidebar.resize(260, 1100);
  const hero = plainFrame('Hero', 1100, 380);
  hero.cornerRadius = T.radius.lg;
  await fill(hero, 'gradientHero');
  place(hero, await buildPortrait(240, 300, false), 40, 40);
  place(hero, await text('PROFILE PRF-000214', 'overline', 'gold'), 320, 56);
  place(hero, await text('Ishita Malhotra', 'displayLarge', 'onPrimary'), 320, 84);
  place(hero, await text('28 years  ·  “Designing homes, dreaming of one”', 'title', 'goldLight'), 320, 150);
  place(hero, await buildFactChips(true), 320, 200);
  place(frame, hero, 300, 40);
  place(frame, await buildGallery(4, 150, 4), 300, 450);
  const cards = autoLayout('Section cards', 'HORIZONTAL', { gap: T.spacing.lg });
  for (const [title, rows] of PROFILE_SECTIONS) {
    cards.appendChild(await buildDetailCard(title, rows, 350));
  }
  place(frame, cards, 300, 700);
  return frame;
}

async function buildPremiumProfile() {
  const frame = plainFrame('Premium · Member profile · Laptop', 1440, 1160);
  await fill(frame, 'background');
  place(frame, await buildVideoBackdrop(1440, 340, 1, 0.2), 0, 0);
  place(frame, await buildGlassTopBar(1440, true), 0, 0);
  place(frame, await buildPortrait(200, 200, true), 96, 230);
  place(frame, await text('Ishita Malhotra, 28', 'displayLarge', 'primaryDark'), 330, 360);
  place(frame, await buildFactChips(false), 330, 430);
  const actions = autoLayout('Actions', 'HORIZONTAL', { gap: T.spacing.sm });
  actions.appendChild(await buildButton('Gold', 'Send interest'));
  actions.appendChild(await buildButton('Secondary', 'Shortlist'));
  place(frame, actions, 1080, 370);
  const column = autoLayout('Details', 'VERTICAL', { gap: T.spacing.lg });
  for (const [title, rows] of PROFILE_SECTIONS) {
    column.appendChild(await buildDetailCard(title, rows, 560));
  }
  place(frame, column, 96, 560);
  place(frame, await buildGallery(6, 200, 3), 720, 560);
  return frame;
}

async function buildClassicProfile() {
  const frame = plainFrame('Classic · Member profile (biodata) · Laptop', 1440, 1240);
  await fill(frame, 'background');
  place(frame, await buildEditorialTabs(1440, 'Search'), 0, 0);
  place(frame, await buildPortrait(200, 240, true), 620, 170);
  const name = await wrappedText('Ishita Malhotra', 'displayLarge', 'primaryDark', 760);
  name.textAlignHorizontal = 'CENTER';
  place(frame, name, 340, 440);
  const ornament = await wrappedText('◇  ◆  ◇', 'title', 'gold', 760);
  ornament.textAlignHorizontal = 'CENTER';
  place(frame, ornament, 340, 500);
  const biodata = autoLayout('Biodata', 'VERTICAL', { gap: 0 });
  biodata.resize(760, 10);
  biodata.counterAxisSizingMode = 'FIXED';
  for (const [label, value] of PROFILE_FACTS.concat(PROFILE_SECTIONS[0][1], PROFILE_SECTIONS[2][1])) {
    const row = autoLayout(label, 'HORIZONTAL', { paddingY: T.spacing.sm });
    row.primaryAxisAlignItems = 'SPACE_BETWEEN';
    append(biodata, row, 'FILL');
    row.strokes = [solidPaint(T.color.border.value)];
    row.strokeTopWeight = 0;
    row.strokeLeftWeight = 0;
    row.strokeRightWeight = 0;
    row.strokeBottomWeight = 1;
    row.appendChild(await text(label, 'body', 'mutedText'));
    row.appendChild(await text(value, 'title', 'text'));
  }
  place(frame, biodata, 340, 550);
  place(frame, await buildGallery(4, 175, 4), 340, 1010);
  return frame;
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
  for (let index = 0; index < columns * 2; index += 1) {
    grid.appendChild(await buildMatchCard(MATCH_PEOPLE[index % MATCH_PEOPLE.length], width, photoHeight, index));
  }
  return grid;
}

async function buildRoyalMatches() {
  const frame = plainFrame('Royal · Daily matches · Laptop', 1440, 1240);
  await fill(frame, 'background');
  const sidebar = await buildSidebar({ portal: 'Public Portal', navigation: PUBLIC_NAVIGATION }, { name: 'Matches', navActive: 'Matches' });
  place(frame, sidebar, 0, 0);
  sidebar.primaryAxisSizingMode = 'FIXED';
  sidebar.counterAxisSizingMode = 'FIXED';
  sidebar.resize(260, 1240);
  place(frame, await text("TODAY'S MATCHES", 'overline', 'gold'), 300, 48);
  place(frame, await text('Chosen for you this morning', 'displayLarge', 'primaryDark'), 300, 76);
  place(frame, await buildFilterBar(1000), 300, 160);
  place(frame, await buildMatchGrid('Match grid · 3 columns', 3, 340, 300), 300, 230);
  return frame;
}

async function buildPremiumMatches() {
  const frame = plainFrame('Premium · Daily matches · Laptop', 1440, 1300);
  await fill(frame, 'background');
  place(frame, await buildGlassTopBar(1440, false), 0, 0);
  place(frame, await text('Chosen for you', 'displayLarge', 'primaryDark'), 96, 130);
  place(frame, await buildFilterBar(1000), 96, 210);
  const feature = await buildMatchCard(MATCH_PEOPLE[0], 600, 520, 0);
  feature.name = 'Featured match (large photo-led card)';
  place(frame, feature, 96, 290);
  const side = autoLayout('Next matches', 'VERTICAL', { gap: T.spacing.lg });
  for (let index = 1; index < 3; index += 1) {
    side.appendChild(await buildMatchCard(MATCH_PEOPLE[index], 600, 200, index));
  }
  place(frame, side, 744, 290);
  return frame;
}

async function buildClassicMatches() {
  const frame = plainFrame('Classic · Daily matches · Laptop', 1440, 1240);
  await fill(frame, 'background');
  place(frame, await buildEditorialTabs(1440, 'Matches'), 0, 0);
  const title = await wrappedText("Today's introductions", 'displayLarge', 'primaryDark', 860);
  title.textAlignHorizontal = 'CENTER';
  place(frame, title, 290, 180);
  const list = autoLayout('Editorial list', 'VERTICAL', { gap: 0 });
  list.resize(860, 10);
  list.counterAxisSizingMode = 'FIXED';
  for (let index = 0; index < 5; index += 1) {
    const person = MATCH_PEOPLE[index];
    const row = autoLayout(person[0], 'HORIZONTAL', { gap: T.spacing.lg, paddingY: T.spacing.lg, align: 'CENTER' });
    append(list, row, 'FILL');
    row.strokes = [solidPaint(T.color.border.value)];
    row.strokeTopWeight = 0;
    row.strokeLeftWeight = 0;
    row.strokeRightWeight = 0;
    row.strokeBottomWeight = 1;
    row.appendChild(await buildPortrait(96, 96, true));
    const copy = autoLayout('Copy', 'VERTICAL', { gap: T.spacing.xs });
    copy.appendChild(await text(person[0], 'headline', 'primaryDark'));
    copy.appendChild(await text(`${person[1]}  ·  ${person[2]} match`, 'body', 'mutedText'));
    append(row, copy, 'FILL');
    row.appendChild(await text('Read biodata  ›', 'bodyStrong', 'primary'));
  }
  place(frame, list, 290, 270);
  return frame;
}

async function buildSidebarStates() {
  const row = autoLayout('Sidebar states', 'HORIZONTAL', { gap: T.spacing.xl, align: 'MIN' });
  const states = [['Open · 260', 260], ['Seals · 76', 76], ['Closed · 0 (menu button)', 0]];
  for (const [label, width] of states) {
    const column = autoLayout(label, 'VERTICAL', { gap: T.spacing.sm });
    column.appendChild(await text(label, 'label', 'mutedText'));
    const screen = plainFrame(`Sidebar ${label}`, 360, 420);
    await fill(screen, 'background');
    if (width > 0) {
      const rail = plainFrame('Sidebar', width, 420);
      await fill(rail, 'gradientHero');
      place(screen, rail, 0, 0);
    } else {
      const seal = figma.createEllipse();
      seal.resize(44, 44);
      seal.strokes = [solidPaint(T.color.gold.value)];
      seal.strokeWeight = 1.5;
      await fill(seal, 'primaryDark');
      place(screen, seal, 16, 16);
    }
    column.appendChild(screen);
    row.appendChild(column);
  }
  return row;
}

async function buildMotionSpec() {
  const card = autoLayout('Motion spec', 'VERTICAL', { gap: T.spacing.sm, padding: T.spacing.lg, radius: T.radius.md });
  await fill(card, 'surface');
  await card.setStrokeStyleIdAsync(paintStyles.gold.id);
  card.strokeWeight = 1;
  card.appendChild(await text('Motion · every experience', 'headline', 'primaryDark'));
  for (const line of MOTION_SPEC) {
    card.appendChild(await text(`◆  ${line}`, 'body', 'text'));
  }
  return card;
}

async function buildExperienceRow(key) {
  activateTheme(experienceThemeKey(key));
  const experience = TOKENS.experiences[key];
  const block = autoLayout(`${experience.name} experience`, 'VERTICAL', { gap: T.spacing.lg });
  block.appendChild(await text(`${experience.name.toUpperCase()} · ${experience.layout.toUpperCase()} LAYOUT`, 'overline', 'gold'));
  block.appendChild(await text(experience.label, 'displayLarge', 'primaryDark'));
  block.appendChild(await wrappedText(experience.concept, 'body', 'mutedText', 900));
  const row = autoLayout('Screens', 'HORIZONTAL', { gap: 120, align: 'MIN' });
  const welcome = { royal: buildRoyalWelcome, premium: buildPremiumWelcome, classic: buildClassicWelcome }[key];
  const profile = { royal: buildRoyalProfile, premium: buildPremiumProfile, classic: buildClassicProfile }[key];
  const matches = { royal: buildRoyalMatches, premium: buildPremiumMatches, classic: buildClassicMatches }[key];
  row.appendChild(await welcome());
  row.appendChild(await buildMobileWelcome(key));
  row.appendChild(await profile());
  row.appendChild(await matches());
  block.appendChild(row);
  if (key === 'royal') {
    block.appendChild(await buildSidebarStates());
  }
  return block;
}

async function buildExperiences(page) {
  const top = page.children.reduce((edge, node) => Math.max(edge, node.y + node.height), 0) + 400;
  const board = markGenerated(autoLayout('Experiences', 'VERTICAL', { gap: 200 }));
  for (const key of Object.keys(TOKENS.experiences || {})) {
    board.appendChild(await buildExperienceRow(key));
  }
  board.appendChild(await buildMotionSpec());
  activateTheme('public');
  const section = await placeInSection(page, 'Experiences · Royal, Premium, Classic', 0, top, board);
  section.name = 'Experiences · Royal (sidebar) · Premium (top bar) · Classic (editorial)';
  return Object.keys(TOKENS.experiences || {}).length * 4;
}
