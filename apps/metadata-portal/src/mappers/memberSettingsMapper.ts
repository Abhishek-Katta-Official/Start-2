import type { FieldSettingRequest, MemberDeletionRequest, MemberFieldConfiguration, MemberFieldSetting, MemberNumberSequence, MemberSource, MemberTag, SaveCatalogueEntryRequest, SaveSequenceRequest } from '@matrimony/api-client';
import { humanize, shortDate, type BureauNames, type DataTableRow } from '@matrimony/ui';
import type { CatalogueEntryValues } from '../types/forms/CatalogueEntryValues';
import type { FieldSettingValues } from '../types/forms/FieldSettingValues';
import type { SequenceValues } from '../types/forms/SequenceValues';

export const memberSettingsTabs = ['Sources', 'Tags', 'Number sequences', 'Field configuration', 'Closure reviews'] as const;

export const triState = ['Inherit', 'Yes', 'No'];

export const emptyCatalogueEntry: CatalogueEntryValues = { id: '', code: '', name: '', description: '', displayOrder: '0', category: 'Business', isActive: 'Yes' };

export const emptySequence: SequenceValues = { id: '', scope: 'Platform', prefix: '', numberLength: '6', resetPeriod: 'Never', isActive: 'Yes' };

export const emptyFieldSetting: FieldSettingValues = { scope: 'Platform', scopeName: '', propertyName: 'memberType', label: '', helpText: '', placeholder: '', displayOrder: '', visible: 'Inherit', editable: 'Inherit', required: 'Inherit' };

const toTri = (value: boolean | null | undefined) => (value === true ? 'Yes' : value === false ? 'No' : 'Inherit');

const fromTri = (value: string) => (value === 'Yes' ? true : value === 'No' ? false : null);

export const mapEntryForm = (entry: MemberSource | MemberTag): CatalogueEntryValues => ({
  id: entry.id, code: entry.code, name: entry.name, description: entry.description ?? '',
  displayOrder: 'displayOrder' in entry ? String(entry.displayOrder) : '0', category: 'category' in entry ? entry.category : 'Business', isActive: entry.isActive ? 'Yes' : 'No',
});

export const mapEntryRequest = (values: CatalogueEntryValues): SaveCatalogueEntryRequest => ({
  code: values.code.trim(), name: values.name.trim(), description: values.description.trim() || null, displayOrder: Number(values.displayOrder) || 0, category: values.category, isActive: values.isActive === 'Yes',
});

export const mapEntryRows = (entries: readonly (MemberSource | MemberTag)[], onSelect: (entry: MemberSource | MemberTag) => void): DataTableRow[] =>
  entries.map((entry) => ({ key: entry.id, cells: [entry.code, entry.name, 'category' in entry ? humanize(entry.category) : String(entry.displayOrder), entry.isSystemDefined ? 'System' : 'Custom', entry.isActive ? 'Active' : 'Inactive'], onPress: () => onSelect(entry) }));

export const scopeNameOf = (sequence: MemberNumberSequence, names: BureauNames) =>
  sequence.branchId ? names.branchName(sequence.branchId) : sequence.tenantId ? names.tenantName(sequence.tenantId) : 'Platform';

export const mapSequenceRows = (sequences: readonly MemberNumberSequence[], names: BureauNames, onSelect: (sequence: MemberNumberSequence) => void): DataTableRow[] =>
  sequences.map((sequence) => ({ key: sequence.id, cells: [scopeNameOf(sequence, names), sequence.prefix, String(sequence.currentValue), sequence.nextNumberExample, humanize(sequence.resetPeriod), sequence.isActive ? 'Active' : 'Inactive'], onPress: () => onSelect(sequence) }));

export const mapSequenceForm = (sequence: MemberNumberSequence, names: BureauNames): SequenceValues => ({
  id: sequence.id, scope: scopeNameOf(sequence, names), prefix: sequence.prefix, numberLength: String(sequence.numberLength), resetPeriod: sequence.resetPeriod, isActive: sequence.isActive ? 'Yes' : 'No',
});

export const mapSequenceRequest = (values: SequenceValues, names: BureauNames): SaveSequenceRequest => {
  const branch = names.branches.find((item) => item.name === values.scope);
  const tenant = names.tenants.find((item) => item.name === values.scope);
  return { tenantId: branch?.tenantId ?? tenant?.id ?? null, branchId: branch?.id ?? null, prefix: values.prefix.trim(), numberLength: Number(values.numberLength) || 6, resetPeriod: values.resetPeriod, isActive: values.isActive === 'Yes' };
};

export const resolveScopeId = (values: FieldSettingValues, names: BureauNames) =>
  values.scope === 'Branch' ? names.branches.find((branch) => branch.name === values.scopeName)?.id ?? null
    : values.scope === 'Tenant' ? names.tenants.find((tenant) => tenant.name === values.scopeName)?.id ?? null : null;

export const mapFieldForm = (current: FieldSettingValues, setting: MemberFieldSetting | undefined, propertyName: string): FieldSettingValues => ({
  ...current, propertyName, label: setting?.label ?? '', helpText: setting?.helpText ?? '', placeholder: setting?.placeholder ?? '',
  displayOrder: setting?.displayOrder?.toString() ?? '', visible: toTri(setting?.visible), editable: toTri(setting?.editable), required: toTri(setting?.required),
});

export const mapFieldSettingsRequest = (existing: readonly MemberFieldSetting[], values: FieldSettingValues): FieldSettingRequest[] => [
  ...existing.filter((setting) => setting.propertyName !== values.propertyName),
  { propertyName: values.propertyName, label: values.label.trim() || null, helpText: values.helpText.trim() || null, placeholder: values.placeholder.trim() || null,
    displayOrder: values.displayOrder ? Number(values.displayOrder) : null, visible: fromTri(values.visible), editable: fromTri(values.editable), required: fromTri(values.required) },
];

export const mapFieldRows = (fields: readonly MemberFieldConfiguration[]): DataTableRow[] =>
  fields.map((field) => ({ key: field.propertyName, cells: [field.label, field.controlType, field.required ? 'Required' : 'Optional', field.editable ? 'Editable' : 'Read-only', field.isProtected ? 'Protected' : field.visible ? 'Visible' : 'Hidden'] }));

export const mapReviewRows = (requests: readonly MemberDeletionRequest[], onSelect: (request: MemberDeletionRequest) => void): DataTableRow[] =>
  requests.map((request) => ({ key: request.id, cells: [`…${request.memberId.slice(-6)}`, humanize(request.requestType), request.reasonCode, shortDate(request.requestedOn), humanize(request.status)], onPress: () => onSelect(request) }));
