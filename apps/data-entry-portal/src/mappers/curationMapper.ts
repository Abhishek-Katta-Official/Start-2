import type { MatchOverrideRequest, MatchRecommendation, ProfileCard } from '@matrimony/api-client';
import { describeProfileMeta } from '../helpers/describeProfileMeta';
import type { CurationMember } from '../types/CurationMember';
import type { OverrideDraft } from '../types/OverrideDraft';

export const mapCurationMember = (card: ProfileCard): CurationMember => ({
  userId: card.ownerUserId,
  name: card.displayName,
  gender: card.gender,
  meta: describeProfileMeta(card),
});

export const listAddableCandidates = (found: ProfileCard[], recommendations: MatchRecommendation[] | undefined): ProfileCard[] =>
  found.filter((card) => !(recommendations ?? []).some((recommendation) => recommendation.candidateUserId === card.ownerUserId));

export const mapOverrideRequest = (memberUserId: string, draft: OverrideDraft, note: string): MatchOverrideRequest => ({
  memberUserId,
  candidateUserId: draft.candidateUserId,
  kind: draft.kind,
  note,
});

export const describeRecommendationMeta = (recommendation: MatchRecommendation): string =>
  [recommendation.age ? `${recommendation.age}` : null, recommendation.city, recommendation.religion, recommendation.highestEducation, recommendation.occupation]
    .filter(Boolean)
    .join(' · ');

export const describeRecommendationScore = (recommendation: MatchRecommendation): string =>
  `${recommendation.score} of ${recommendation.maxScore} · matched ${recommendation.matchedCriteria.join(', ') || 'nothing'}`;
