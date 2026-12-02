import type { ProfileField, ProfileFieldOverride } from '@matrimony/api-client';
import type { DataTableRow } from '@matrimony/ui';
import type { ProfileFieldSettingValues } from '../types/forms/ProfileFieldSettingValues';

export const profileSections = ['Basic', 'Personal', 'Family', 'Education', 'Career', 'Lifestyle', 'Horoscope', 'Photos', 'Contact'];

export const emptyProfileFieldSetting: ProfileFieldSettingValues = {
  scope: 'Platform', scopeName: '', section: 'Basic', fieldCode: 'basic.firstName', label: '', helpText: '', placeholder: '', displayOrder: '',
  visible: 'Inherit', editable: 'Inherit', required: 'Inherit', publiclyVisible: 'Inherit', searchable: 'Inherit', minValue: '', maxValue: '', minLength: '', maxLength: '', pattern: '',
};

const toTri = (value: boolean | null | undefined) => (value === true ? 'Yes' : value === false ? 'No' : 'Inherit');

const fromTri = (value: string) => (value === 'Yes' ? true : value === 'No' ? false : null);

const toText = (value: number | string | null | undefined) => (value === null || value === undefined ? '' : String(value));

const toNumber = (value: string) => (value.trim() === '' || Number.isNaN(Number(value)) ? null : Number(value));

export const mapProfileFieldForm = (current: ProfileFieldSettingValues, setting: ProfileFieldOverride | undefined, fieldCode: string): ProfileFieldSettingValues => ({
  ...current, fieldCode, label: setting?.label ?? '', helpText: setting?.helpText ?? '', placeholder: setting?.placeholder ?? '', displayOrder: toText(setting?.displayOrder),
  visible: toTri(setting?.visible), editable: toTri(setting?.editable), required: toTri(setting?.required), publiclyVisible: toTri(setting?.publiclyVisible), searchable: toTri(setting?.searchable),
  minValue: toText(setting?.minValue), maxValue: toText(setting?.maxValue), minLength: toText(setting?.minLength), maxLength: toText(setting?.maxLength), pattern: setting?.pattern ?? '',
});

export const mapProfileOverride = (values: ProfileFieldSettingValues): ProfileFieldOverride => ({
  fieldCode: values.fieldCode, label: values.label.trim() || null, helpText: values.helpText.trim() || null, placeholder: values.placeholder.trim() || null, displayOrder: toNumber(values.displayOrder),
  visible: fromTri(values.visible), editable: fromTri(values.editable), required: fromTri(values.required), publiclyVisible: fromTri(values.publiclyVisible), searchable: fromTri(values.searchable),
  minValue: toNumber(values.minValue), maxValue: toNumber(values.maxValue), minLength: toNumber(values.minLength), maxLength: toNumber(values.maxLength), pattern: values.pattern.trim() || null,
});

export const replaceOverride = (existing: readonly ProfileFieldOverride[], values: ProfileFieldSettingValues): ProfileFieldOverride[] =>
  [...existing.filter((setting) => setting.fieldCode !== values.fieldCode), mapProfileOverride(values)];

export const removeOverride = (existing: readonly ProfileFieldOverride[], fieldCode: string): ProfileFieldOverride[] =>
  existing.filter((setting) => setting.fieldCode !== fieldCode);

const describeLimits = (field: ProfileField) =>
  [field.minValue !== null || field.maxValue !== null ? `${field.minValue ?? '…'}–${field.maxValue ?? '…'}` : '', field.maxLength ? `≤${field.maxLength} chars` : '', field.pattern ? 'pattern' : ''].filter(Boolean).join(', ') || '—';

export const profileFieldColumns = ['Field', 'Label', 'Rules', 'Public', 'Limits', 'Set here'] as const;

export const mapProfileFieldRows = (fields: readonly ProfileField[], overrides: readonly ProfileFieldOverride[], section: string, onSelect: (code: string) => void): DataTableRow[] =>
  fields.filter((field) => field.section === section).map((field) => ({
    key: field.code,
    cells: [field.code, field.label === field.defaultLabel ? field.label : `${field.label} (was ${field.defaultLabel})`, [field.visible ? 'Visible' : 'Hidden', field.editable ? 'Editable' : 'Read-only', field.required ? 'Required' : 'Optional'].join(' · '), field.allowsPublic ? (field.publiclyVisible ? 'Shown' : 'Private') : 'Never', describeLimits(field), overrides.some((setting) => setting.fieldCode === field.code) ? 'Override' : 'Inherited'],
    onPress: () => onSelect(field.code),
  }));
