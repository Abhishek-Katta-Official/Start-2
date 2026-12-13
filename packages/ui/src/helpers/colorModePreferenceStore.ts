import { colorModeStorageKey } from '../constants/colorModeStorageKey';
import type { ColorModePreference } from '../types/ColorModePreference';
import { toColorModePreference } from './toColorModePreference';

export const colorModePreferenceStore = {
  read: (): ColorModePreference => toColorModePreference(typeof localStorage === 'undefined' ? null : localStorage.getItem(colorModeStorageKey)),
  write: (preference: ColorModePreference): void => localStorage.setItem(colorModeStorageKey, preference),
};