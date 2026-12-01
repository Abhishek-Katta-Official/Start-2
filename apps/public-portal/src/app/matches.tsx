import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { Notice, ScreenContainer } from '@matrimony/ui';
import { RecommendationList } from '../components/matches/RecommendationList';
import { RequireSession } from '../components/RequireSession';
import { useRecommendations } from '../hooks/useRecommendations';

function Recommendations() {
  const view = useRecommendations();
  return view.isLoading ? (
    <ActivityIndicator color={colors.primary} />
  ) : !view.isPublished ? (
    <Notice tone="warning" title="Your profile is not published yet" message="Recommendations appear once a matchmaker verifies your profile." />
  ) : (
    <RecommendationList recommendations={view.recommendations} />
  );
}

export default function MatchesScreen() {
  return (
    <ScreenContainer overline="Phase 3 · Match engine" title="Matches" subtitle="Fresh recommendations every day, ranked by compatibility.">
      <RequireSession>
        <Recommendations />
      </RequireSession>
    </ScreenContainer>
  );
}
