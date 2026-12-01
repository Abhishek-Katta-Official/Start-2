import { ActionRow, DataTable, InfoCard, Notice, ResponsiveGrid, ScreenContainer, describeError } from '@matrimony/ui';
import { RequirePlatformAdmin } from '../components/RequirePlatformAdmin';
import { useOverview } from '../hooks/useOverview';
import { mapConfigurationRows, mapOverviewCards } from '../mappers/overviewMapper';

function Overview() {
  const view = useOverview();
  return (
    <ScreenContainer
      overline="Control center"
      title="Overview"
      subtitle="Configuration, users and back-office work across all three portals."
      actions={<ActionRow actions={[{ label: view.publishAll.isPending ? 'Publishing…' : 'Publish all changes', onPress: () => view.publishAll.mutate() }]} />}
    >
      {view.publishAll.error && <Notice tone="danger" title={describeError(view.publishAll.error) ?? ''} />}
      <ResponsiveGrid>
        {mapOverviewCards(view).map((card) => <InfoCard key={card.title} {...card} />)}
      </ResponsiveGrid>
      <DataTable title="Configuration changes" columns={['Area', 'Applies to', 'Last change', 'Status']} rows={mapConfigurationRows(view.configuration.data)} emptyMessage="Nothing has been configured yet." />
    </ScreenContainer>
  );
}

export default function OverviewScreen() {
  return (
    <RequirePlatformAdmin>
      <Overview />
    </RequirePlatformAdmin>
  );
}
