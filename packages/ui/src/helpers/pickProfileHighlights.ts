import type { ProfileView } from '@matrimony/api-client';
import { humanize } from '../formatting/humanize';

const highlightCodes = ['personal.city', 'career.occupation', 'career.highestEducation', 'lifestyle.religion', 'personal.motherTongue', 'basic.maritalStatus', 'personal.heightCm'];

export const pickProfileHighlights = (view: ProfileView) =>
  view.sections
    .flatMap((section) => section.fields)
    .filter((field) => highlightCodes.includes(field.code) && field.value)
    .sort((left, right) => highlightCodes.indexOf(left.code) - highlightCodes.indexOf(right.code))
    .map((field) => ({ code: field.code, label: field.label, value: field.code === 'personal.heightCm' ? `${field.value} cm` : humanize(field.value) }));
