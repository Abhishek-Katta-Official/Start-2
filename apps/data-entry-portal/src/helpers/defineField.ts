import type { EditorField } from '../types/EditorField';
import type { EditorFieldKind } from '../types/EditorFieldKind';
import type { EditorSource } from '../types/EditorSource';

export const defineField = (source: EditorSource, key: string, label: string, kind: EditorFieldKind = 'text', extra: Partial<EditorField> = {}): EditorField =>
  ({ source, key, label, kind, ...extra });
