import type { MatchScoringSettings, MatchScoringSettingsRequest, MatchWeights } from '@matrimony/api-client';
import { weightFields } from '../constants/weightFields';
import { toWholeNumber } from '../helpers/toWholeNumber';
import type { ScoringSettingsFormValues } from '../types/forms/ScoringSettingsFormValues';

export const mapScoringSettingsForm = (settings: MatchScoringSettings): ScoringSettingsFormValues => ({
  age: `${settings.age}`,
  location: `${settings.location}`,
  education: `${settings.education}`,
  career: `${settings.career}`,
  income: `${settings.income}`,
  lifestyle: `${settings.lifestyle}`,
  family: `${settings.family}`,
  preferences: `${settings.preferences}`,
  horoscope: `${settings.horoscope}`,
  dailyRecommendationLimit: `${settings.dailyRecommendationLimit}`,
  horoscopeMatching: [settings.isHoroscopeEnabled ? 'Enabled' : 'Disabled'],
});

export const mapWeights = (values: ScoringSettingsFormValues): MatchWeights => ({
  age: toWholeNumber(values.age),
  location: toWholeNumber(values.location),
  education: toWholeNumber(values.education),
  career: toWholeNumber(values.career),
  income: toWholeNumber(values.income),
  lifestyle: toWholeNumber(values.lifestyle),
  family: toWholeNumber(values.family),
  preferences: toWholeNumber(values.preferences),
  horoscope: toWholeNumber(values.horoscope),
});

export const mapScoringSettingsRequest = (values: ScoringSettingsFormValues): MatchScoringSettingsRequest => ({
  ...mapWeights(values),
  isHoroscopeEnabled: values.horoscopeMatching.includes('Enabled'),
  dailyRecommendationLimit: toWholeNumber(values.dailyRecommendationLimit),
});

export const sumWeights = (values: ScoringSettingsFormValues): number =>
  weightFields.reduce((total, field) => total + mapWeights(values)[field.key], 0);
