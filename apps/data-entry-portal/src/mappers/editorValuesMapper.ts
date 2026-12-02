import { editorFields } from '../constants/editorTabs';
import { fieldKey } from '../helpers/fieldKey';
import { toNumberOrNull } from '../helpers/toNumberOrNull';
import type { EditorField } from '../types/EditorField';
import type { EditorSource } from '../types/EditorSource';
import type { MemberRecordSources } from '../types/MemberRecordSources';
import type { EditorValues } from '../types/forms/EditorValues';

type SourceObject = Record<string, unknown> | undefined;

const sourcesOf = ({ account, profile, preferences }: MemberRecordSources): Record<EditorSource, SourceObject> => ({
  account: (account ?? undefined) as SourceObject,
  basic: profile?.basic as SourceObject,
  personal: profile?.personal as SourceObject,
  family: profile?.family as SourceObject,
  career: profile?.career as SourceObject,
  lifestyle: profile?.lifestyle as SourceObject,
  horoscope: profile?.horoscope as SourceObject,
  contact: profile?.contact as SourceObject,
  preferences: (preferences ?? undefined) as SourceObject,
});

const toFormValue = (field: EditorField, value: unknown): string | string[] =>
  field.kind === 'multi' ? ((value as string[] | undefined) ?? []) : field.kind === 'toggle' ? (value ? 'Yes' : 'No') : value === null || value === undefined ? '' : String(value);

const toRequestValue = (field: EditorField, value: string | string[]) =>
  field.kind === 'multi' ? value : field.kind === 'toggle' ? value === 'Yes' : field.kind === 'number' ? toNumberOrNull(value as string) : (value as string).trim() || null;

export const mapEditorValues = (record: MemberRecordSources): EditorValues => {
  const sources = sourcesOf(record);
  return Object.fromEntries(editorFields.map((field) => [fieldKey(field), toFormValue(field, sources[field.source]?.[field.key])]));
};

export const mapSourceBody = (values: EditorValues, source: EditorSource): Record<string, unknown> =>
  Object.fromEntries(editorFields.filter((field) => field.source === source && !field.isReadOnly).map((field) => [field.key, toRequestValue(field, values[fieldKey(field)])]));

export const listChangedKeys = (original: EditorValues, values: EditorValues) =>
  Object.keys(values).filter((key) => JSON.stringify(values[key]) !== JSON.stringify(original[key]));

export const listChangedSources = (original: EditorValues, values: EditorValues): EditorSource[] =>
  [...new Set(listChangedKeys(original, values).map((key) => key.split('.')[0] as EditorSource))];
