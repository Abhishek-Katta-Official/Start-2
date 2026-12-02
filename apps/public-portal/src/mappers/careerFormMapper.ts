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
  employmentType: toChipSelection(profile?.career.employmentType),
  jobTitle: toTextOrEmpty(profile?.career.jobTitle),
  industry: toTextOrEmpty(profile?.career.industry),
  workCity: toTextOrEmpty(profile?.career.workCity),
  workCountry: toTextOrEmpty(profile?.career.workCountry),
  incomeDisclosure: toChipSelection(profile?.career.incomeDisclosure ?? 'RangeOnly'),
  incomeCurrency: profile?.career.incomeCurrency ?? 'INR',
  incomeMinimum: toTextOrEmpty(profile?.career.incomeMinimum),
  incomeMaximum: toTextOrEmpty(profile?.career.incomeMaximum),
});

export const mapCareerRequest = (values: CareerFormValues): CareerSection => ({
  highestEducation: firstOrNull(values.education),
  educationField: values.educationField,
  occupation: values.occupation,
  employer: values.employer,
  annualIncomeRange: firstOrNull(values.income),
  employmentType: firstOrNull(values.employmentType),
  jobTitle: values.jobTitle,
  industry: values.industry,
  workCity: values.workCity,
  workCountry: values.workCountry,
  incomeDisclosure: firstOrNull(values.incomeDisclosure),
  incomeCurrency: values.incomeMinimum || values.incomeMaximum ? values.incomeCurrency : null,
  incomeMinimum: toNumberOrNull(values.incomeMinimum),
  incomeMaximum: toNumberOrNull(values.incomeMaximum),
});
