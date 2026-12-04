import type { PreferenceCriterion, PreferenceField } from '@matrimony/api-client';
import { mapPreferenceFieldForm } from '../mappers/preferenceFieldMapper';
import { useFormState } from './useFormState';

export function usePreferenceFieldForm(field: PreferenceField, criterion: PreferenceCriterion | undefined) {
  return useFormState(mapPreferenceFieldForm(field, criterion));
}
