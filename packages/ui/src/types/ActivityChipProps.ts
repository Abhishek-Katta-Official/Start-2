import type { SearchCandidate } from '@matrimony/api-client';

export interface ActivityChipProps {
  band: NonNullable<SearchCandidate['activityBand']>;
}
