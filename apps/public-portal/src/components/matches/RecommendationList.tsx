import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { Notice, ResponsiveGrid, countLabel, describeError } from '@matrimony/ui';
import { useDismissRecommendation } from '../../hooks/useDismissRecommendation';
import type { RecommendationListProps } from '../../types/RecommendationListProps';
import { RecommendationCard } from './RecommendationCard';
import { SetPreferencesPrompt } from './SetPreferencesPrompt';

export function RecommendationList({ recommendations }: RecommendationListProps) {
  const dismisser = useDismissRecommendation();
  return (
    <>
      {recommendations.isPending && <ActivityIndicator color={colors.primary} />}
      {(recommendations.error ?? dismisser.error) && <Notice tone="danger" title={describeError(recommendations.error ?? dismisser.error) ?? ''} />}
      {recommendations.data && recommendations.data.length === 0 && <SetPreferencesPrompt />}
      {recommendations.data && recommendations.data.length > 0 && (
        <Notice tone="info" title={`Today's ${countLabel(recommendations.data.length, 'recommendation', 'recommendations')}`} message="Both of your Must Haves are met. Open More on a card and choose Why? to see what matched." />
      )}
      {recommendations.data && recommendations.data.length > 0 && (
        <ResponsiveGrid>
          {recommendations.data.map((recommendation) => (
            <RecommendationCard key={recommendation.id} recommendation={recommendation} onDismiss={dismisser.mutate} />
          ))}
        </ResponsiveGrid>
      )}
    </>
  );
}
