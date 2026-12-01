import type { MatchScoringSettingsRequest } from './MatchScoringSettingsRequest';

export interface MatchScoringSettings extends MatchScoringSettingsRequest {
  totalWeight: number;
  updatedOn: string | null;
}
