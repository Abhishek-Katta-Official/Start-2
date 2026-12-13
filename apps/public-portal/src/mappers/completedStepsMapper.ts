import type { MyProfile, PartnerPreference } from '@matrimony/api-client';

const sectionNames = ['Basic', 'Personal', 'Family', 'Career', 'Lifestyle', 'Horoscope', 'Contact'];

export const mapCompletedSteps = (profile: MyProfile | null | undefined, preference: PartnerPreference | null | undefined): number[] => [
  ...sectionNames.flatMap((name, index) => (profile?.completedSections.includes(name) ? [index] : [])),
  ...(profile?.missingFields.includes('Profile photo') === false ? [sectionNames.length] : []),
  ...(preference ? [sectionNames.length + 1] : []),
];
