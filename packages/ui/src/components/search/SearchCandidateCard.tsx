import { mapCandidateBadges, mapCandidateMeta } from '../../mappers/candidateSearchMapper';
import type { SearchCandidateCardProps } from '../../types/SearchCandidateCardProps';
import { ProfileSummaryCard } from '../ProfileSummaryCard';

export function SearchCandidateCard({ candidate, children }: SearchCandidateCardProps) {
  return (
    <ProfileSummaryCard
      name={candidate.displayName}
      initials={candidate.initials}
      meta={mapCandidateMeta(candidate)}
      matchLabel={candidate.compatibilityScore === null ? undefined : `${candidate.compatibilityScore}% match`}
      badges={mapCandidateBadges(candidate)}
    >
      {children}
    </ProfileSummaryCard>
  );
}
