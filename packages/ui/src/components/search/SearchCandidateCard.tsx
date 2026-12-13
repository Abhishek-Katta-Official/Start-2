import { mapCandidateBadges, mapCandidateMeta } from '../../mappers/candidateSearchMapper';
import type { SearchCandidateCardProps } from '../../types/SearchCandidateCardProps';
import { ProfileSummaryCard } from '../profiles/ProfileSummaryCard';
import { ProfileTileCard } from '../profiles/ProfileTileCard';
import { ActivityChip } from './ActivityChip';

export function SearchCandidateCard({ candidate, children, layout = 'rows' }: SearchCandidateCardProps) {
  const Card = layout === 'tiles' ? ProfileTileCard : ProfileSummaryCard;
  return (
    <Card
      name={candidate.displayName}
      initials={candidate.initials}
      meta={mapCandidateMeta(candidate)}
      matchLabel={candidate.compatibilityScore === null ? undefined : `${candidate.compatibilityScore}% match`}
      badges={mapCandidateBadges(candidate)}
    >
      {candidate.activityBand && <ActivityChip band={candidate.activityBand} />}
      {children}
    </Card>
  );
}
