import type { PreferenceCriterion } from './PreferenceCriterion';

export interface PreferenceTemplate {
  id: string;
  scope: string;
  scopeId: string | null;
  name: string;
  description: string | null;
  isPublished: boolean;
  isActive: boolean;
  publishedOn: string | null;
  criteria: PreferenceCriterion[];
}
