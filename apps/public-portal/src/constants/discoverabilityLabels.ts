import type { ProfileDiscoverability } from '@matrimony/api-client';

export const discoverabilityLabels: Record<ProfileDiscoverability, string> = {
  PublicToEligible: 'Everyone eligible',
  MembersOnly: 'Signed-in members',
  MatchesOnly: 'Only my matches',
  Hidden: 'Hidden from search and matches',
};
