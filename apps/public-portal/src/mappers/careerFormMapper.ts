import type { CareerSection, MyProfile } from '@matrimony/api-client';
import { firstOrNull } from '../helpers/firstOrNull';
import { toChipSelection } from '../helpers/toChipSelection';
import { toNumberOrNull } from '../helpers/toNumberOrNull';
import { toTextOrEmpty } from '../helpers/toTextOrEmpty';
import type { CareerFormValues } from '../types/forms/CareerFormValues';

export const mapCareerForm = (profile: MyProfile | null): CareerFormValues => ({
  education: toChipSelection(profile?.career.highestEducation),
  educationField: toTextOrEmpty(profile?.career.educationField),
  occupation: toTextOrEmpty(profile?.career.occupation),
  employer: toTextOrEmpty(profile?.career.employer),
  income: toChipSelection(profile?.career.annualIncomeRange),
});

export const mapCareerRequest = (values: CareerFormValues): CareerSection => ({
  highestEducation: firstOrNull(values.education),
  educationField: values.educationField,
  occupation: values.occupation,
  employer: values.employer,
  annualIncomeRange: firstOrNull(values.income),
});
