import { router, type Href } from 'expo-router';
import { ActionRow, BranchMoveNotice, ScreenContainer } from '@matrimony/ui';
import { BranchFinder } from '../components/branches/BranchFinder';
import { RequireSession } from '../components/RequireSession';

export default function BranchesScreen() {
  return (
    <ScreenContainer
      overline="Local marriage bureau"
      title="Our branches"
      subtitle="Where to find us, and when someone is there."
      actions={<ActionRow actions={[{ label: 'Choose a branch and matchmaker', onPress: () => router.push('/bureau' as Href) }]} />}
    >
      <RequireSession>
        <BranchMoveNotice />
        <BranchFinder />
      </RequireSession>
    </ScreenContainer>
  );
}
