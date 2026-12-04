import type { SearchField } from '@matrimony/api-client';
import type { FormState } from '@matrimony/ui';
import type { SearchFieldSettingValues } from './forms/SearchFieldSettingValues';

export interface SearchFieldOverrideFormProps {
  form: FormState<SearchFieldSettingValues>;
  current: SearchField | undefined;
}
