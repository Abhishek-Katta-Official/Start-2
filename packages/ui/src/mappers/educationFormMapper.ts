import type { EducationRecord, EducationSection } from '@matrimony/api-client';
import type { EducationFormValues } from '../types/forms/EducationFormValues';

const toNumber = (value: string) => (value.trim() === '' || Number.isNaN(Number(value)) ? null : Number(value));

export const mapEducationForm = (record: EducationRecord | null, nextOrder: number): EducationFormValues => ({
  level: record ? [record.level] : [],
  qualification: record?.qualification ?? '',
  specialization: record?.specialization ?? '',
  institution: record?.institution ?? '',
  university: record?.university ?? '',
  country: record?.country ?? 'India',
  completionYear: record?.completionYear?.toString() ?? '',
  isCurrentlyStudying: record?.isCurrentlyStudying ?? false,
  isPrimary: record?.isPrimary ?? nextOrder === 0,
  displayOrder: String(record?.displayOrder ?? nextOrder),
});

export const mapEducationRequest = (values: EducationFormValues): EducationSection => ({
  level: values.level[0] ?? null,
  qualification: values.qualification,
  specialization: values.specialization,
  institution: values.institution,
  university: values.university,
  country: values.country,
  completionYear: toNumber(values.completionYear),
  isCurrentlyStudying: values.isCurrentlyStudying,
  isPrimary: values.isPrimary,
  displayOrder: toNumber(values.displayOrder) ?? 0,
});
