import type { ColorModePreference } from '../types/ColorModePreference';
import { colorModePreferenceStore } from './colorModePreferenceStore';
import { reloadPortal } from './reloadPortal';

export function applyColorModePreference(preference: ColorModePreference): boolean {
  colorModePreferenceStore.write(preference);
  return reloadPortal();
}