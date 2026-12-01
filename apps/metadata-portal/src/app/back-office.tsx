import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { DataTable, InfoCard, Notice, ResponsiveGrid, ScreenContainer, SegmentedTabs, describeError } from '@matrimony/ui';
import { RequirePlatformAdmin } from '../components/RequirePlatformAdmin';
import { CaseDecisionPanel } from '../components/back-office/CaseDecisionPanel';
import { NewCaseCard } from '../components/back-office/NewCaseCard';
import { backOfficeTabs } from '../constants/backOfficeOptions';
import { useBackOfficeScreen } from '../hooks/useBackOfficeScreen';
import { filterCases, mapCaseCards, mapCaseRows } from '../mappers/backOfficeMapper';

function BackOffice() {
  const view = useBackOfficeScreen();
  return (
    <ScreenContainer overline="Back office" title="Back office" subtitle="Refunds, data requests, duplicate merges, payment corrections and reports, decided and audited in one place." aside={<><CaseDecisionPanel view={view} /><NewCaseCard view={view} /></>}>
      <SegmentedTabs tabs={backOfficeTabs} active={view.tab} onChange={view.setTab} />
      {view.mutations.error && <Notice tone="danger" title={describeError(view.mutations.error) ?? ''} />}
      <ResponsiveGrid>
        {mapCaseCards(view.cases.data).map((card) => <InfoCard key={card.title} {...card} />)}
      </ResponsiveGrid>
      {view.cases.isPending ? (
        <ActivityIndicator color={colors.primary} />
      ) : (
        <DataTable title="Back-office queue" columns={['Item', 'Amount', 'Raised', 'Status']} rows={mapCaseRows(filterCases(view.cases.data, view.tab), view.select)} emptyMessage="No cases in this view." />
      )}
    </ScreenContainer>
  );
}

export default function BackOfficeScreen() {
  return (
    <RequirePlatformAdmin>
      <BackOffice />
    </RequirePlatformAdmin>
  );
}
