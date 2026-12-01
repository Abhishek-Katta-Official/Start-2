import type { MatchWeights } from './MatchWeights';

export interface MatchScoringSettingsRequest extends MatchWeights {
  isHoroscopeEnabled: boolean;
  dailyRecommendationLimit: number;
}
