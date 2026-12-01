import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { Notice, ScreenContainer } from '@matrimony/ui';
import { BranchStep } from '../components/bureau/BranchStep';
import { MatchmakerStep } from '../components/bureau/MatchmakerStep';
import { SubscribeStep } from '../components/bureau/SubscribeStep';
import { RequireSession } from '../components/RequireSession';
import { useBranchSelection } from '../hooks/useBranchSelection';
import { useBureauSubscription } from '../hooks/useBureauSubscription';
import { useMatchmakerSelection } from '../hooks/useMatchmakerSelection';
import { useMyMember } from '../hooks/useMyMember';

function BureauChoice() {
  const member = useMyMember();
  const branches = useBranchSelection();
  const matchmakers = useMatchmakerSelection(branches.branch);
  const subscription = useBureauSubscription(branches.branch, matchmakers.matchmaker);
  return member.isPending || branches.branches.isPending ? (
    <ActivityIndicator color={colors.primary} />
  ) : (
    <>
      {member.data?.matchmakerId && <Notice tone="success" title="Your matchmaker is working for you" message="They will verify your profile and search the bureau database on your behalf." />}
      <BranchStep selection={branches} />
      {branches.branch && <MatchmakerStep selection={matchmakers} />}
      {branches.branch && matchmakers.matchmaker && <SubscribeStep subscription={subscription} />}
    </>
  );
}

export default function BureauScreen() {
  return (
    <ScreenContainer overline="Phase 2 · Path B" title="Local marriage bureau" subtitle="Choose a branch and a matchmaker for assisted matchmaking.">
      <RequireSession>
        <BureauChoice />
      </RequireSession>
    </ScreenContainer>
  );
}
