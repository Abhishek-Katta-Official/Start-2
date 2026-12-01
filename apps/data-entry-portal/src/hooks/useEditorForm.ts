import { useCallback, useEffect, useState } from 'react';
import type { EditorValues } from '../types/forms/EditorValues';

export function useEditorForm(original: EditorValues) {
  const [values, setValues] = useState(original);
  useEffect(() => setValues(original), [original]);
  const setField = useCallback((key: string, value: string | string[]) => setValues((current) => ({ ...current, [key]: value })), []);
  return { values, setField, reset: () => setValues(original) };
}
