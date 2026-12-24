import { router, useLocalSearchParams, type Href } from 'expo-router';
import { ActionRow, ScreenContainer } from '@matrimony/ui';
import { RequireStaff } from '../../components/RequireStaff';
import { DeskMemberView } from '../../components/desk/DeskMemberView';

export default function DeskMemberScreen() {
  const { userId } = useLocalSearchParams<{ userId: string }>();
  return (
    <ScreenContainer overline="Matchmaker service" title="Member service" subtitle="Permission, proposed matches and what was done.">
      <RequireStaff>
        <ActionRow actions={[{ label: 'Back to my members', onPress: () => router.push('/desk' as Href), variant: 'ghost' }]} />
        <DeskMemberView key={userId} memberUserId={userId} />
      </RequireStaff>
    </ScreenContainer>
  );
}
