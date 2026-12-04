import type { PreferenceConfigurationRevision } from './PreferenceConfigurationRevision';
import type { PreferenceField } from './PreferenceField';
import type { PreferenceFieldOverride } from './PreferenceFieldOverride';

export interface PreferenceScopeConfiguration {
  scope: string;
  scopeId: string | null;
  revision: number;
  inherited: PreferenceField[];
  overrides: PreferenceFieldOverride[];
  effective: PreferenceField[];
  revisions: PreferenceConfigurationRevision[];
}
