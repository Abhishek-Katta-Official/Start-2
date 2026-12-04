import type { PreferenceField } from '@matrimony/api-client';
import type { FormState } from '@matrimony/ui';
import type { PreferenceFieldSettingValues } from './forms/PreferenceFieldSettingValues';

export interface PreferenceFieldOverrideFormProps {
  form: FormState<PreferenceFieldSettingValues>;
  inherited: PreferenceField | undefined;
}
