import { DataTable, Notice, countLabel, describeError } from '@matrimony/ui';
import { useCheckQueue } from '../../hooks/useCheckQueue';
import { checkQueueColumns, mapCheckQueueRows } from '../../mappers/checkReviewMapper';
import { CheckReviewPanel } from './CheckReviewPanel';

export function CheckReviewDesk() {
  const { queue, selectedId, select } = useCheckQueue();
  const items = queue.data ?? [];
  return selectedId ? (
    <CheckReviewPanel key={selectedId} caseId={selectedId} onClose={() => select(null)} />
  ) : (
    <>
      {queue.isError ? (
        <Notice tone="danger" title={describeError(queue.error) ?? 'The checks could not load.'} />
      ) : (
        <Notice tone="info" title={countLabel(items.length, 'check waiting', 'checks waiting')} message="Compare the detail on the profile with the member's document. You approve one detail, not the whole person." />
      )}
      <DataTable title="Checks to review" columns={checkQueueColumns} rows={mapCheckQueueRows(items, select)} emptyMessage="No checks waiting." />
    </>
  );
}
