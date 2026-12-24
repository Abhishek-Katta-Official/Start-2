import { DataTable, InfoCard, ResponsiveGrid, ScreenContainer, SegmentedTabs } from '@matrimony/ui';
import { RequireStaff } from '../components/RequireStaff';
import { ReviewQueueList } from '../components/ReviewQueueList';
import { CheckReviewDesk } from '../components/checks/CheckReviewDesk';
import { DocumentModerationList } from '../components/moderation/DocumentModerationList';
import { PhotoModerationList } from '../components/moderation/PhotoModerationList';
import { useMediaModeration } from '../hooks/useMediaModeration';
import { verificationTabs } from '../constants/verificationTabs';
import { useVerificationScreen } from '../hooks/useVerificationScreen';
import { mapReviewCards, mapReviewRows } from '../mappers/reviewActivityMapper';

function Verification() {
  const view = useVerificationScreen();
  const moderation = useMediaModeration();
  return (
    <>
      <SegmentedTabs tabs={verificationTabs} active={view.tab} onChange={view.setTab} />
      <ResponsiveGrid>
        {mapReviewCards(view.review.queue.data?.length ?? 0, view.activity.approved.length, view.activity.rejected.length).map((card) => <InfoCard key={card.title} {...card} />)}
      </ResponsiveGrid>
      {view.tab === 'Queue' ? (
        <ReviewQueueList review={view.review} />
      ) : view.tab === 'Photos' ? (
        <PhotoModerationList moderation={moderation} />
      ) : view.tab === 'Documents' ? (
        <DocumentModerationList moderation={moderation} />
      ) : view.tab === 'Checks' ? (
        <CheckReviewDesk />
      ) : (
        <DataTable title={view.tab} columns={['Member', 'Check', 'When', 'Status']} rows={mapReviewRows(view.tab === 'Approved today' ? view.activity.approved : view.activity.rejected, view.members)} emptyMessage="Nothing reviewed in this view today." />
      )}
    </>
  );
}

export default function VerificationScreen() {
  return (
    <ScreenContainer overline="Trust & safety" title="Verification" subtitle="Check entered data against documents and correct it before approving.">
      <RequireStaff>
        <Verification />
      </RequireStaff>
    </ScreenContainer>
  );
}
