import type { PreferenceSet } from '@matrimony/api-client';
import type { PreferenceManagement } from './PreferenceManagement';

export interface PreferencePanelProps {
  management: PreferenceManagement;
  preference: PreferenceSet;
}
