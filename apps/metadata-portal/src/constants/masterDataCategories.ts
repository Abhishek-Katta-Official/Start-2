import { colors } from '@matrimony/config';
import { profileOptions } from '@matrimony/ui';

export const masterDataCategories = [
  { name: 'Religions', values: profileOptions.religions, usedIn: 'Profile, search, preferences', accent: colors.accentPlum },
  { name: 'Languages', values: profileOptions.motherTongues, usedIn: 'Mother tongue, preferences', accent: colors.accentSapphire },
  { name: 'Education', values: profileOptions.educations, usedIn: 'Career, search, preferences', accent: colors.accentEmerald },
  { name: 'Locations', values: [...profileOptions.states, ...profileOptions.cities], usedIn: 'Personal details, search', accent: colors.accentAmber },
  { name: 'Lifestyle', values: [...profileOptions.diets, ...profileOptions.habits], usedIn: 'Lifestyle section', accent: colors.accentRose },
  { name: 'Horoscope', values: profileOptions.birthStars, usedIn: 'Horoscope matching', accent: colors.gold },
] as const;

export const masterDataNames = masterDataCategories.map((category) => category.name);
