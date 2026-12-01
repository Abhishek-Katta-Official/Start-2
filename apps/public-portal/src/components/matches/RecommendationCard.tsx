import { useState } from 'react';
import { Notice, PremiumButton, ProfileSummaryCard } from '@matrimony/ui';
import { useEngagement } from '../../hooks/useEngagement';
import { mapRecommendationBadges, mapRecommendationMeta, mapRecommendationScoreLabel } from '../../mappers/recommendationMapper';
import type { RecommendationCardProps } from '../../types/RecommendationCardProps';
import { EngagementButtons } from '../engagement/EngagementButtons';
import { EngagementPanel } from '../engagement/EngagementPanel';
import { RecommendationReasons } from './RecommendationReasons';

export function RecommendationCard({ recommendation, onDismiss }: RecommendationCardProps) {
  const [isExplained, setIsExplained] = useState(false);
  const engagement = useEngagement(recommendation.candidateUserId);
  return (
    <>
      <ProfileSummaryCard
        name={recommendation.displayName}
        initials={recommendation.initials}
        meta={mapRecommendationMeta(recommendation)}
        matchLabel={mapRecommendationScoreLabel(recommendation)}
        badges={mapRecommendationBadges(recommendation)}
      >
        <EngagementButtons engagement={engagement} />
        <PremiumButton label={isExplained ? 'Hide why' : 'Why?'} variant="secondary" onPress={() => setIsExplained(!isExplained)} />
        <PremiumButton label="Not interested" variant="ghost" onPress={() => onDismiss(recommendation.candidateUserId)} />
      </ProfileSummaryCard>
      <EngagementPanel engagement={engagement} />
      {recommendation.matchmakerNote && <Notice tone="info" title="Note from your matchmaker" message={recommendation.matchmakerNote} />}
      {isExplained && <RecommendationReasons recommendation={recommendation} />}
    </>
  );
}
