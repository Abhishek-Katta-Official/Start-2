import { useState } from 'react';
import { applyColorModePreference } from '../helpers/applyColorModePreference';
import { colorModePreferenceStore } from '../helpers/colorModePreferenceStore';
import type { ColorModePreference } from '../types/ColorModePreference';
import type { ColorModeSetting } from '../types/ColorModeSetting';

export function useColorModePreference(): ColorModeSetting {
  const [preference, setPreference] = useState<ColorModePreference>(colorModePreferenceStore.read);
  const [needsRestart, setNeedsRestart] = useState(false);
  const choose = (next: ColorModePreference) => {
    setPreference(next);
    setNeedsRestart(!applyColorModePreference(next));
  };
  return { preference, needsRestart, choose };
}