import type { EditorField } from '../types/EditorField';

export const fieldKey = (field: EditorField) => `${field.source}.${field.key}`;
