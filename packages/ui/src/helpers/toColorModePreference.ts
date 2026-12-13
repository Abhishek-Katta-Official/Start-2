import type { ColorModePreference } from '../types/ColorModePreference';

export function toColorModePreference(value: string | null | undefined): ColorModePreference {
  return value === 'light' || value === 'dark' ? value : 'system';
}