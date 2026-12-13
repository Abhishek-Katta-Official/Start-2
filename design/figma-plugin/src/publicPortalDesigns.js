const TEMPLATE_KEYS = { Landing: 'landing', Auth: 'auth', Hub: 'hub', Wizard: 'wizard', WorkspaceForm: 'workspace', Detail: 'detail', ListFeed: 'list', Conversation: 'conversation', Commerce: 'commerce' };
const TABLET_EXAMPLES = ['/sign-in', '/onboarding', '/matches', '/profile-view/[profileId]', '/profile', '/profile-wizard', '/chat/[conversationId]', '/plans'];
const MEMBER_NAVIGATION = [
  ['Discover', [['Discover', '/'], ['Search', '/search'], ['Matches', '/matches']]],
  ['Connect', [['Interests', '/interests'], ['Chat', '/chat'], ['Shortlists', '/shortlists'], ['Photo requests', '/photo-requests']]],
  ['My profile', [['Onboarding', '/onboarding'], ['Profile', '/profile'], ['Preferences', '/preferences'], ['Privacy', '/privacy']]],
  ['Membership', [['Plans', '/plans'], ['Payments', '/payments'], ['Memberships', '/memberships']]],
  ['Account', [['Account', '/account']]],
];
const GUEST_NAVIGATION = [['Discover', [['Discover', '/'], ['Plans', '/plans'], ['Bureau', '/bureau']]], ['Account', [['Sign in', '/sign-in']]]];
const TOP_LINKS = { member: [['Discover', '/'], ['Search', '/search'], ['Matches', '/matches'], ['Interests', '/interests'], ['Chat', '/chat']], guest: [['Discover', '/'], ['Plans', '/plans'], ['Bureau', '/bureau']] };
const PHONE_TABS = { member: [['Discover', '/'], ['Matches', '/matches'], ['Interests', '/interests'], ['Chat', '/chat'], ['Profile', '/profile']], guest: [['Discover', '/'], ['Plans', '/plans'], ['Sign in', '/sign-in']] };
const ACTIVE_ROUTE = {
  '/profile-view/[profileId]': '/search',
  '/profile-wizard': '/profile',
  '/chat/[conversationId]': '/chat',
  '/shortlists/[shortlistId]': '/shortlists',
  '/checkout': '/plans',
  '/payments/return': '/payments',
  '/path': '/',
  '/register': '/sign-in',
  '/forgot-password': '/sign-in',
  '/invitation': '/memberships',
  '/memberships/new': '/memberships',
  '/memberships/[memberId]': '/memberships',
};
const LIST_SAMPLES = {
  '/chat': [['Ishita Malhotra', 'See you on Sunday at the temple?', '10:42 · 2 unread'], ['Sravya Kodali', 'My parents would love to meet yours.', 'Yesterday'], ['Nandini Joshi', 'Thank you for the kind words!', 'Mon']],
  '/payments': [['PAY-000214', '₹4,999 · Premium · 12 Dec', 'Captured'], ['PAY-000188', '₹1,999 · Basic · 2 Oct', 'Refunded'], ['PAY-000150', '₹0 · Free · 1 Sep', 'Captured']],
  '/memberships': [['Ananya Rao (sister)', 'Family managed · full access', 'Active'], ['My own profile', 'Self · owner', 'Published'], ['Karthik Rao (brother)', 'Invitation sent', 'Pending']],
  '/shortlists': [['Favourites', '12 profiles · default list', 'Updated today'], ['Meet in December', '4 profiles', 'Reminder 18 Dec'], ['Parents to review', '6 profiles', 'Shared notes']],
};
const STEP_LABELS = ['Basics', 'Personal', 'Family', 'Career', 'Lifestyle', 'Horoscope', 'Contact', 'Photos', 'Preferences', 'Review'];
const PORTAL_MOTION = [
  ['Page change', 'Smart animate · fade and rise 12 px · 220 ms ease-out · back reverses'],
  ['Sidebar (Lean)', '260 → 76 → 0 px · 260 ms spring · content slides with it'],
  ['Top bar menu (Premium)', 'Dissolve and drop 8 px · 180 ms ease-out'],
  ['Masthead More (Classic)', 'Dissolve · 160 ms ease-out'],
  ['Phone menu / drawer', 'Move in from the edge · 240 ms ease-out · backdrop fades'],
  ['More popup and dropdown', 'Scale 0.96 → 1 and fade · 160 ms ease-out'],
  ['Bottom sheet (phone)', 'Slide up · 240 ms ease-out'],
  ['Tabs and segmented tabs', 'Indicator slides · 200 ms ease-in-out'],
  ['Cards', 'Press: scale 0.98 · hover: lift 2 px · 150 ms'],
  ['Lists', 'Items fade in, stagger 30 ms · removal collapses 200 ms'],
  ['Skeleton to content', 'Cross-fade 200 ms'],
  ['Toast and notice', 'Slide down and fade 200 ms · leaves after 4 s'],
  ['Wizard step', 'Slide 24 px in the step direction · 240 ms'],
  ['Gallery', 'Zoom from thumbnail · 260 ms · swipe follows the finger'],
  ['Welcome video', 'Random clip · 1.2 s cross-fade between clips'],
  ['Experience switch', 'Cross-fade 300 ms · route, scroll and data kept'],
  ['Light and dark switch', 'Colours cross-fade 200 ms · no layout movement · follows the device setting by default'],
  ['Reduced motion', 'Every movement becomes a 120 ms fade'],
];

function templateOf(page) {
  return TEMPLATE_KEYS[page.template] || 'workspace';
}

function portalPages() {
  return UX_STANDARDS.portals.find((portal) => portal.key === 'public').pages;
}

function audienceOf(page) {
  return page.audience === 'signedIn' ? 'member' : 'guest';
}

function activeRouteOf(page) {
  return ACTIVE_ROUTE[page.route] || page.route;
}

function frameKey(experience, device, route) {
  return `${experience}|${device}|${route}`;
}

function controlKind(label) {
  if (/\(pattern\)/.test(label)) return 'pattern';
  if (/dropdown|\(toggle\)/i.test(label)) return 'dropdown';
  if (/tabs?\b/i.test(label)) return 'tabs';
  return 'button';
}

function isPrimary(page, label) {
  return page.primary.split(' / ').some((part) => part === label) || page.primary === label;
}

function splitOptions(page, budget) {
  const ordered = page.visible.filter((label) => isPrimary(page, label)).concat(page.visible.filter((label) => !isPrimary(page, label)));
  const shown = ordered.slice(0, budget);
  const moved = ordered.slice(budget);
  return { shown: page.visible.filter((label) => shown.includes(label)), overflow: moved.concat(page.overflow) };
}

function named(node, name) {
  node.name = name;
  return node;
}

async function navText(label, route, styleKey, colorKey, isActive) {
  const link = await text(label, styleKey, colorKey);
  if (isActive) link.textDecoration = 'UNDERLINE';
  return named(link, `nav:${route}|${label}`);
}

async function buildLeanSidebarShell(page, height, isClosed) {
  const sidebar = autoLayout('Sidebar', 'VERTICAL', { gap: T.spacing.xs, paddingX: T.spacing.md, paddingY: T.spacing.lg });
  await fill(sidebar, 'surface');
  sidebar.strokes = [solidPaint(T.color.border.value)];
  sidebar.strokeTopWeight = 0;
  sidebar.strokeLeftWeight = 0;
  sidebar.strokeBottomWeight = 0;
  sidebar.strokeRightWeight = 1;
  sidebar.appendChild(await text(THEME.label, 'title', 'text'));
  addKanthaRule(sidebar, 228);
  sidebar.appendChild(named(await text('Collapse', 'caption', 'mutedText'), 'toggle:closed'));
  const active = activeRouteOf(page);
  for (const [group, links] of audienceOf(page) === 'member' ? MEMBER_NAVIGATION : GUEST_NAVIGATION) {
    const heading = await text(group.toUpperCase(), 'overline', 'mutedText');
    sidebar.appendChild(heading);
    for (const [label, route] of links) {
      const row = autoLayout(`Link ${label}`, 'HORIZONTAL', { paddingX: T.spacing.sm, paddingY: 6, radius: T.radius.sm });
      if (route === active) await fill(row, 'primaryLight');
      row.appendChild(await navText(label, route, route === active ? 'bodyStrong' : 'body', route === active ? 'text' : 'mutedText', false));
      append(sidebar, row, 'FILL');
    }
  }
  sidebar.primaryAxisSizingMode = 'FIXED';
  sidebar.counterAxisSizingMode = 'FIXED';
  sidebar.resize(isClosed ? 1 : 260, height);
  if (isClosed) sidebar.opacity = 0;
  return sidebar;
}

async function buildTopBarShell(page, width) {
  const bar = autoLayout('Top bar', 'HORIZONTAL', { gap: T.spacing.xl, paddingX: T.spacing.xl, paddingY: T.spacing.md, align: 'CENTER' });
  bar.resize(width, 72);
  bar.counterAxisSizingMode = 'FIXED';
  bar.primaryAxisSizingMode = 'FIXED';
  bar.primaryAxisAlignItems = 'SPACE_BETWEEN';
  bar.fills = [solidPaint(T.color.surface.value, 0.92)];
  bar.strokes = [solidPaint(T.color.border.value)];
  bar.strokeTopWeight = 0;
  bar.strokeLeftWeight = 0;
  bar.strokeRightWeight = 0;
  bar.strokeBottomWeight = 1;
  bar.appendChild(await navText(THEME.label, '/', 'title', 'primaryDark', false));
  const links = autoLayout('Links', 'HORIZONTAL', { gap: T.spacing.lg, align: 'CENTER' });
  const active = activeRouteOf(page);
  for (const [label, route] of TOP_LINKS[audienceOf(page)]) {
    links.appendChild(await navText(label, route, 'bodyStrong', route === active ? 'primary' : 'mutedText', route === active));
  }
  links.appendChild(named(await text('Menu ▾', 'bodyStrong', 'text'), 'menu'));
  bar.appendChild(links);
  bar.appendChild(named(await buildButton('Gold', audienceOf(page) === 'member' ? 'My account' : 'Sign in'), audienceOf(page) === 'member' ? 'nav:/account|Account' : 'nav:/sign-in|Sign in'));
  return bar;
}

async function buildMastheadShell(page, width) {
  const header = autoLayout('Masthead', 'VERTICAL', { gap: T.spacing.sm, paddingY: T.spacing.lg, align: 'CENTER' });
  header.resize(width, 10);
  header.counterAxisSizingMode = 'FIXED';
  header.primaryAxisSizingMode = 'AUTO';
  header.appendChild(await navText(THEME.label, '/', 'headline', 'primaryDark', false));
  const tabs = autoLayout('Tabs', 'HORIZONTAL', { gap: T.spacing.xl });
  const active = activeRouteOf(page);
  const links = audienceOf(page) === 'member' ? TOP_LINKS.member.concat([['Profile', '/profile']]) : TOP_LINKS.guest.concat([['Sign in', '/sign-in']]);
  for (const [label, route] of links) {
    tabs.appendChild(await navText(label, route, 'bodyStrong', route === active ? 'primary' : 'mutedText', route === active));
  }
  tabs.appendChild(named(await text('More ▾', 'bodyStrong', 'mutedText'), 'menu'));
  header.appendChild(tabs);
  const rule = figma.createRectangle();
  rule.resize(width - 240, 1);
  await fill(rule, 'gold');
  header.appendChild(rule);
  return header;
}

async function buildPhoneHeader(experienceKey, page, width) {
  const header = autoLayout('Phone header', 'HORIZONTAL', { paddingX: T.spacing.md, paddingY: T.spacing.sm, align: 'CENTER' });
  header.resize(width || 390, 56);
  header.primaryAxisSizingMode = 'FIXED';
  header.counterAxisSizingMode = 'FIXED';
  header.primaryAxisAlignItems = 'SPACE_BETWEEN';
  header.fills = [solidPaint(T.color.surface.value, 0.95)];
  const onDark = false;
  header.appendChild(named(await text('☰', 'title', onDark ? 'gold' : 'primaryDark'), 'menu'));
  header.appendChild(await navText(THEME.label, '/', structureOf(experienceKey) === 'classic' ? 'headline' : 'bodyStrong', onDark ? 'onPrimary' : 'primaryDark', false));
  header.appendChild(await navText(audienceOf(page) === 'member' ? '◎' : 'Sign in', audienceOf(page) === 'member' ? '/account' : '/sign-in', 'bodyStrong', onDark ? 'goldLight' : 'primary', false));
  return header;
}

async function buildPhoneTabs(experienceKey, page) {
  const bar = autoLayout('Bottom tabs', 'HORIZONTAL', { paddingX: T.spacing.lg, paddingY: T.spacing.sm, align: 'CENTER', radius: structureOf(experienceKey) === 'premium' ? T.radius.pill : 0 });
  const width = structureOf(experienceKey) === 'premium' ? 358 : 390;
  bar.resize(width, 64);
  bar.primaryAxisSizingMode = 'FIXED';
  bar.counterAxisSizingMode = 'FIXED';
  bar.primaryAxisAlignItems = 'SPACE_BETWEEN';
  await fill(bar, 'surface');
  await shadow(bar, 'raised');
  addIkatBand(bar, width, 4, { isAbsolute: true, x: 0, y: 0 });
  const active = activeRouteOf(page);
  for (const [label, route] of PHONE_TABS[audienceOf(page)]) {
    const colorKey = route === active ? 'text' : 'mutedText';
    bar.appendChild(await navText(label, route, 'caption', colorKey, route === active));
  }
  return bar;
}

async function buildControl(page, label, variantName) {
  const kind = controlKind(label);
  if (kind === 'dropdown') {
    const pill = autoLayout(label, 'HORIZONTAL', { paddingX: T.spacing.md, paddingY: 10, radius: T.radius.pill });
    await fill(pill, 'surface');
    await pill.setStrokeStyleIdAsync(paintStyles.border.id);
    pill.strokeWeight = 1;
    pill.appendChild(await text(`${label.replace(/\s*\(.*\)/, '')}  ▾`, 'bodyStrong', 'text'));
    return named(pill, `dropdown:${label}`);
  }
  if (kind === 'tabs') {
    const tabs = autoLayout(label, 'HORIZONTAL', { gap: 2, padding: 4, radius: T.radius.md });
    await fill(tabs, 'surfaceMuted');
    for (const [index, tab] of ['All', 'Received', 'Sent'].entries()) {
      const item = autoLayout(tab, 'HORIZONTAL', { paddingX: T.spacing.md, paddingY: 8, radius: T.radius.sm });
      if (index === 0) await fill(item, 'surface');
      item.appendChild(await text(tab, 'bodyStrong', index === 0 ? 'primary' : 'mutedText'));
      tabs.appendChild(item);
    }
    return named(tabs, `tabs:${label}`);
  }
  return named(await buildButton(isPrimary(page, label) ? variantName : 'Secondary', label), isPrimary(page, label) ? 'primary' : `option:${label}`);
}

async function buildMoreButton() {
  return named(await buildOverflowButton(), 'more');
}

async function buildControls(page, experienceKey, device) {
  const budget = TOKENS.experiences[experienceKey] ? UX_STANDARDS.experiences[structureOf(experienceKey)].budget[device === 'phone' ? 'mobile' : device].max : 10;
  const split = splitOptions(page, budget);
  const variantName = structureOf(experienceKey) === 'lean' ? 'Primary' : 'Gold';
  const row = autoLayout(`Options · ${split.shown.length} visible`, 'HORIZONTAL', { gap: T.spacing.sm, align: 'CENTER' });
  row.layoutWrap = 'WRAP';
  row.counterAxisSpacing = T.spacing.sm;
  for (const label of split.shown.filter((item) => controlKind(item) !== 'pattern')) {
    row.appendChild(await buildControl(page, label, variantName));
  }
  if (!split.shown.some((label) => isPrimary(page, label))) row.appendChild(named(await buildButton(variantName, page.primary.split(' / ')[0]), 'primary'));
  if (split.overflow.length) row.appendChild(await buildMoreButton());
  return { row, overflow: split.overflow, visibleCount: split.shown.length };
}

async function buildPageHeading(page, experienceKey, width) {
  const centered = structureOf(experienceKey) === 'classic';
  const heading = autoLayout('Heading', 'VERTICAL', { gap: T.spacing.xs, align: centered ? 'CENTER' : 'MIN' });
  heading.resize(width, 10);
  heading.counterAxisSizingMode = 'FIXED';
  heading.primaryAxisSizingMode = 'AUTO';
  heading.appendChild(await textileOverline(page.audience === 'signedIn' ? 'PUBLIC PORTAL · MEMBER' : 'PUBLIC PORTAL', 'gold'));
  const title = await wrappedText(page.title, width > 500 ? 'displayLarge' : 'displayMedium', 'primaryDark', width);
  if (centered) title.textAlignHorizontal = 'CENTER';
  heading.appendChild(title);
  const purpose = await wrappedText(page.purpose, 'body', 'mutedText', width);
  if (centered) purpose.textAlignHorizontal = 'CENTER';
  heading.appendChild(purpose);
  if (structureOf(experienceKey) === 'classic') {
    const rule = figma.createRectangle();
    rule.resize(centered ? Math.min(240, width) : width, 1);
    await fill(rule, 'border');
    heading.appendChild(rule);
  }
  return heading;
}

async function buildSectionCard(title, width, rows) {
  const card = autoLayout(title, 'VERTICAL', { gap: T.spacing.sm, padding: T.spacing.lg, radius: T.radius.md });
  card.resize(width, 10);
  card.counterAxisSizingMode = 'FIXED';
  card.primaryAxisSizingMode = 'AUTO';
  await fill(card, 'surface');
  await card.setStrokeStyleIdAsync(paintStyles.border.id);
  card.strokeWeight = 1;
  append(card, await wrappedText(title, 'headline', 'primaryDark', width - T.spacing.lg * 2), 'FILL');
  for (const [label, value] of rows) {
    append(card, await buildSignInField(label, value), 'FILL');
  }
  return card;
}

function fieldsFrom(item) {
  return item.split(/,| and |:|;/).map((part) => part.trim()).filter(Boolean).slice(0, 3).map((part) => [part.charAt(0).toUpperCase() + part.slice(1), 'Select ▾']);
}

async function buildRowCard(sample, width, index, experienceKey) {
  const row = autoLayout(sample[0], 'HORIZONTAL', { gap: T.spacing.md, padding: T.spacing.md, radius: structureOf(experienceKey) === 'classic' ? 0 : T.radius.md, align: 'CENTER' });
  row.resize(width, 10);
  row.primaryAxisSizingMode = 'FIXED';
  row.counterAxisSizingMode = 'AUTO';
  if (structureOf(experienceKey) === 'classic') {
    row.strokes = [solidPaint(T.color.border.value)];
    row.strokeTopWeight = 0;
    row.strokeLeftWeight = 0;
    row.strokeRightWeight = 0;
    row.strokeBottomWeight = 1;
  } else {
    await fill(row, 'surface');
    await shadow(row, 'card');
  }
  const avatar = figma.createEllipse();
  avatar.resize(48, 48);
  avatar.fills = videoPaints(index, 0.05);
  row.appendChild(avatar);
  const copy = autoLayout('Copy', 'VERTICAL', { gap: 2 });
  copy.appendChild(await text(sample[0], 'bodyStrong', 'text'));
  copy.appendChild(await text(sample[1], 'body', 'mutedText'));
  append(row, copy, 'FILL');
  row.appendChild(await text(sample[2], 'caption', 'gold'));
  row.appendChild(named(await text('⋯', 'title', 'mutedText'), 'more'));
  return row;
}

async function buildListContent(page, experienceKey, width, device) {
  const column = autoLayout('List', 'VERTICAL', { gap: structureOf(experienceKey) === 'classic' ? 0 : T.spacing.md });
  const samples = LIST_SAMPLES[page.route];
  if (samples) {
    for (const [index, sample] of samples.entries()) append(column, await buildRowCard(sample, width, index, experienceKey), 'FILL');
    return column;
  }
  if (structureOf(experienceKey) === 'classic' || device === 'phone') {
    for (let index = 0; index < 3; index += 1) {
      const person = MATCH_PEOPLE[index];
      append(column, structureOf(experienceKey) === 'classic' ? await buildRowCard([person[0], person[1], `${person[2]} match`], width, index, experienceKey) : await buildMatchCard(person, width, 260, index), 'FILL');
    }
    return column;
  }
  const columns = structureOf(experienceKey) === 'premium' || device === 'tablet' ? 2 : 3;
  const cardWidth = Math.floor((width - (columns - 1) * T.spacing.lg) / columns);
  column.appendChild(await buildMatchGrid('Cards', columns, cardWidth, structureOf(experienceKey) === 'premium' ? 380 : 260));
  return column;
}

async function buildWorkspaceContent(page, experienceKey, width, device) {
  const twoColumns = device === 'laptop' && structureOf(experienceKey) !== 'classic';
  const grid = autoLayout('Sections', twoColumns ? 'HORIZONTAL' : 'VERTICAL', { gap: T.spacing.lg });
  if (twoColumns) {
    grid.layoutWrap = 'WRAP';
    grid.counterAxisSpacing = T.spacing.lg;
    grid.resize(width, 10);
    grid.primaryAxisSizingMode = 'FIXED';
    grid.counterAxisSizingMode = 'AUTO';
  }
  const cardWidth = twoColumns ? Math.floor((width - T.spacing.lg) / 2) : width;
  for (const item of page.mustShow) {
    grid.appendChild(await buildSectionCard(item, cardWidth, fieldsFrom(item)));
  }
  return grid;
}

async function buildDetailContent(experienceKey, width, device) {
  const column = autoLayout('Detail', 'VERTICAL', { gap: T.spacing.lg, align: structureOf(experienceKey) === 'classic' ? 'CENTER' : 'MIN' });
  const hero = autoLayout('Hero', device === 'phone' || structureOf(experienceKey) === 'classic' ? 'VERTICAL' : 'HORIZONTAL', { gap: T.spacing.lg, padding: T.spacing.lg, radius: T.radius.lg, align: structureOf(experienceKey) === 'classic' ? 'CENTER' : 'MIN' });
  hero.resize(width, 10);
  hero.counterAxisSizingMode = device === 'phone' || structureOf(experienceKey) === 'classic' ? 'FIXED' : 'AUTO';
  hero.primaryAxisSizingMode = device === 'phone' || structureOf(experienceKey) === 'classic' ? 'AUTO' : 'FIXED';
  if (structureOf(experienceKey) === 'lean') await fill(hero, 'surface');
  const onDark = false;
  hero.appendChild(await buildPortrait(device === 'phone' ? 160 : 220, device === 'phone' ? 200 : 270, false));
  const copy = autoLayout('Identity', 'VERTICAL', { gap: T.spacing.sm, align: structureOf(experienceKey) === 'classic' ? 'CENTER' : 'MIN' });
  copy.appendChild(await text('PRF-000214 · 92% match', 'overline', 'gold'));
  copy.appendChild(await text('Ishita Malhotra, 28', device === 'phone' ? 'displayMedium' : 'displayLarge', onDark ? 'onPrimary' : 'primaryDark'));
  copy.appendChild(await buildFactChips(onDark));
  hero.appendChild(copy);
  column.appendChild(hero);
  column.appendChild(await buildGallery(device === 'phone' ? 4 : 6, device === 'phone' ? 160 : 170, device === 'phone' ? 2 : 6));
  const sections = autoLayout('Sections', device === 'phone' || structureOf(experienceKey) === 'classic' ? 'VERTICAL' : 'HORIZONTAL', { gap: T.spacing.lg });
  const cardWidth = device === 'phone' || structureOf(experienceKey) === 'classic' ? width : Math.floor((width - 2 * T.spacing.lg) / 3);
  for (const [title, rows] of PROFILE_SECTIONS) sections.appendChild(await buildDetailCard(title, rows, cardWidth));
  column.appendChild(sections);
  return column;
}

async function buildAuthContent(page, width) {
  const card = await buildSignInCard(Math.min(width, 460), 1);
  if (page.route !== '/sign-in') {
    card.findOne((node) => node.type === 'TEXT' && node.name === 'Card title').characters = page.title;
    card.findOne((node) => node.type === 'TEXT' && node.name === 'Card purpose').characters = page.purpose;
  }
  return card;
}

async function buildChoiceContent(page, width, device) {
  const row = autoLayout('Choices', device === 'phone' ? 'VERTICAL' : 'HORIZONTAL', { gap: T.spacing.lg });
  const cardWidth = device === 'phone' ? width : Math.floor((width - T.spacing.lg) / 2);
  for (const [index, option] of [['Digital matrimony', 'Search, matches and chat on your own terms', 'From ₹1,999'], ['Local bureau', 'A matchmaker at a branch near you', 'From ₹9,999']].entries()) {
    const card = await buildSectionCard(option[0], cardWidth, [['Includes', option[1]], ['Price', option[2]]]);
    if (index === 0) {
      card.strokes = [solidPaint(T.color.gold.value)];
      card.strokeWeight = 2;
      addZariEdge(card, cardWidth - T.spacing.lg * 2, 0);
    }
    row.appendChild(card);
  }
  return row;
}

async function buildWizardContent(width, device) {
  const column = autoLayout('Wizard', 'VERTICAL', { gap: T.spacing.lg });
  const steps = autoLayout('Step indicator · 8 of 10', 'HORIZONTAL', { gap: T.spacing.xs, align: 'CENTER' });
  for (const [index, label] of STEP_LABELS.entries()) {
    const dot = figma.createEllipse();
    dot.resize(index === 7 ? 14 : 10, index === 7 ? 14 : 10);
    await fill(dot, index <= 7 ? 'gold' : 'border');
    dot.name = label;
    steps.appendChild(dot);
  }
  column.appendChild(steps);
  column.appendChild(await text('Step 8 of 10 · Profile photo and gallery', 'headline', 'primaryDark'));
  const photos = autoLayout('Photos', 'HORIZONTAL', { gap: T.spacing.md });
  photos.appendChild(await buildPortrait(device === 'phone' ? 140 : 200, device === 'phone' ? 170 : 240, false));
  photos.appendChild(await buildGallery(device === 'phone' ? 2 : 4, device === 'phone' ? 90 : 120, device === 'phone' ? 1 : 2));
  column.appendChild(photos);
  column.appendChild(await buildSectionCard('Photo visibility', Math.min(width, 560), [['Who can see my gallery', 'Connected members ▾']]));
  return column;
}

async function buildConversationContent(width, device) {
  const column = autoLayout('Conversation', 'VERTICAL', { gap: T.spacing.sm });
  const messages = [['Namaste! Your profile mentions Carnatic music, do you sing?', false], ['I do, since I was eight. Do you play anything?', true], ['Violin, badly. My mother says otherwise.', false], ['Then we should let our mothers judge on Sunday 🙂', true]];
  for (const [content, isMine] of messages) {
    const bubble = autoLayout(isMine ? 'Mine' : 'Theirs', 'VERTICAL', { paddingX: T.spacing.md, paddingY: T.spacing.sm, radius: T.radius.md });
    await fill(bubble, isMine ? 'primary' : 'surface');
    bubble.appendChild(await wrappedText(content, 'body', isMine ? 'onPrimary' : 'text', Math.min(420, width * 0.7)));
    const line = autoLayout('Line', 'HORIZONTAL', {});
    line.resize(width, 10);
    line.primaryAxisSizingMode = 'FIXED';
    line.counterAxisSizingMode = 'AUTO';
    line.primaryAxisAlignItems = isMine ? 'MAX' : 'MIN';
    line.appendChild(bubble);
    column.appendChild(line);
  }
  const composer = autoLayout('Composer', 'HORIZONTAL', { gap: T.spacing.sm, padding: T.spacing.sm, radius: T.radius.pill, align: 'CENTER' });
  composer.resize(width, 10);
  composer.primaryAxisSizingMode = 'FIXED';
  composer.counterAxisSizingMode = 'AUTO';
  await fill(composer, 'surface');
  await composer.setStrokeStyleIdAsync(paintStyles.border.id);
  composer.strokeWeight = 1;
  append(composer, await text('Write a message…', 'body', 'mutedText'), 'FILL');
  composer.appendChild(named(await buildButton('Primary', 'Send'), 'primary'));
  column.appendChild(composer);
  return column;
}

async function buildCommerceContent(page, experienceKey, width, device) {
  if (page.route !== '/plans') {
    const rows = page.route === '/checkout' ? [['Plan', 'Premium · 3 months'], ['Price', '₹4,999'], ['GST 18%', '₹900'], ['Total', '₹5,899']] : [['Order', 'PAY-000214'], ['Status', 'Captured ✓'], ['Next', 'Your Premium plan is active']];
    return buildSectionCard(page.route === '/checkout' ? 'Order summary' : 'Payment received', Math.min(width, 560), rows);
  }
  const row = autoLayout('Plans', device === 'phone' ? 'VERTICAL' : 'HORIZONTAL', { gap: T.spacing.lg });
  const cardWidth = device === 'phone' ? width : Math.floor((width - 2 * T.spacing.lg) / 3);
  for (const [index, plan] of [['Basic', '₹1,999 / 3 months', '30 interests a day'], ['Premium', '₹4,999 / 3 months', 'Unlimited chat, photo requests'], ['Elite', '₹9,999 / 3 months', 'Matchmaker review, priority']].entries()) {
    const card = await buildSectionCard(plan[0], cardWidth, [['Price', plan[1]], ['Highlights', plan[2]]]);
    if (index === 1) {
      card.strokes = [solidPaint(T.color.gold.value)];
      card.strokeWeight = 2;
      card.insertChild(0, await text(structureOf(experienceKey) === 'classic' ? 'Recommended' : '★ RECOMMENDED', 'overline', 'gold'));
    }
    card.appendChild(named(await buildButton(index === 1 ? 'Gold' : 'Secondary', 'Choose plan'), index === 1 ? 'go:/checkout' : 'option:Choose plan'));
    row.appendChild(card);
  }
  return row;
}

const HUB_SAMPLES = {
  '/onboarding': [['Profile', '82% complete · photo approved', 'Done ✓'], ['Partner preferences', 'Active version 3', 'Done ✓'], ['Consent', 'Privacy and contact consent', 'To do'], ['Plan', 'Free plan · upgrade any time', 'Optional']],
  '/memberships': LIST_SAMPLES['/memberships'],
};

async function buildHubContent(page, experienceKey, width, device) {
  if (page.route === '/path') return buildChoiceContent(page, width, device);
  const column = autoLayout('Hub', 'VERTICAL', { gap: T.spacing.md });
  for (const [index, branch] of (HUB_SAMPLES[page.route] || [['Hyderabad · Banjara Hills', 'Mon-Sat 10:00-19:00', '3 matchmakers'], ['Karimnagar · Main Road', 'Mon-Sat 10:00-18:00', '2 matchmakers'], ['Bengaluru · Jayanagar', 'Tue-Sun 11:00-20:00', '2 matchmakers']]).entries()) {
    append(column, await buildRowCard(branch, width, index, experienceKey), 'FILL');
  }
  return column;
}

async function buildTemplateContent(page, experienceKey, width, device) {
  const template = templateOf(page);
  if (template === 'list') return buildListContent(page, experienceKey, width, device);
  if (template === 'detail') return buildDetailContent(experienceKey, width, device);
  if (template === 'auth') return buildAuthContent(page, width);
  if (template === 'wizard') return buildWizardContent(width, device);
  if (template === 'conversation') return buildConversationContent(width, device);
  if (template === 'commerce') return buildCommerceContent(page, experienceKey, width, device);
  if (template === 'hub') return buildHubContent(page, experienceKey, width, device);
  return buildWorkspaceContent(page, experienceKey, width, device);
}

async function buildPageBody(page, experienceKey, width, device) {
  const centered = structureOf(experienceKey) === 'classic' || templateOf(page) === 'auth';
  const body = autoLayout('Page', 'VERTICAL', { gap: T.spacing.lg, align: centered ? 'CENTER' : 'MIN' });
  body.resize(width, 10);
  body.counterAxisSizingMode = 'FIXED';
  body.primaryAxisSizingMode = 'AUTO';
  body.appendChild(await buildPageHeading(page, experienceKey, width));
  const controls = await buildControls(page, experienceKey, device);
  if (templateOf(page) !== 'auth') body.appendChild(controls.row);
  else controls.row.remove();
  body.appendChild(await buildTemplateContent(page, experienceKey, width, device));
  return { body, controls };
}

function fitHeight(frame, minimum, nodes) {
  const bottom = nodes.reduce((edge, node) => Math.max(edge, node.y + node.height), 0);
  frame.resize(frame.width, Math.max(minimum, bottom + 80));
}

async function buildLaptopPage(page, experienceKey, isSidebarClosed) {
  const frame = plainFrame(`${TOKENS.experiences[experienceKey].name} · ${page.title} · Laptop${isSidebarClosed ? ' · sidebar closed' : ''}`, 1440, 900);
  await fill(frame, 'background');
  if (templateOf(page) === 'landing') frame.remove();
  if (templateOf(page) === 'landing') return { frame: await { lean: buildLeanWelcome, premium: buildPremiumWelcome, classic: buildClassicWelcome }[structureOf(experienceKey)](experienceKey), controls: null };
  const isLean = structureOf(experienceKey) === 'lean';
  const contentX = isLean ? (isSidebarClosed ? 120 : 300) : structureOf(experienceKey) === 'premium' ? 96 : 240;
  const contentWidth = isLean ? 1440 - contentX - 60 : structureOf(experienceKey) === 'premium' ? 1248 : 960;
  const shellTop = isLean ? 0 : structureOf(experienceKey) === 'premium' ? 72 : 150;
  const { body, controls } = await buildPageBody(page, experienceKey, contentWidth, 'laptop');
  place(frame, body, contentX, shellTop + 48);
  if (isLean) {
    const sidebar = await buildLeanSidebarShell(page, 900, isSidebarClosed);
    place(frame, sidebar, 0, 0);
    if (isSidebarClosed) place(frame, named(await buildMenuSeal(), 'toggle:open'), 24, 24);
    fitHeight(frame, 900, [body]);
    sidebar.resize(sidebar.width, frame.height);
  } else {
    place(frame, structureOf(experienceKey) === 'premium' ? await buildTopBarShell(page, 1440) : await buildMastheadShell(page, 1440), 0, 0);
    fitHeight(frame, 900, [body]);
  }
  return { frame, controls };
}

async function buildPhonePage(page, experienceKey) {
  if (templateOf(page) === 'landing') return { frame: await buildMobileWelcome(experienceKey), controls: null };
  const frame = plainFrame(`${TOKENS.experiences[experienceKey].name} · ${page.title} · Phone`, 390, 844);
  await fill(frame, 'background');
  const { body, controls } = await buildPageBody(page, experienceKey, 358, 'phone');
  place(frame, await buildPhoneHeader(experienceKey, page, 390), 0, 0);
  place(frame, body, 16, 80);
  fitHeight(frame, 844, [body]);
  frame.resize(390, frame.height + 72);
  const tabs = await buildPhoneTabs(experienceKey, page);
  place(frame, tabs, structureOf(experienceKey) === 'premium' ? 16 : 0, frame.height - (structureOf(experienceKey) === 'premium' ? 80 : 64));
  return { frame, controls };
}

async function buildTabletPage(page, experienceKey) {
  const frame = plainFrame(`${TOKENS.experiences[experienceKey].name} · ${page.title} · Tablet`, 834, 1112);
  await fill(frame, 'background');
  const { body, controls } = await buildPageBody(page, experienceKey, 770, 'tablet');
  place(frame, await buildPhoneHeader(experienceKey, page, 834), 0, 0);
  place(frame, body, 32, 88);
  fitHeight(frame, 1112, [body]);
  return { frame, controls };
}

async function buildOverlay(name, title, items, width) {
  const frame = plainFrame(name, width, 10);
  frame.cornerRadius = T.radius.md;
  await fill(frame, 'surface');
  await frame.setStrokeStyleIdAsync(paintStyles.border.id);
  frame.strokeWeight = 1;
  await shadow(frame, 'raised');
  const column = autoLayout('Items', 'VERTICAL', { gap: T.spacing.xs, padding: T.spacing.md });
  column.resize(width, 10);
  column.counterAxisSizingMode = 'FIXED';
  column.primaryAxisSizingMode = 'AUTO';
  column.appendChild(await text(title, 'headline', 'primaryDark'));
  for (const [label, route] of items) {
    const row = autoLayout(label, 'HORIZONTAL', { paddingX: T.spacing.sm, paddingY: 12, radius: T.radius.sm });
    row.appendChild(named(await text(label, 'bodyStrong', /delete|block|report|withdraw|remove|leave/i.test(label) ? 'danger' : 'text'), route ? `nav:${route}|${label}` : `option:${label}`));
    append(column, row, 'FILL');
  }
  column.appendChild(named(await text('Close', 'bodyStrong', 'primary'), 'close'));
  place(frame, column, 0, 0);
  frame.resize(width, column.height);
  return frame;
}

async function buildMenuOverlay(experienceKey, device) {
  const items = MEMBER_NAVIGATION.reduce((all, group) => all.concat(group[1]), []);
  return buildOverlay(`${TOKENS.experiences[experienceKey].name} · Menu · ${device}`, structureOf(experienceKey) === 'lean' ? 'Menu' : 'All sections', items, 320);
}

async function buildAnnotation(page, experienceKey, laptopControls, phoneControls) {
  const budget = UX_STANDARDS.experiences[structureOf(experienceKey)].budget;
  const lines = [
    ['Experience', `${TOKENS.experiences[experienceKey].name} (${TOKENS.experiences[experienceKey].layout})`],
    ['Template', page.template || templateOf(page)],
    ['Must show', page.mustShow.join(' · ')],
    ['Primary action', page.primary],
    ['Visible laptop', laptopControls ? `${laptopControls.visibleCount} of max ${budget.laptop.max}` : 'Landing'],
    ['Visible phone', phoneControls ? `${phoneControls.visibleCount} of max ${budget.mobile.max}` : 'Landing'],
    ['More popup', (laptopControls ? laptopControls.overflow : page.overflow).join(', ') || 'None'],
    ['Rules', 'UX-01 · UX-02 · UX-03 · UX-06 · UX-09'],
  ];
  const card = autoLayout(`Notes · ${page.title}`, 'VERTICAL', { gap: T.spacing.sm, padding: T.spacing.lg, radius: T.radius.md });
  card.resize(420, 10);
  card.counterAxisSizingMode = 'FIXED';
  card.primaryAxisSizingMode = 'AUTO';
  await fill(card, 'surfaceMuted');
  card.appendChild(await wrappedText(`${page.title}  ${page.route}`, 'headline', 'primaryDark', 372));
  for (const [label, value] of lines) {
    card.appendChild(await wrappedText(label.toUpperCase(), 'overline', 'gold', 372));
    card.appendChild(await wrappedText(value, 'body', 'text', 372));
  }
  return card;
}

function sectionFor(page, name, x, y) {
  const section = markGenerated(figma.createSection());
  section.name = name;
  page.appendChild(section);
  section.x = x;
  section.y = y;
  return section;
}

async function buildExperienceCover(experienceKey) {
  const experience = TOKENS.experiences[experienceKey];
  const budget = UX_STANDARDS.experiences[structureOf(experienceKey)].budget;
  const card = autoLayout(`${experience.name} · cover`, 'VERTICAL', { gap: T.spacing.md, padding: T.spacing.xl, radius: T.radius.lg });
  card.resize(1440, 10);
  card.counterAxisSizingMode = 'FIXED';
  card.primaryAxisSizingMode = 'AUTO';
  await fill(card, 'surface');
  const onDark = false;
  card.appendChild(await text(`${experience.name.toUpperCase()} · ${experience.layout.toUpperCase()} STRUCTURE · PUBLIC PORTAL`, 'overline', 'gold'));
  card.appendChild(await text(experience.label, 'displayLarge', onDark ? 'onPrimary' : 'primaryDark'));
  card.appendChild(await wrappedText(`${experience.concept}  ${UX_STANDARDS.experiences[structureOf(experienceKey)].structure}`, 'body', onDark ? 'goldLight' : 'mutedText', 1300));
  card.appendChild(await text(`Action budget: laptop ${budget.laptop.min}-${budget.laptop.max} · tablet ${budget.tablet.min}-${budget.tablet.max} · phone ${budget.mobile.min}-${budget.mobile.max}. Prototype: press Play on this section's flow.`, 'bodyStrong', onDark ? 'onPrimary' : 'text'));
  return card;
}

async function buildPortalMotionSpec() {
  return buildSectionCard('Motion · whole application', 900, PORTAL_MOTION);
}

async function buildStatesBoard(experienceKey) {
  const row = autoLayout('States · list template', 'HORIZONTAL', { gap: T.spacing.xl });
  for (const [title, body, action] of [['Loading', 'Skeleton cards shimmer, then cross-fade to content (200 ms).', null], ['Empty', 'No matches yet today. Widen your preferences or check back tomorrow.', 'Edit preferences'], ['Error', 'We could not load your matches. Check your connection.', 'Try again']]) {
    const frame = autoLayout(`${TOKENS.experiences[experienceKey].name} · ${title}`, 'VERTICAL', { gap: T.spacing.md, padding: T.spacing.lg, radius: T.radius.md });
    frame.resize(420, 10);
    frame.counterAxisSizingMode = 'FIXED';
    frame.primaryAxisSizingMode = 'AUTO';
    await fill(frame, 'surface');
    frame.appendChild(await text(title, 'headline', title === 'Error' ? 'danger' : 'primaryDark'));
    for (let index = 0; index < (title === 'Loading' ? 3 : 0); index += 1) {
      const bar = figma.createRectangle();
      bar.resize(index === 2 ? 220 : 372, 18);
      bar.cornerRadius = 6;
      await fill(bar, 'surfaceMuted');
      frame.appendChild(bar);
    }
    append(frame, await wrappedText(body, 'body', 'mutedText', 372), 'FILL');
    if (action) frame.appendChild(await buildButton(title === 'Error' ? 'Primary' : 'Secondary', action));
    row.appendChild(frame);
  }
  return row;
}

async function linkNode(node, destination, navigation, transition) {
  await node.setReactionsAsync([{ trigger: { type: 'ON_CLICK' }, actions: [{ type: 'NODE', destinationId: destination.id, navigation, transition, resetScrollPosition: navigation === 'NAVIGATE' }] }]);
}

function smartAnimate(duration) {
  return { type: 'SMART_ANIMATE', easing: { type: 'EASE_OUT' }, duration };
}

const WIRING_FAILURES = [];

async function wireNode(frame, node, target) {
  if (node.name === 'close') await node.setReactionsAsync([{ trigger: { type: 'ON_CLICK' }, actions: [{ type: 'CLOSE' }] }]);
  else if (target && target.frame === frame) return;
  else if (target && target.isOverlay) await linkNode(node, target.frame, 'OVERLAY', { type: 'DISSOLVE', easing: { type: 'EASE_OUT' }, duration: 0.16 });
  else if (target) await linkNode(node, target.frame, 'NAVIGATE', smartAnimate(node.name.indexOf('toggle:') === 0 ? 0.26 : 0.22));
}

async function wireFrame(frame, lookup) {
  for (const node of frame.findAll((child) => /^(nav:|go:|more$|menu$|toggle:|close$)/.test(child.name))) {
    try {
      await wireNode(frame, node, lookup(node.name));
    } catch (error) {
      WIRING_FAILURES.push(`${frame.name} → ${node.name}: ${error.message}`);
    }
  }
}

function lookupFor(frames, experienceKey, device, page) {
  return (name) => {
    const route = name.indexOf('nav:') === 0 ? name.slice(4).split('|')[0] : name.indexOf('go:') === 0 ? name.slice(3) : null;
    if (route) return frames[frameKey(experienceKey, device, route)] ? { frame: frames[frameKey(experienceKey, device, route)] } : null;
    if (name === 'more' && page) return frames[`${experienceKey}|more|${page.route}`] ? { frame: frames[`${experienceKey}|more|${page.route}`], isOverlay: true } : null;
    if (name === 'menu') return { frame: frames[`${experienceKey}|menu|${device}`] || frames[`${experienceKey}|menu|phone`], isOverlay: true };
    if (name === 'toggle:closed') return page && page.route === '/matches' && frames[`${experienceKey}|closed`] ? { frame: frames[`${experienceKey}|closed`] } : null;
    if (name === 'toggle:open') return { frame: frames[frameKey(experienceKey, 'laptop', '/matches')] };
    return null;
  };
}

async function buildExperienceSection(page, experienceKey, x, y, frames, flows) {
  activateTheme(experienceThemeKey(experienceKey));
  const section = sectionFor(page, `${TOKENS.experiences[experienceKey].name} · Public Portal · ${TOKENS.experiences[experienceKey].layout} structure`, x, y);
  let cursor = 120;
  const cover = await buildExperienceCover(experienceKey);
  place(section, cover, 80, cursor);
  const motion = await buildPortalMotionSpec();
  place(section, motion, 1600, cursor);
  cursor += Math.max(cover.height, motion.height) + 160;
  const menu = await buildMenuOverlay(experienceKey, 'laptop');
  place(section, menu, 80, cursor);
  frames[`${experienceKey}|menu|laptop`] = menu;
  const phoneMenu = await buildMenuOverlay(experienceKey, 'phone');
  place(section, phoneMenu, 440, cursor);
  frames[`${experienceKey}|menu|phone`] = phoneMenu;
  const states = await buildStatesBoard(experienceKey);
  place(section, states, 860, cursor);
  cursor += Math.max(menu.height, states.height) + 160;
  const rows = [];
  for (const uxPage of portalPages()) {
    const laptop = await buildLaptopPage(uxPage, experienceKey, false);
    const phone = await buildPhonePage(uxPage, experienceKey);
    place(section, laptop.frame, 80, cursor);
    place(section, phone.frame, 1620, cursor);
    frames[frameKey(experienceKey, 'laptop', uxPage.route)] = laptop.frame;
    frames[frameKey(experienceKey, 'phone', uxPage.route)] = phone.frame;
    const tablet = TABLET_EXAMPLES.includes(uxPage.route) ? await buildTabletPage(uxPage, experienceKey) : null;
    if (tablet) {
      place(section, tablet.frame, 2110, cursor);
      frames[frameKey(experienceKey, 'tablet', uxPage.route)] = tablet.frame;
    }
    const overflow = laptop.controls ? laptop.controls.overflow.concat(phone.controls.overflow.filter((item) => !laptop.controls.overflow.includes(item))) : uxPage.overflow;
    let rowHeight = Math.max(laptop.frame.height, phone.frame.height, tablet ? tablet.frame.height : 0);
    if (overflow.length) {
      const popup = await buildOverlay(`${TOKENS.experiences[experienceKey].name} · More · ${uxPage.title}`, 'More options', overflow.map((item) => [item.replace(/\s*\(.*\)/, ''), null]), 320);
      place(section, popup, 3044, cursor);
      frames[`${experienceKey}|more|${uxPage.route}`] = popup;
      rowHeight = Math.max(rowHeight, popup.height);
    }
    const note = await buildAnnotation(uxPage, experienceKey, laptop.controls, phone.controls);
    place(section, note, 3464, cursor);
    rows.push({ page: uxPage, laptop: laptop.frame, phone: phone.frame, tablet: tablet ? tablet.frame : null });
    cursor += Math.max(rowHeight, note.height) + 200;
  }
  if (structureOf(experienceKey) === 'lean') {
    const matches = portalPages().find((item) => item.route === '/matches');
    const closed = await buildLaptopPage(matches, experienceKey, true);
    place(section, closed.frame, 80, cursor);
    frames[`${experienceKey}|closed`] = closed.frame;
    rows.push({ page: matches, laptop: closed.frame, phone: null });
    cursor += closed.frame.height + 200;
  }
  section.resizeWithoutConstraints(3980, cursor);
  await fill(section, 'background');
  for (const row of rows) {
    await wireFrame(row.laptop, lookupFor(frames, experienceKey, 'laptop', row.page));
    if (row.phone) await wireFrame(row.phone, lookupFor(frames, experienceKey, 'phone', row.page));
    if (row.tablet) await wireFrame(row.tablet, lookupFor(frames, experienceKey, 'tablet', row.page));
  }
  for (const overlay of Object.keys(frames).filter((key) => key.indexOf(`${experienceKey}|more|`) === 0)) {
    await wireFrame(frames[overlay], lookupFor(frames, experienceKey, 'laptop', null));
  }
  await wireFrame(menu, lookupFor(frames, experienceKey, 'laptop', null));
  await wireFrame(phoneMenu, lookupFor(frames, experienceKey, 'phone', null));
  flows.push({ nodeId: frames[frameKey(experienceKey, 'laptop', '/')].id, name: `${TOKENS.experiences[experienceKey].name} · Public Portal · laptop` });
  flows.push({ nodeId: frames[frameKey(experienceKey, 'phone', '/')].id, name: `${TOKENS.experiences[experienceKey].name} · Public Portal · phone` });
  return cursor;
}

async function buildPublicPortalExperiences(page, top) {
  const frames = {};
  const flows = [];
  let x = 0;
  for (const experienceKey of Object.keys(TOKENS.experiences || {}).filter((key) => TOKENS.experiences[key].drawsScreens !== false && isInRun(TOKENS.experiences[key].mode))) {
    await buildExperienceSection(page, experienceKey, x, top, frames, flows);
    x += 4300;
  }
  // Figma rejects two starting points on the same frame, so a re-run drops any
  // existing flow that shares a name or a frame with a new one, and keeps one
  // flow per frame among the new ones.
  const newFlows = flows.filter((flow, index) => flows.findIndex((other) => other.nodeId === flow.nodeId) === index);
  const kept = (page.flowStartingPoints || []).filter((flow) => !newFlows.some((added) => added.name === flow.name || added.nodeId === flow.nodeId));
  page.flowStartingPoints = kept.filter((flow, index) => kept.findIndex((other) => other.nodeId === flow.nodeId) === index).concat(newFlows);
  activateTheme('public');
  return Object.keys(frames).length;
}
