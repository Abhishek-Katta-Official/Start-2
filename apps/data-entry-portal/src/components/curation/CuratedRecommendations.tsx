import { Notice, PremiumButton, ProfileSummaryCard, countLabel, mapVerifiedBadges } from '@matrimony/ui';
import { describeRecommendationMeta, describeRecommendationScore } from '../../mappers/curationMapper';
import type { CuratedRecommendationsProps } from '../../types/CuratedRecommendationsProps';

export function CuratedRecommendations({ recommendations, onRemove }: CuratedRecommendationsProps) {
  return (
    <>
      <Notice tone="info" title={`Today: ${countLabel(recommendations.length, 'recommendation', 'recommendations')}`} message="What the member sees on their Matches screen, your picks first." />
      {recommendations.map((recommendation) => (
        <ProfileSummaryCard
          key={recommendation.id}
          name={recommendation.displayName}
          initials={recommendation.initials}
          meta={describeRecommendationMeta(recommendation)}
          matchLabel={describeRecommendationScore(recommendation)}
          badges={[...mapVerifiedBadges(recommendation.verifiedTypes), ...(recommendation.source === 'Matchmaker' ? ['Recommended by your matchmaker'] : [])]}
        >
          <PremiumButton label="Remove" variant="ghost" onPress={() => onRemove(recommendation)} />
        </ProfileSummaryCard>
      ))}
    </>
  );
}
