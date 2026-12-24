import { ScreenContainer } from '@matrimony/ui';
import { BranchList } from '../../components/branches/BranchList';
import { RequireStaff } from '../../components/RequireStaff';

export default function BranchesScreen() {
  return (
    <ScreenContainer overline="Bureau" title="Branches" subtitle="Where members are served, who works there and when it is open.">
      <RequireStaff>
        <BranchList />
      </RequireStaff>
    </ScreenContainer>
  );
}
