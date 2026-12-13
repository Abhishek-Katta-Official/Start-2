import { Notice, OverflowMenu, PremiumButton, ProfileTileCard } from '@matrimony/ui';
import { useRecommendationCard } from '../../hooks/useRecommendationCard';
import { mapRecommendationBadges, mapRecommendationMeta, mapRecommendationScoreLabel } from '../../mappers/recommendationMapper';
import type { RecommendationCardProps } from '../../types/RecommendationCardProps';
import { EngagementPanel } from '../engagement/EngagementPanel';
import { RecommendationReasons } from './RecommendationReasons';

export function RecommendationCard({ recommendation, onDismiss }: RecommendationCardProps) {
  const card = useRecommendationCard(recommendation, onDismiss);
  return (
    <ProfileTileCard
      name={recommendation.displayName}
      initials={recommendation.initials}
      meta={mapRecommendationMeta(recommendation)}
      matchLabel={mapRecommendationScoreLabel(recommendation)}
      badges={mapRecommendationBadges(recommendation)}
      footer={
        <>
          <EngagementPanel engagement={card.engagement} />
          {recommendation.matchmakerNote && <Notice tone="info" title="Note from your matchmaker" message={recommendation.matchmakerNote} />}
          {card.isExplained && <RecommendationReasons recommendation={recommendation} />}
        </>
      }
    >
      {!card.engagement.isComposing && (
        <PremiumButton label="Send interest" accessibilityLabel={`Send interest to ${recommendation.displayName}`} variant="gold" onPress={card.engagement.compose} />
      )}
      <OverflowMenu actions={card.actions} title={recommendation.displayName} />
    </ProfileTileCard>
  );
}
