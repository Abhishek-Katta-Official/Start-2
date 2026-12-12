import type { InterestAction } from '@matrimony/api-client';

export const describeMessageSheet = (action: InterestAction | null, personName: string): string =>
  action === 'respond-information' ? `Answer ${personName}'s question` : `Ask ${personName} for more information`;
