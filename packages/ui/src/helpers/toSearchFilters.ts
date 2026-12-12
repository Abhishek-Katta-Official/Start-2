import type { SearchField, SearchFilterInput } from '@matrimony/api-client';
import type { SearchFieldValue } from '../types/SearchFieldValue';

const toNumber = (text: string, fallback: number | null) => (text.trim() === '' || Number.isNaN(Number(text)) ? fallback : Number(text));

const splitText = (text: string) => text.split(',').map((part) => part.trim()).filter((part) => part.length > 0);

const toRange = (field: SearchField, value: SearchFieldValue): SearchFilterInput[] =>
  value.from.trim() === '' && value.to.trim() === '' ? [] : [{ fieldCode: field.code, operator: 'Between', from: toNumber(value.from, field.minValue), to: toNumber(value.to, field.maxValue) }];

const toChoices = (field: SearchField, values: string[]): SearchFilterInput[] =>
  values.length === 0 ? [] : [{ fieldCode: field.code, operator: field.operators.includes('In') ? 'In' : field.defaultOperator, values }];

export const toSearchFilters = (field: SearchField, value: SearchFieldValue | undefined): SearchFilterInput[] =>
  !value || field.isLocked ? []
  : field.dataType === 'Number' ? toRange(field, value)
  : field.dataType === 'Boolean' ? value.values.slice(0, 1).map((answer) => ({ fieldCode: field.code, operator: 'Equals', values: [answer === 'Yes' ? 'true' : 'false'] }))
  : toChoices(field, field.options ? value.values : splitText(value.text));
