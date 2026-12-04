import type { SearchConfigurationRevision, SearchField, SearchFieldOverride, SearchIndexHealth } from '@matrimony/api-client';
import type { DataTableRow } from '@matrimony/ui';
import type { SearchFieldSettingValues } from '../types/forms/SearchFieldSettingValues';

export const searchSections = ['Basic', 'Religion', 'Education', 'Career', 'Location', 'Lifestyle', 'Family', 'Horoscope', 'Administration'];

export const searchFieldColumns = ['Field', 'Label', 'State', 'Operators', 'Range', 'Set here'] as const;

export const emptySearchFieldSetting: SearchFieldSettingValues = {
  scope: 'Platform', scopeName: '', section: 'Basic', fieldCode: 'AGE', label: '', helpText: '', displayOrder: '', visible: 'Inherit', enabled: 'Inherit', operators: [], minValue: '', maxValue: '',
};

const toTri = (value: boolean | null | undefined) => (value === true ? 'Yes' : value === false ? 'No' : 'Inherit');

const fromTri = (value: string) => (value === 'Yes' ? true : value === 'No' ? false : null);

const toText = (value: number | string | null | undefined) => (value === null || value === undefined ? '' : String(value));

const toNumber = (value: string) => (value.trim() === '' || Number.isNaN(Number(value)) ? null : Number(value));

export const mapSearchFieldSettingForm = (current: SearchFieldSettingValues, setting: SearchFieldOverride | undefined, fieldCode: string): SearchFieldSettingValues => ({
  ...current, fieldCode, label: setting?.label ?? '', helpText: setting?.helpText ?? '', displayOrder: toText(setting?.displayOrder),
  visible: toTri(setting?.visible), enabled: toTri(setting?.enabled), operators: setting?.operators ?? [], minValue: toText(setting?.minValue), maxValue: toText(setting?.maxValue),
});

export const mapSearchOverride = (values: SearchFieldSettingValues): SearchFieldOverride => ({
  fieldCode: values.fieldCode, label: values.label.trim() || null, helpText: values.helpText.trim() || null, displayOrder: toNumber(values.displayOrder),
  visible: fromTri(values.visible), enabled: fromTri(values.enabled), operators: values.operators.length > 0 ? values.operators : null, minValue: toNumber(values.minValue), maxValue: toNumber(values.maxValue),
});

export const replaceSearchOverride = (existing: readonly SearchFieldOverride[], values: SearchFieldSettingValues): SearchFieldOverride[] =>
  [...existing.filter((setting) => setting.fieldCode !== values.fieldCode), mapSearchOverride(values)];

export const removeSearchOverride = (existing: readonly SearchFieldOverride[], fieldCode: string): SearchFieldOverride[] => existing.filter((setting) => setting.fieldCode !== fieldCode);

const describeState = (field: SearchField) =>
  [field.isVisible && field.isEnabled ? 'On' : 'Off', field.isAdvanced ? 'Advanced' : 'Basic', field.isSensitive ? 'Sensitive' : '', field.isStaffOnly ? 'Staff only' : ''].filter(Boolean).join(' · ');

const describeRange = (field: SearchField) => (field.minValue !== null || field.maxValue !== null ? `${field.minValue ?? '…'}–${field.maxValue ?? '…'}` : '—');

export const mapSearchFieldRows = (fields: readonly SearchField[], overrides: readonly SearchFieldOverride[], section: string, onSelect: (code: string) => void): DataTableRow[] =>
  fields.filter((field) => field.section === section).map((field) => ({
    key: field.code,
    cells: [field.code, field.label, describeState(field), field.operators.join(', '), describeRange(field), overrides.some((setting) => setting.fieldCode === field.code) ? 'Override' : 'Inherited'],
    onPress: () => onSelect(field.code),
  }));

export const mapRevisionRows = (revisions: readonly SearchConfigurationRevision[]): DataTableRow[] =>
  revisions.map((revision) => ({ key: String(revision.revisionNumber), cells: [`r${revision.revisionNumber}`, String(revision.overrideCount), revision.publishedOn.slice(0, 10)] }));

export const describeIndexHealth = (health: SearchIndexHealth | undefined) =>
  health ? `${health.discoverableCount} of ${health.documentCount} profiles searchable · last refreshed ${health.lastIndexedOn?.slice(0, 16).replace('T', ' ') ?? 'never'} · projection v${health.projectionVersion}` : 'Loading index health…';
