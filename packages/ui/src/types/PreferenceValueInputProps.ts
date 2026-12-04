import type { PreferenceField } from '@matrimony/api-client';
import type { FormState } from './FormState';
import type { PreferenceFieldForm } from './PreferenceFieldForm';

export interface PreferenceValueInputProps {
  field: PreferenceField;
  form: FormState<PreferenceFieldForm>;
}
