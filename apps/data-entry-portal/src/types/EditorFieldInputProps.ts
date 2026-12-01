import type { EditorField } from './EditorField';

export interface EditorFieldInputProps {
  field: EditorField;
  value: string | string[];
  isEdited: boolean;
  onChange: (value: string | string[]) => void;
}
