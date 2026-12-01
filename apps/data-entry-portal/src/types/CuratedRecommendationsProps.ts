import type { MatchRecommendation } from '@matrimony/api-client';

export interface CuratedRecommendationsProps {
  recommendations: MatchRecommendation[];
  onRemove: (recommendation: MatchRecommendation) => void;
}
