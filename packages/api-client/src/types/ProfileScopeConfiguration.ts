import type { ProfileField } from './ProfileField';
import type { ProfileFieldOverride } from './ProfileFieldOverride';

export interface ProfileScopeConfiguration {
  scope: 'Platform' | 'Tenant' | 'Branch';
  scopeId: string | null;
  overrides: ProfileFieldOverride[];
  inherited: ProfileField[];
  effective: ProfileField[];
  sectionWeights: Record<string, number>;
}
