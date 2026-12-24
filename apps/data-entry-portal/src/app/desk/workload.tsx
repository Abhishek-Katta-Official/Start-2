import { router, type Href } from 'expo-router';
import { ActionRow, ScreenContainer } from '@matrimony/ui';
import { RequireStaff } from '../../components/RequireStaff';
import { DeskWorkload } from '../../components/desk/DeskWorkload';

export default function DeskWorkloadScreen() {
  return (
    <ScreenContainer overline="Matchmaker service" title="Workload" subtitle="How many members each matchmaker looks after.">
      <RequireStaff>
        <ActionRow actions={[{ label: 'Back to my members', onPress: () => router.push('/desk' as Href), variant: 'ghost' }]} />
        <DeskWorkload />
      </RequireStaff>
    </ScreenContainer>
  );
}
