import type { HoroscopeSection, MyProfile } from '@matrimony/api-client';
import { firstOrNull } from '../helpers/firstOrNull';
import { toChipSelection } from '../helpers/toChipSelection';
import { toNumberOrNull } from '../helpers/toNumberOrNull';
import { toTextOrEmpty } from '../helpers/toTextOrEmpty';
import type { HoroscopeFormValues } from '../types/forms/HoroscopeFormValues';

export const mapHoroscopeForm = (profile: MyProfile | null): HoroscopeFormValues => ({
  isAvailable: profile?.horoscope.isAvailable ? ['Yes'] : ['No'],
  birthTime: toTextOrEmpty(profile?.horoscope.birthTime),
  birthTimeAccuracy: toChipSelection(profile?.horoscope.birthTimeAccuracy),
  birthPlace: toTextOrEmpty(profile?.horoscope.birthPlace),
  rashi: toChipSelection(profile?.horoscope.rashi),
  pada: toChipSelection(profile?.horoscope.pada?.toString()),
  manglikStatus: toChipSelection(profile?.horoscope.manglikStatus),
  notes: toTextOrEmpty(profile?.horoscope.notes),
});

export const mapHoroscopeRequest = (values: HoroscopeFormValues): HoroscopeSection => ({
  isAvailable: values.isAvailable.includes('Yes'),
  birthTime: values.birthTime || null,
  birthTimeAccuracy: firstOrNull(values.birthTimeAccuracy),
  birthPlace: values.birthPlace,
  rashi: firstOrNull(values.rashi),
  pada: toNumberOrNull(firstOrNull(values.pada) ?? ''),
  manglikStatus: firstOrNull(values.manglikStatus),
  notes: values.notes,
});
