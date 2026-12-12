import type { DemoMember } from './DemoMember';

export function mapPartnerPreference(member: DemoMember) {
  const isFemale = member.gender === 'Female';
  return {
    minAge: isFemale ? 26 : 22,
    maxAge: isFemale ? 36 : 32,
    minHeightCm: isFemale ? 165 : 150,
    maxHeightCm: isFemale ? 190 : 175,
    religions: ['Hindu'],
    motherTongues: [],
    cities: [],
    educations: [],
    maritalStatuses: ['NeverMarried'],
    mustHaves: ['Age', 'MaritalStatus'],
  };
}
