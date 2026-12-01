import type { EditorFieldKind } from './EditorFieldKind';
import type { EditorSource } from './EditorSource';

export interface EditorField {
  source: EditorSource;
  key: string;
  label: string;
  kind: EditorFieldKind;
  options?: readonly string[];
  isRequired?: boolean;
  isReadOnly?: boolean;
}
