import { Notice } from '@matrimony/ui';
import { mapCriterionDescriptions } from '../../mappers/recommendationMapper';
import type { RecommendationReasonsProps } from '../../types/RecommendationReasonsProps';

export function RecommendationReasons({ recommendation }: RecommendationReasonsProps) {
  return (
    <>
      {recommendation.matchedCriteria.length > 0 && (
        <Notice tone="success" title={`Why ${recommendation.displayName} was recommended`} items={mapCriterionDescriptions(recommendation.matchedCriteria)} />
      )}
      {recommendation.missedCriteria.length > 0 && (
        <Notice tone="warning" title="Where you differ" items={mapCriterionDescriptions(recommendation.missedCriteria)} />
      )}
    </>
  );
}
