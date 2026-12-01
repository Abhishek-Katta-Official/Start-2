import { portalThemes } from '@matrimony/config';
import type { ThemeCardProps } from '@matrimony/ui';
import { managedPortals } from '../constants/managedPortals';

export const mapThemeCards = (selectedPortalName: string): (ThemeCardProps & { key: string })[] =>
  managedPortals.map((portal) => {
    const theme = portalThemes[portal.themeKey];
    return {
      key: portal.key,
      portalName: portal.name,
      label: theme.label,
      concept: theme.concept,
      swatches: [theme.colors.primaryDark, theme.colors.primary, theme.colors.gold, theme.colors.primaryLight, theme.colors.background],
      isSelected: portal.name === selectedPortalName,
    };
  });
