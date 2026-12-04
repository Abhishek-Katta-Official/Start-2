import type { PreferenceField } from './PreferenceField';
import type { PreferenceSection } from './PreferenceSection';

export interface PreferenceConfiguration {
  version: string;
  sections: PreferenceSection[];
  fields: PreferenceField[];
}
