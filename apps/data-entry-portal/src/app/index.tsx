import { router } from 'expo-router';
import { ActionRow, DataTable, InfoCard, ResponsiveGrid, ScreenContainer } from '@matrimony/ui';
import { RequireStaff } from '../components/RequireStaff';
import { useWorkspace } from '../hooks/useWorkspace';
import { describeWorkspaceOverline, mapRecentWork, mapWorkspaceCards } from '../mappers/workspaceMapper';

function TodaysWork() {
  const view = useWorkspace();
  return (
    <ScreenContainer
      overline={describeWorkspaceOverline(view)}
      title="Today's work"
      subtitle="Everything you need to enter, complete or correct today."
      actions={<ActionRow actions={[{ label: 'Register walk-in', onPress: () => router.push('/register') }, { label: 'Find member', onPress: () => router.push('/members') }]} />}
    >
      <ResponsiveGrid>
        {mapWorkspaceCards(view).map((card) => <InfoCard key={card.title} {...card} />)}
      </ResponsiveGrid>
      <DataTable title="Continue where you left off" columns={['Member', 'Section', 'Last edit', 'Status']} rows={mapRecentWork(view.myEdits.data, view.directory.entries)} emptyMessage="Members you edit will appear here." />
    </ScreenContainer>
  );
}

export default function WorkspaceScreen() {
  return (
    <RequireStaff>
      <TodaysWork />
    </RequireStaff>
  );
}
