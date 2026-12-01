import type { UseQueryResult } from '@tanstack/react-query';
import type { MatchRecommendation } from '@matrimony/api-client';

export interface RecommendationView {
  isLoading: boolean;
  isPublished: boolean;
  recommendations: UseQueryResult<MatchRecommendation[]>;
}
