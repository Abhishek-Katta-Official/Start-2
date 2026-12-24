import { router, type Href } from 'expo-router';
import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { ActionRow, ScreenContainer } from '@matrimony/ui';
import { BranchStep } from '../components/bureau/BranchStep';
import { MatchmakerChosenNotice } from '../components/bureau/MatchmakerChosenNotice';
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
      {member.data?.matchmakerId && <MatchmakerChosenNotice />}
      <BranchStep selection={branches} />
      {branches.branch && <MatchmakerStep selection={matchmakers} />}
      {branches.branch && matchmakers.matchmaker && <SubscribeStep subscription={subscription} />}
    </>
  );
}

export default function BureauScreen() {
  return (
    <ScreenContainer overline="Assisted matchmaking" title="Local marriage bureau" subtitle="Choose a branch and a matchmaker for assisted matchmaking." actions={<ActionRow actions={[{ label: 'Branches and opening hours', onPress: () => router.push('/branches' as Href), variant: 'secondary' }]} />}>
      <RequireSession>
        <BureauChoice />
      </RequireSession>
    </ScreenContainer>
  );
}
