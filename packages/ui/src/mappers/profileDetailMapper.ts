import type { EducationRecord, ProfileViewSection } from '@matrimony/api-client';
import { humanize } from '../formatting/humanize';
import type { DetailRow } from '../types/DetailRow';

export const mapSectionRows = (section: ProfileViewSection): DetailRow[] =>
  section.fields.map((field) => ({ key: field.code, label: field.label, value: humanize(field.value) }));

export const mapEducationRows = (educations: readonly EducationRecord[]): DetailRow[] =>
  educations.map((education) => ({
    key: education.id,
    label: humanize(education.level),
    value: [education.qualification, education.specialization, education.institution, education.completionYear].filter(Boolean).join(' · ') || '—',
  }));
