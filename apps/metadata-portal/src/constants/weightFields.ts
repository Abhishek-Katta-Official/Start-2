import type { WeightField } from '../types/WeightField';

export const weightFields: readonly WeightField[] = [
  { key: 'age', label: 'Age' },
  { key: 'location', label: 'Location' },
  { key: 'education', label: 'Education' },
  { key: 'career', label: 'Career' },
  { key: 'income', label: 'Income' },
  { key: 'lifestyle', label: 'Lifestyle' },
  { key: 'family', label: 'Family' },
  { key: 'preferences', label: 'Preferences' },
  { key: 'horoscope', label: 'Horoscope' },
];

export const horoscopeChoices = ['Enabled', 'Disabled'] as const;
