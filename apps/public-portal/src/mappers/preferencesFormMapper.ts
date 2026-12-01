import type { PartnerPreference } from '@matrimony/api-client';
import { profileOptions } from '../constants/profileOptions';
import { toNumberOrNull } from '../helpers/toNumberOrNull';
import { toTextOrEmpty } from '../helpers/toTextOrEmpty';
import type { PreferencesFormValues } from '../types/forms/PreferencesFormValues';

export const mapPreferencesForm = (preference: PartnerPreference | null | undefined): PreferencesFormValues => ({
  minAge: toTextOrEmpty(preference?.minAge),
  maxAge: toTextOrEmpty(preference?.maxAge),
  minHeight: toTextOrEmpty(preference?.minHeightCm),
  maxHeight: toTextOrEmpty(preference?.maxHeightCm),
  religions: preference?.religions ?? [],
  motherTongues: preference?.motherTongues ?? [],
  cities: preference?.cities ?? [],
  educations: preference?.educations ?? [],
  maritalStatuses: preference?.maritalStatuses ?? [],
  mustHaves: preference?.mustHaves ?? [...profileOptions.defaultMustHaves],
});

export const mapPreferencesRequest = (values: PreferencesFormValues): PartnerPreference => ({
  minAge: toNumberOrNull(values.minAge),
  maxAge: toNumberOrNull(values.maxAge),
  minHeightCm: toNumberOrNull(values.minHeight),
  maxHeightCm: toNumberOrNull(values.maxHeight),
  religions: values.religions,
  motherTongues: values.motherTongues,
  cities: values.cities,
  educations: values.educations,
  maritalStatuses: values.maritalStatuses,
  mustHaves: values.mustHaves,
});
