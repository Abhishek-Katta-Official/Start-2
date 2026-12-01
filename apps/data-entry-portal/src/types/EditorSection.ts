import type { EditorField } from './EditorField';

export interface EditorSection {
  title: string;
  fields: readonly EditorField[];
}
