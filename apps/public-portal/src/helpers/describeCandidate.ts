import type { SearchCandidate } from '@matrimony/api-client';

export function describeCandidate(candidate: SearchCandidate): string {
  return `${candidate.displayName}, ${candidate.profileNumber}`;
}
