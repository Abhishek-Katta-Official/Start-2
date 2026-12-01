import type { FieldChange } from '@matrimony/api-client';
import { listChangedKeys } from '../mappers/editorValuesMapper';
import type { EditorValues } from '../types/forms/EditorValues';
import { toFormKey } from './toFormKey';

const isRecent = (change: FieldChange) => change.status === 'Recorded' && Date.now() - new Date(change.changedOn).getTime() < 86_400_000;

export const listEditedKeys = (original: EditorValues, values: EditorValues, history: FieldChange[] | undefined) =>
  new Set([...listChangedKeys(original, values), ...(history ?? []).filter(isRecent).map(toFormKey)]);
