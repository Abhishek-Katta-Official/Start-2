import { Appearance, Platform } from 'react-native';

export type ColorMode = 'light' | 'dark';

export const isColorModeSupported = false;

function readStoredPreference(): string | null {
  const holder = globalThis as { __matrimonyColorPreference?: string | null };
  const isBrowser = Platform.OS === 'web' && typeof document !== 'undefined';
  return isBrowser ? document.documentElement.dataset.colorPreference ?? null : holder.__matrimonyColorPreference ?? null;
}

function resolveColorMode(): ColorMode {
  const preference = readStoredPreference();
  if (preference === 'system') return Appearance.getColorScheme() === 'dark' ? 'dark' : 'light';
  return preference === 'dark' ? 'dark' : 'light';
}

export const colorMode: ColorMode = isColorModeSupported ? resolveColorMode() : 'light';
