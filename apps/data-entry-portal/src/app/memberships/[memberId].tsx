import { useLocalSearchParams } from 'expo-router';
import { MemberWorkspace, ScreenContainer } from '@matrimony/ui';
import { RequireStaff } from '../../components/RequireStaff';
import { openMember } from '../../helpers/openMember';

function StaffMembershipWorkspace() {
  const { memberId } = useLocalSearchParams<{ memberId: string }>();
  return <MemberWorkspace memberId={memberId} onOpenProfile={openMember} />;
}

export default function StaffMembershipScreen() {
  return (
    <ScreenContainer overline="Member management" title="Membership details" subtitle="Status, linked users, bureau and branch, registration, relationships, consents, tags, history and requests.">
      <RequireStaff>
        <StaffMembershipWorkspace />
      </RequireStaff>
    </ScreenContainer>
  );
}
