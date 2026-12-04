import type { PreferenceCriterion, PreferenceCriterionInput, PreferenceField } from '@matrimony/api-client';
import type { PreferenceFieldForm } from '../types/PreferenceFieldForm';

const toText = (value: number | null | undefined) => (value === null || value === undefined ? '' : String(value));

const toNumber = (value: string) => (value.trim() === '' || Number.isNaN(Number(value)) ? null : Number(value));

const isRangeType = (field: PreferenceField) => ['Integer', 'Decimal', 'Date'].includes(field.dataType);

const rangeOperator = (minimum: number | null, maximum: number | null) => (minimum === null ? 'LessThan' : maximum === null ? 'GreaterThan' : 'Between');

const listValues = (field: PreferenceField, form: PreferenceFieldForm) =>
  field.options.length > 0 || field.dataType === 'Boolean' ? form.values : form.text.split(',').map((value) => value.trim()).filter(Boolean);

const pickOperator = (field: PreferenceField, form: PreferenceFieldForm) =>
  isRangeType(field) ? rangeOperator(toNumber(form.minimum), toNumber(form.maximum))
  : field.dataType === 'Boolean' ? 'Equals'
  : field.dataType === 'Text' ? 'Contains'
  : field.dataType === 'Geo' ? 'WithinRadius'
  : 'In';

export const mapPreferenceFieldForm = (field: PreferenceField, criterion: PreferenceCriterion | undefined): PreferenceFieldForm => ({
  mode: criterion?.matchMode ?? field.defaultMode,
  values: field.dataType === 'Boolean' ? (criterion?.values ?? []) : field.options.length > 0 ? (criterion?.values ?? []) : [],
  text: field.options.length > 0 ? '' : (criterion?.values ?? []).join(', '),
  minimum: toText(criterion?.minimum),
  maximum: toText(criterion?.maximum),
  unit: criterion?.unit ?? field.units[0] ?? '',
  answer: criterion?.isNoPreference ? 'NoPreference' : 'Specific',
  negotiable: criterion?.isNegotiable === false ? 'No' : 'Yes',
});

export const mapPreferenceCriterionInput = (field: PreferenceField, criterion: PreferenceCriterion | undefined, form: PreferenceFieldForm): PreferenceCriterionInput => ({
  id: criterion?.id ?? null,
  fieldCode: field.code,
  matchMode: form.mode,
  operator: pickOperator(field, form),
  values: listValues(field, form),
  minimum: field.dataType === 'Geo' ? null : toNumber(form.minimum),
  maximum: toNumber(form.maximum),
  unit: form.unit || null,
  isNoPreference: form.answer === 'NoPreference',
  isNegotiable: form.negotiable === 'Yes',
});
