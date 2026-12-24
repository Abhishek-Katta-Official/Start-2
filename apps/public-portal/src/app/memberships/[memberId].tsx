import { router, useLocalSearchParams } from 'expo-router';
import { MemberWorkspace, ScreenContainer } from '@matrimony/ui';
import { RequireSession } from '../../components/RequireSession';
import { openCandidateProfile } from '../../helpers/openCandidateProfile';

function MembershipWorkspace() {
  const { memberId } = useLocalSearchParams<{ memberId: string }>();
  return <MemberWorkspace memberId={memberId} onOpenProfile={() => router.push('/profile')} onViewCandidate={openCandidateProfile} onFindBureau={() => router.push('/bureau')} />;
}

export default function MembershipScreen() {
  return (
    <ScreenContainer overline="Membership" title="Manage membership" subtitle="Linked family members, delegated access, consents, status and requests.">
      <RequireSession>
        <MembershipWorkspace />
      </RequireSession>
    </ScreenContainer>
  );
}
