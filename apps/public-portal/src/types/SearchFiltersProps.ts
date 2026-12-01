import type { FormState } from '@matrimony/ui';
import type { SearchFormValues } from './forms/SearchFormValues';

export interface SearchFiltersProps {
  form: FormState<SearchFormValues>;
  onSearch: () => void;
}
