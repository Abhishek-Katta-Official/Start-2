import type { PreferenceField, PreferenceFieldOverride } from '@matrimony/api-client';
import type { DataTableRow } from '@matrimony/ui';
import type { PreferenceFieldSettingValues } from '../types/forms/PreferenceFieldSettingValues';

export const preferenceSections = ['Basic', 'Religion', 'Education', 'Career', 'Location', 'Lifestyle', 'Family', 'Horoscope'];

export const emptyPreferenceFieldSetting: PreferenceFieldSettingValues = {
  scope: 'Platform', scopeName: '', section: 'Basic', fieldCode: 'AGE', label: '', helpText: '', displayOrder: '',
  visible: 'Inherit', enabled: 'Inherit', required: 'Inherit', searchable: 'Inherit', scorable: 'Inherit', modes: [], defaultMode: '', minValue: '', maxValue: '', summary: '',
};

const toTri = (value: boolean | null | undefined) => (value === true ? 'Yes' : value === false ? 'No' : 'Inherit');

const fromTri = (value: string) => (value === 'Yes' ? true : value === 'No' ? false : null);

const toText = (value: number | string | null | undefined) => (value === null || value === undefined ? '' : String(value));

const toNumber = (value: string) => (value.trim() === '' || Number.isNaN(Number(value)) ? null : Number(value));

export const mapPreferenceFieldSettingForm = (current: PreferenceFieldSettingValues, setting: PreferenceFieldOverride | undefined, fieldCode: string): PreferenceFieldSettingValues => ({
  ...current, fieldCode, label: setting?.label ?? '', helpText: setting?.helpText ?? '', displayOrder: toText(setting?.displayOrder),
  visible: toTri(setting?.visible), enabled: toTri(setting?.enabled), required: toTri(setting?.required), searchable: toTri(setting?.searchable), scorable: toTri(setting?.scorable),
  modes: setting?.modes ?? [], defaultMode: setting?.defaultMode ?? '', minValue: toText(setting?.minValue), maxValue: toText(setting?.maxValue),
});

export const mapPreferenceOverride = (values: PreferenceFieldSettingValues): PreferenceFieldOverride => ({
  fieldCode: values.fieldCode, label: values.label.trim() || null, helpText: values.helpText.trim() || null, displayOrder: toNumber(values.displayOrder),
  visible: fromTri(values.visible), enabled: fromTri(values.enabled), required: fromTri(values.required), searchable: fromTri(values.searchable), scorable: fromTri(values.scorable),
  modes: values.modes.length > 0 ? values.modes : null, defaultMode: values.defaultMode || null, minValue: toNumber(values.minValue), maxValue: toNumber(values.maxValue),
});

export const replacePreferenceOverride = (existing: readonly PreferenceFieldOverride[], values: PreferenceFieldSettingValues): PreferenceFieldOverride[] =>
  [...existing.filter((setting) => setting.fieldCode !== values.fieldCode), mapPreferenceOverride(values)];

export const removePreferenceOverride = (existing: readonly PreferenceFieldOverride[], fieldCode: string): PreferenceFieldOverride[] =>
  existing.filter((setting) => setting.fieldCode !== fieldCode);

const describeRange = (field: PreferenceField) => (field.minValue !== null || field.maxValue !== null ? `${field.minValue ?? '…'}–${field.maxValue ?? '…'}` : '—');

export const preferenceFieldColumns = ['Field', 'Label', 'State', 'Modes', 'Range', 'Set here'] as const;

export const mapPreferenceFieldRows = (fields: readonly PreferenceField[], overrides: readonly PreferenceFieldOverride[], section: string, onSelect: (code: string) => void): DataTableRow[] =>
  fields.filter((field) => field.section === section).map((field) => ({
    key: field.code,
    cells: [field.code + (field.isSensitive ? ' (sensitive)' : ''), field.label, [field.visible && field.enabled ? 'On' : 'Off', field.required ? 'Required' : 'Optional', field.isLockedOff ? 'Locked' : ''].filter(Boolean).join(' · '), field.modes.join(', '), describeRange(field), overrides.some((setting) => setting.fieldCode === field.code) ? 'Override' : 'Inherited'],
    onPress: () => onSelect(field.code),
  }));
