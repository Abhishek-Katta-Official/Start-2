import { colors, gradients, portalTheme } from '@matrimony/config';

const isLight = portalTheme.navigation === 'light';

export const shellPalette = {
  isLight,
  background: isLight ? ([colors.surface, colors.surface] as const) : gradients.hero.colors,
  brandText: isLight ? colors.primaryDark : colors.onPrimary,
  linkText: isLight ? colors.mutedText : colors.onPrimary,
  activeLinkText: isLight ? colors.primary : colors.goldLight,
  activeBackground: isLight ? colors.primaryLight : 'rgba(255, 253, 248, 0.09)',
  idleOpacity: isLight ? 1 : 0.8,
  divider: isLight ? colors.border : 'rgba(191, 148, 69, 0.35)',
};
