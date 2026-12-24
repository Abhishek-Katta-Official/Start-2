import { ActionRow, ScreenContainer } from '@matrimony/ui';
import { BranchMoveList } from '../../components/branches/BranchMoveList';
import { RequireStaff } from '../../components/RequireStaff';
import { openBranches } from '../../helpers/openBranches';

export default function BranchMovesScreen() {
  return (
    <ScreenContainer overline="Bureau" title="Moves between branches" subtitle="The new branch accepts, and the member can always choose to stay.">
      <RequireStaff>
        <ActionRow actions={[{ label: 'Back to branches', onPress: openBranches, variant: 'ghost' }]} />
        <BranchMoveList />
      </RequireStaff>
    </ScreenContainer>
  );
}
