import { mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';

const designFolder = join(import.meta.dirname, '..');
const repositoryRoot = join(designFolder, '..');
const tokens = JSON.parse(readFileSync(join(designFolder, 'tokens', 'tokens.json'), 'utf8'));
const screens = JSON.parse(readFileSync(join(designFolder, 'tokens', 'screens.json'), 'utf8'));
const configFolder = join(repositoryRoot, 'packages', 'config', 'src');

const expoWeightNames = { 400: 'Regular', 500: 'Medium', 600: 'SemiBold', 700: 'Bold' };

const expoFontName = (fontKey, weight) => `${tokens.font[fontKey].expoFamily}_${weight}${expoWeightNames[weight]}`;

const hexToRgba = (hex, opacity) => {
  const value = hex.replace('#', '');
  const channels = [0, 2, 4].map((offset) => parseInt(value.slice(offset, offset + 2), 16));
  return `rgba(${channels.join(', ')}, ${opacity})`;
};

const writeConstant = (fileName, constantName, value) =>
  writeFileSync(join(configFolder, fileName), `export const ${constantName} = ${JSON.stringify(value, null, 2)} as const;\n`);

function buildPlugin() {
  const source = readFileSync(join(designFolder, 'figma-plugin', 'src', 'plugin.js'), 'utf8');
  const bundle = [
    `const TOKENS = ${JSON.stringify(tokens)};`,
    `const SCREENS = ${JSON.stringify(screens)};`,
    source,
  ].join('\n');

  mkdirSync(join(designFolder, 'figma-plugin', 'dist'), { recursive: true });
  writeFileSync(join(designFolder, 'figma-plugin', 'dist', 'code.js'), bundle);
}

function buildAppConfig() {
  mkdirSync(configFolder, { recursive: true });

  writeConstant('colors.ts', 'colors', Object.fromEntries(Object.entries(tokens.color).map(([key, token]) => [key, token.value])));

  writeConstant('gradients.ts', 'gradients', Object.fromEntries(
    Object.entries(tokens.gradient).map(([key, gradient]) => [key, { colors: [gradient.from, gradient.to], angle: gradient.angle }]),
  ));

  const fontWeights = Object.fromEntries(Object.keys(tokens.font).map((fontKey) => [
    fontKey,
    Object.fromEntries([...new Set(Object.values(tokens.typography).filter((style) => style.font === fontKey).map((style) => style.weight))]
      .map((weight) => [weight, expoFontName(fontKey, weight)])),
  ]));
  writeConstant('fontFamilies.ts', 'fontFamilies', fontWeights);

  writeConstant('typography.ts', 'typography', Object.fromEntries(Object.entries(tokens.typography).map(([key, style]) => [key, {
    fontFamily: expoFontName(style.font, style.weight),
    fontSize: style.size,
    lineHeight: style.lineHeight,
    letterSpacing: style.letterSpacing,
    ...(key === 'overline' ? { textTransform: 'uppercase' } : {}),
  }])));

  writeConstant('spacing.ts', 'spacing', tokens.spacing);
  writeConstant('radius.ts', 'radius', tokens.radius);
  writeConstant('breakpoints.ts', 'breakpoints', tokens.breakpoint);
  writeConstant('layout.ts', 'layout', tokens.layout);

  writeConstant('portalThemes.ts', 'portalThemes', Object.fromEntries(Object.entries(tokens.themes).map(([key, theme]) => {
    const overrides = theme.overrides ?? {};
    return [key, {
      name: theme.name,
      label: theme.label,
      navigation: theme.navigation,
      colors: { ...Object.fromEntries(Object.entries(tokens.color).map(([colorKey, token]) => [colorKey, token.value])), ...overrides.color },
      gradients: Object.fromEntries(Object.entries({ ...tokens.gradient, ...overrides.gradient }).map(([gradientKey, gradient]) => [gradientKey, { colors: [gradient.from, gradient.to], angle: gradient.angle }])),
      displayFont: (overrides.font ?? tokens.font).display.expoFamily,
      spacing: { ...tokens.spacing, ...overrides.spacing },
      radius: { ...tokens.radius, ...overrides.radius },
    }];
  })));

  writeConstant('shadows.ts', 'shadows', Object.fromEntries(Object.entries(tokens.shadow).map(([key, shadow]) => [key, {
    boxShadow: `${shadow.x}px ${shadow.y}px ${shadow.blur}px ${shadow.spread}px ${hexToRgba(shadow.color, shadow.opacity)}`,
  }])));

  writeFileSync(join(configFolder, 'index.ts'), [
    "export { breakpoints } from './breakpoints';",
    "export { colors } from './colors';",
    "export { fontFamilies } from './fontFamilies';",
    "export { gradients } from './gradients';",
    "export { layout } from './layout';",
    "export { portalThemes } from './portalThemes';",
    "export { radius } from './radius';",
    "export { shadows } from './shadows';",
    "export { spacing } from './spacing';",
    "export { typography } from './typography';",
    '',
  ].join('\n'));
}

buildPlugin();
buildAppConfig();
console.log('Built design/figma-plugin/dist/code.js and packages/config/src from design/tokens');
