import { router } from 'expo-router';
import { matchmakerApi } from '@matrimony/api-client';
import { MatchmakerServicePanel, ScreenContainer } from '@matrimony/ui';
import { RequireSession } from '../components/RequireSession';
import { openCandidateProfile } from '../helpers/openCandidateProfile';

export default function MatchmakerScreen() {
  return (
    <ScreenContainer overline="Connect" title="My matchmaker" subtitle="See who looks after your search, say what they may do for you, and answer the matches they suggest.">
      <RequireSession>
        <MatchmakerServicePanel api={matchmakerApi.mine} cacheKey="me" onViewProfile={openCandidateProfile} onFindBureau={() => router.navigate('/bureau')} />
      </RequireSession>
    </ScreenContainer>
  );
}
