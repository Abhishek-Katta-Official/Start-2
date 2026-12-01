import type { LifestyleSection, MyProfile } from '@matrimony/api-client';
import { firstOrNull } from '../helpers/firstOrNull';
import { toChipSelection } from '../helpers/toChipSelection';
import { toTextOrEmpty } from '../helpers/toTextOrEmpty';
import type { LifestyleFormValues } from '../types/forms/LifestyleFormValues';

export const mapLifestyleForm = (profile: MyProfile | null): LifestyleFormValues => ({
  religion: toChipSelection(profile?.lifestyle.religion),
  community: toTextOrEmpty(profile?.lifestyle.community),
  caste: toTextOrEmpty(profile?.lifestyle.caste),
  diet: toChipSelection(profile?.lifestyle.diet),
  smoking: toChipSelection(profile?.lifestyle.smoking),
  drinking: toChipSelection(profile?.lifestyle.drinking),
  aboutMe: toTextOrEmpty(profile?.lifestyle.aboutMe),
  birthStar: toChipSelection(profile?.lifestyle.birthStar),
  horoscopeOptIn: profile?.lifestyle.hasHoroscopeOptIn ? ['Yes'] : ['No'],
});

export const mapLifestyleRequest = (values: LifestyleFormValues): LifestyleSection => ({
  religion: firstOrNull(values.religion),
  community: values.community,
  caste: values.caste,
  diet: firstOrNull(values.diet),
  smoking: firstOrNull(values.smoking),
  drinking: firstOrNull(values.drinking),
  aboutMe: values.aboutMe,
  birthStar: firstOrNull(values.birthStar),
  hasHoroscopeOptIn: values.horoscopeOptIn.includes('Yes'),
});
