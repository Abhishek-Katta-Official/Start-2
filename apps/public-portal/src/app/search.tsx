import { searchApi } from '@matrimony/api-client';
import { CandidateSearchPanel, ScreenContainer } from '@matrimony/ui';
import { router, type Href } from 'expo-router';
import { RequireSession } from '../components/RequireSession';
import { SearchCandidateActions } from '../components/search/SearchCandidateActions';

export default function SearchScreen() {
  return (
    <ScreenContainer overline="Phase 2 · Path A" title="Search" subtitle="Find published, verified profiles by your own filters, your partner preferences, or both.">
      <RequireSession>
        <CandidateSearchPanel api={searchApi.mine} cacheKey="me" resultLayout="tiles" renderActions={(candidate) => <SearchCandidateActions candidate={candidate} />} onOpenProfile={() => router.push('/profile' as Href)} />
      </RequireSession>
    </ScreenContainer>
  );
}
