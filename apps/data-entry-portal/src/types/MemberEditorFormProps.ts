import type { EditorTab } from './EditorTab';
import type { EditorValues } from './forms/EditorValues';

export interface MemberEditorFormProps {
  tab: EditorTab;
  values: EditorValues;
  editedKeys: ReadonlySet<string>;
  onChange: (key: string, value: string | string[]) => void;
}
