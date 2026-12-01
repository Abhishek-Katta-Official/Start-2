import type { UseQueryResult } from '@tanstack/react-query';
import type { MatchRecommendation } from '@matrimony/api-client';

export interface RecommendationListProps {
  recommendations: UseQueryResult<MatchRecommendation[]>;
}
