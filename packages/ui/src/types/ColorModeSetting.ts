import type { ColorModePreference } from './ColorModePreference';

export interface ColorModeSetting {
  preference: ColorModePreference;
  needsRestart: boolean;
  choose: (preference: ColorModePreference) => void;
}