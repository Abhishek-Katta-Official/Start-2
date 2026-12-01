import type { MatchRecommendation } from '@matrimony/api-client';

export interface RecommendationCardProps {
  recommendation: MatchRecommendation;
  onDismiss: (candidateUserId: string) => void;
}
