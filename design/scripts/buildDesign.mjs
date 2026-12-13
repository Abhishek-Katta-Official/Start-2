import { mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';

const designFolder = join(import.meta.dirname, '..');
const repositoryRoot = join(designFolder, '..');
const readTokenFile = (fileName) => JSON.parse(readFileSync(join(designFolder, 'tokens', fileName), 'utf8'));
const publicTokens = readTokenFile('tokens.json');
const staffPortals = readTokenFile('staffPortals.json');
const tokens = { ...publicTokens, themes: { ...publicTokens.themes, ...staffPortals.themes } };
const screens = [...readTokenFile('screens.json'), ...staffPortals.screens];
const configFolder = join(repositoryRoot, 'packages', 'config', 'src');

const expoWeightNames = { 400: 'Regular', 500: 'Medium', 600: 'SemiBold', 700: 'Bold' };

const expoFontName = (fonts, fontKey, weight) => `${fonts[fontKey].expoFamily}_${weight}${expoWeightNames[weight]}`;

const hexToRgba = (hex, opacity) => {
  const value = hex.replace('#', '');
  const channels = [0, 2, 4].map((offset) => parseInt(value.slice(offset, offset + 2), 16));
  return `rgba(${channels.join(', ')}, ${opacity})`;
};

const writeConstant = (folder, fileName, constantName, value) =>
  writeFileSync(join(folder, fileName), `export const ${constantName} = ${JSON.stringify(value, null, 2)} as const;\n`);

function resolveTheme(key) {
  const theme = tokens.themes[key];
  const overrides = theme.overrides ?? {};
  return {
    meta: { key, name: theme.name, label: theme.label, navigation: theme.navigation },
    color: Object.fromEntries(Object.entries(tokens.color).map(([colorKey, token]) => [colorKey, overrides.color?.[colorKey] ?? token.value])),
    gradient: { ...tokens.gradient, ...overrides.gradient },
    font: { ...tokens.font, ...overrides.font },
    spacing: { ...tokens.spacing, ...overrides.spacing },
    radius: { ...tokens.radius, ...overrides.radius },
    shadow: { ...tokens.shadow, ...overrides.shadow },
  };
}

function readHoverImages() {
  const patterns = tokens.buttonHover ? tokens.buttonHover.patterns : {};
  return Object.fromEntries(Object.entries(patterns).map(([key, pattern]) => [key, readFileSync(join(repositoryRoot, pattern.file)).toString('base64')]));
}

function buildPlugin() {
  const source = readFileSync(join(designFolder, 'figma-plugin', 'src', 'plugin.js'), 'utf8');
  const extras = ['textileMotifs.js', 'buttonHover.js', 'experiences.js', 'publicPortalDesigns.js'].map((file) => readFileSync(join(designFolder, 'figma-plugin', 'src', file), 'utf8'));
  const declared = (code) => [...code.matchAll(/^(?:async )?function (\w+)|^(?:const|let) (\w+)/gm)].map((match) => match[1] || match[2]);
  const names = [source, ...extras].flatMap(declared);
  const clashes = names.filter((name, index) => names.indexOf(name) !== index);
  if (clashes.length) {
    throw new Error(`Figma plugin files define ${[...new Set(clashes)].join(', ')} more than once; rename them`);
  }
  const uxStandards = readFileSync(join(designFolder, 'ux', 'uxStandards.json'), 'utf8');
  const bundle = [
    `const TOKENS = ${JSON.stringify(tokens)};`,
    `const SCREENS = ${JSON.stringify(screens)};`,
    `const UX_STANDARDS = ${uxStandards.trim()};`,
    `const TEXTILE_HOVER_IMAGES = ${JSON.stringify(readHoverImages())};`,
    ...extras,
    source,
  ].join('\n');

  mkdirSync(join(designFolder, 'figma-plugin', 'dist'), { recursive: true });
  writeFileSync(join(designFolder, 'figma-plugin', 'dist', 'code.js'), bundle);
}

function buildSkinTokens(themeKey) {
  const isTextileEnabled = tokens.themes[themeKey].textile === true;
  const hover = tokens.buttonHover;
  return {
    isTextileEnabled,
    threads: { light: tokens.textile.threads, dark: tokens.modes.dark.textileThreads ?? tokens.modes.textileThreads ?? tokens.textile.threads },
    buttonHover: isTextileEnabled && hover ? {
      signature: hover.signature[themeKey] ?? hover.signature.lean,
      celebration: hover.celebration,
      overlay: hover.overlay,
      durationMs: hover.motion.durationMs,
      minimumHeight: 36,
    } : null,
  };
}

function writeThemeFiles(theme, folder, sharedPath) {
  mkdirSync(folder, { recursive: true });
  writeConstant(folder, 'colors.ts', 'colors', theme.color);
  writeConstant(folder, 'gradients.ts', 'gradients', Object.fromEntries(
    Object.entries(theme.gradient).map(([key, gradient]) => [key, { colors: [gradient.from, gradient.to], angle: gradient.angle }]),
  ));
  writeConstant(folder, 'typography.ts', 'typography', Object.fromEntries(Object.entries(tokens.typography).map(([key, style]) => [key, {
    fontFamily: expoFontName(theme.font, style.font, style.weight),
    fontSize: style.size,
    lineHeight: style.lineHeight,
    letterSpacing: style.letterSpacing,
    ...(key === 'overline' ? { textTransform: 'uppercase' } : {}),
  }])));
  writeConstant(folder, 'spacing.ts', 'spacing', theme.spacing);
  writeConstant(folder, 'skinTokens.ts', 'skinTokens', buildSkinTokens(theme.meta.key));
  writeConstant(folder, 'radius.ts', 'radius', theme.radius);
  writeConstant(folder, 'shadows.ts', 'shadows', Object.fromEntries(Object.entries(theme.shadow).map(([key, shadow]) => [key, {
    boxShadow: `${shadow.x}px ${shadow.y}px ${shadow.blur}px ${shadow.spread}px ${hexToRgba(shadow.color, shadow.opacity)}`,
  }])));
  writeFileSync(join(folder, 'portalTheme.ts'), [
    `import type { PortalThemeSettings } from '${sharedPath}PortalThemeSettings';`,
    '',
    `export const portalTheme: PortalThemeSettings = ${JSON.stringify(theme.meta, null, 2)};`,
    '',
  ].join('\n'));
  writeFileSync(join(folder, 'index.ts'), [
    `export { breakpoints } from '${sharedPath}breakpoints';`,
    "export { colors } from './colors';",
    `export { fontFamilies } from '${sharedPath}fontFamilies';`,
    "export { gradients } from './gradients';",
    `export { layout } from '${sharedPath}layout';`,
    "export { portalTheme } from './portalTheme';",
    `export { portalThemes } from '${sharedPath}portalThemes';`,
    `export type { PortalThemeSettings } from '${sharedPath}PortalThemeSettings';`,
    "export { radius } from './radius';",
    "export { shadows } from './shadows';",
    "export { skinTokens } from './skinTokens';",
    "export { spacing } from './spacing';",
    "export { typography } from './typography';",
    '',
  ].join('\n'));
}

function buildSharedConfig() {
  mkdirSync(configFolder, { recursive: true });

  const themes = Object.keys(tokens.themes).map(resolveTheme);
  const fontWeights = Object.fromEntries(Object.keys(tokens.font).map((fontKey) => [
    fontKey,
    Object.fromEntries([...new Set(Object.values(tokens.typography).filter((style) => style.font === fontKey).map((style) => style.weight))]
      .map((weight) => [weight, expoFontName(tokens.font, fontKey, weight)])),
  ]));
  writeFileSync(join(configFolder, 'PortalThemeSettings.ts'), [
    'export interface PortalThemeSettings {',
    '  key: string;',
    '  name: string;',
    '  label: string;',
    "  navigation: 'light' | 'dark';",
    '}',
    '',
  ].join('\n'));
  writeConstant(configFolder, 'fontFamilies.ts', 'fontFamilies', fontWeights);
  writeConstant(configFolder, 'breakpoints.ts', 'breakpoints', tokens.breakpoint);
  writeConstant(configFolder, 'layout.ts', 'layout', tokens.layout);
  writeConstant(configFolder, 'portalThemes.ts', 'portalThemes', Object.fromEntries(themes.map((theme) => [theme.meta.key, {
    ...theme.meta,
    concept: tokens.themes[theme.meta.key].concept,
    colors: theme.color,
    gradients: Object.fromEntries(Object.entries(theme.gradient).map(([key, gradient]) => [key, { colors: [gradient.from, gradient.to], angle: gradient.angle }])),
    displayFont: theme.font.display.expoFamily,
    spacing: theme.spacing,
    radius: theme.radius,
  }])));
}

function buildAppConfig() {
  buildSharedConfig();
  writeThemeFiles(resolveTheme('public'), configFolder, './');
  for (const key of Object.keys(tokens.themes).filter((themeKey) => themeKey !== 'public')) {
    writeThemeFiles(resolveTheme(key), join(configFolder, 'themes', key), '../../');
  }
}

buildPlugin();
buildAppConfig();
console.log('Built design/figma-plugin/dist/code.js, packages/config/src and one theme folder per portal from design/tokens');
