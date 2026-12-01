import type { MatchOverrideRequest, MatchRecommendation, MemberAccount, ProfileCard } from '@matrimony/api-client';
import { describeProfileMeta } from '../helpers/describeProfileMeta';
import type { CurationMember } from '../types/CurationMember';
import type { OverrideDraft } from '../types/OverrideDraft';

export const listPublishedProfiles = (profiles: ProfileCard[] | undefined): ProfileCard[] =>
  (profiles ?? []).filter((card) => card.status === 'Published');

export const mapCurationMember = (card: ProfileCard): CurationMember => ({
  userId: card.ownerUserId,
  name: card.displayName,
  gender: card.gender,
  meta: describeProfileMeta(card),
});

export const mapCurationMembers = (members: MemberAccount[] | undefined, published: ProfileCard[]): CurationMember[] =>
  published.filter((card) => (members ?? []).some((member) => member.userId === card.ownerUserId)).map(mapCurationMember);

export const listAddableCandidates = (published: ProfileCard[], member: CurationMember, recommendations: MatchRecommendation[] | undefined): ProfileCard[] =>
  published.filter(
    (card) =>
      card.ownerUserId !== member.userId &&
      card.gender !== member.gender &&
      !(recommendations ?? []).some((recommendation) => recommendation.candidateUserId === card.ownerUserId),
  );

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
