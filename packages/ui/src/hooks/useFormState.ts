import { useCallback, useState } from 'react';
import type { FormState } from '../types/FormState';

export function useFormState<TValues extends object>(initialValues: TValues): FormState<TValues> {
  const [values, setValues] = useState(initialValues);
  const bind = useCallback(
    <TKey extends keyof TValues>(key: TKey) => (value: TValues[TKey]) => setValues((current) => ({ ...current, [key]: value })),
    [],
  );
  return { values, bind };
}
