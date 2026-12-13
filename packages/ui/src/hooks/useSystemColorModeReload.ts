import { useEffect } from 'react';
import { Appearance } from 'react-native';
import { colorMode, isColorModeSupported } from '@matrimony/config';
import { colorModePreferenceStore } from '../helpers/colorModePreferenceStore';
import { reloadPortal } from '../helpers/reloadPortal';
import { systemChangeSettleMs } from '../constants/systemChangeSettleMs';

function reloadWhenSystemChanges(scheme: string | null | undefined): void {
  const isKnownScheme = scheme === 'dark' || scheme === 'light';
  const followsSystem = colorModePreferenceStore.read() === 'system';
  if (isKnownScheme && followsSystem && scheme !== colorMode) reloadPortal();
}

export function useSystemColorModeReload(): void {
  useEffect(() => {
    if (!isColorModeSupported) return undefined;
    const subscription = Appearance.addChangeListener(() => setTimeout(() => reloadWhenSystemChanges(Appearance.getColorScheme()), systemChangeSettleMs));
    return () => subscription.remove();
  }, []);
}