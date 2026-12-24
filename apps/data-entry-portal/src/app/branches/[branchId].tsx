import { useLocalSearchParams } from 'expo-router';
import { ActionRow, ScreenContainer } from '@matrimony/ui';
import { BranchView } from '../../components/branches/BranchView';
import { RequireStaff } from '../../components/RequireStaff';
import { openBranches } from '../../helpers/openBranches';

export default function BranchScreen() {
  const { branchId } = useLocalSearchParams<{ branchId: string }>();
  return (
    <ScreenContainer overline="Bureau" title="Branch" subtitle="Details, opening hours, people and history.">
      <RequireStaff>
        <ActionRow actions={[{ label: 'Back to branches', onPress: openBranches, variant: 'ghost' }]} />
        <BranchView key={branchId} branchId={branchId} />
      </RequireStaff>
    </ScreenContainer>
  );
}
