import * as SecureStore from 'expo-secure-store';
import { colorModeStorageKey } from '../constants/colorModeStorageKey';
import type { ColorModePreference } from '../types/ColorModePreference';
import { toColorModePreference } from './toColorModePreference';

export const colorModePreferenceStore = {
  read: (): ColorModePreference => toColorModePreference(SecureStore.getItem(colorModeStorageKey)),
  write: (preference: ColorModePreference): void => SecureStore.setItem(colorModeStorageKey, preference),
};