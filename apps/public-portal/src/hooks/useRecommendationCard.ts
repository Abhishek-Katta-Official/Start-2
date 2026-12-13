import { useState } from 'react';
import type { MatchRecommendation } from '@matrimony/api-client';
import { toRecommendationActions } from '../helpers/toRecommendationActions';
import { useEngagement } from './useEngagement';

export function useRecommendationCard(recommendation: MatchRecommendation, onDismiss: (candidateUserId: string) => void) {
  const [isExplained, setIsExplained] = useState(false);
  const engagement = useEngagement(recommendation.candidateUserId);
  const actions = toRecommendationActions({ isExplained, shortlist: engagement.shortlist, toggleExplanation: () => setIsExplained(!isExplained), dismiss: () => onDismiss(recommendation.candidateUserId) });
  return { engagement, isExplained, actions };
}
