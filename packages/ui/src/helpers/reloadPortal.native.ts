import { DevSettings } from 'react-native';

export function reloadPortal(): boolean {
  if (!__DEV__) return false;
  DevSettings.reload();
  return true;
}