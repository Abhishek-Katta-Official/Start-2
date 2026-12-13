import type { OverflowAction } from '@matrimony/ui';
import type { RecommendationActionSource } from '../types/RecommendationActionSource';

export function toRecommendationActions(source: RecommendationActionSource): OverflowAction[] {
  return [
    { label: 'Shortlist', onPress: source.shortlist },
    { label: source.isExplained ? 'Hide why' : 'Why?', onPress: source.toggleExplanation },
    { label: 'Not interested', onPress: source.dismiss, isDestructive: true },
  ];
}
