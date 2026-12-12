import type { SearchField } from '@matrimony/api-client';
import { searchOptionLabels } from '../constants/searchOptionLabels';

const labelsOf = (field: SearchField) => searchOptionLabels[field.code] ?? {};

export const mapOptionLabels = (field: SearchField, values: readonly string[]) => values.map((value) => labelsOf(field)[value] ?? value);

export const mapOptionValues = (field: SearchField, labels: readonly string[]) =>
  labels.map((label) => Object.entries(labelsOf(field)).find(([, text]) => text === label)?.[0] ?? label);
