import { ActionRow, DataTable, FormCard, Notice, TextField } from '@matrimony/ui';
import { useClosureReviews } from '../../hooks/useClosureReviews';
import { mapReviewRows } from '../../mappers/memberSettingsMapper';

export function ClosureReviewPanel() {
  const reviews = useClosureReviews();
  const selected = reviews.selected;
  return (
    <>
      {reviews.change.error && <Notice tone="danger" title={reviews.change.error} />}
      <DataTable title="Open closure and deletion requests" columns={['Member', 'Request', 'Reason', 'Requested', 'Status']} rows={mapReviewRows(reviews.requests.data ?? [], reviews.setSelected)} emptyMessage="No requests waiting for review." />
      {selected && (
        <FormCard title={`Review ${selected.requestType.toLowerCase()} request`} subtitle="Approving closes the membership. Deletion and anonymisation are then completed by the privacy team; financial records are retained as required.">
          <TextField label="Review remarks" value={reviews.remarks} onChangeText={reviews.setRemarks} />
          <ActionRow actions={[
            ...(selected.status === 'Approved' ? [{ label: 'Mark completed', onPress: () => reviews.decide(selected, 'Complete') }] : [{ label: 'Approve', onPress: () => reviews.decide(selected, 'Approve') }, { label: 'Reject', onPress: () => reviews.decide(selected, 'Reject'), variant: 'secondary' as const }]),
          ]} />
        </FormCard>
      )}
    </>
  );
}
