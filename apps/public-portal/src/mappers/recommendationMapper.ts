import type { MatchRecommendation } from '@matrimony/api-client';
import { humanize, mapVerifiedBadges } from '@matrimony/ui';
import { criterionDescriptions } from '../constants/criterionDescriptions';

export const matchmakerBadge = 'Recommended by your matchmaker';

export const mapRecommendationMeta = (recommendation: MatchRecommendation): string =>
  [
    recommendation.age ? `${recommendation.age}` : null,
    recommendation.city,
    recommendation.religion,
    recommendation.highestEducation,
    recommendation.occupation,
    recommendation.maritalStatus ? humanize(recommendation.maritalStatus) : null,
  ]
    .filter(Boolean)
    .join(' · ');

export const mapRecommendationScoreLabel = (recommendation: MatchRecommendation): string =>
  `Compatibility ${recommendation.score} of ${recommendation.maxScore}`;

export const mapRecommendationBadges = (recommendation: MatchRecommendation): string[] =>
  [...mapVerifiedBadges(recommendation.verifiedTypes), ...(recommendation.source === 'Matchmaker' ? [matchmakerBadge] : [])];

export const mapCriterionDescriptions = (criteria: readonly string[]): string[] =>
  criteria.map((criterion) => criterionDescriptions[criterion] ?? humanize(criterion));
