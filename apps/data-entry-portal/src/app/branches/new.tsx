import { ActionRow, ScreenContainer } from '@matrimony/ui';
import { NewBranchForm } from '../../components/branches/NewBranchForm';
import { RequireStaff } from '../../components/RequireStaff';
import { openBranches } from '../../helpers/openBranches';

export default function NewBranchScreen() {
  return (
    <ScreenContainer overline="Bureau" title="Add a branch" subtitle="Set it up first, then open it for members.">
      <RequireStaff>
        <ActionRow actions={[{ label: 'Back to branches', onPress: openBranches, variant: 'ghost' }]} />
        <NewBranchForm />
      </RequireStaff>
    </ScreenContainer>
  );
}
