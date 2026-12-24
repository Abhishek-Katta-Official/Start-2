import { ScreenContainer } from '@matrimony/ui';
import { RequireStaff } from '../../components/RequireStaff';
import { DeskMemberList } from '../../components/desk/DeskMemberList';

export default function DeskScreen() {
  return (
    <ScreenContainer overline="Matchmaker service" title="My members" subtitle="What each member lets you do, and what is waiting.">
      <RequireStaff>
        <DeskMemberList />
      </RequireStaff>
    </ScreenContainer>
  );
}
