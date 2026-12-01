import type { MyProfile, ProfileSearchRequest } from '@matrimony/api-client';
import { toNumberOrUndefined } from '../helpers/toNumberOrUndefined';
import type { SearchFormValues } from '../types/forms/SearchFormValues';

export const mapOppositeGender = (profile: MyProfile | null | undefined): string => (profile?.basic.gender === 'Male' ? 'Female' : 'Male');

export const mapSearchForm = (profile: MyProfile | null | undefined): SearchFormValues => ({
  gender: [mapOppositeGender(profile)],
  minAge: '',
  maxAge: '',
  cities: [],
  religions: [],
  educations: [],
  motherTongues: [],
});

export const mapSearchRequest = (values: SearchFormValues): ProfileSearchRequest => ({
  gender: values.gender[0],
  minAge: toNumberOrUndefined(values.minAge),
  maxAge: toNumberOrUndefined(values.maxAge),
  cities: values.cities,
  religions: values.religions,
  educations: values.educations,
  motherTongues: values.motherTongues,
});
