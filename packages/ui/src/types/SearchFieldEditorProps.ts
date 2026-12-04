import type { SearchField } from '@matrimony/api-client';
import type { SearchFieldValue } from './SearchFieldValue';

export interface SearchFieldEditorProps {
  field: SearchField;
  value: SearchFieldValue;
  onChange: (value: SearchFieldValue) => void;
}
