import type { PrivacyChoiceGroupDefinition } from './PrivacyChoiceGroupDefinition';

export interface PrivacyChoiceGroupProps {
  group: PrivacyChoiceGroupDefinition;
  value: string;
  onChange: (value: string) => void;
}
