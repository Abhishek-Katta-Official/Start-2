import type { PreferenceCriterion, PreferenceField } from '@matrimony/api-client';
import type { PreferenceManagement } from './PreferenceManagement';

export interface PreferenceFieldEditorProps {
  management: PreferenceManagement;
  field: PreferenceField;
  criterion: PreferenceCriterion | undefined;
}
