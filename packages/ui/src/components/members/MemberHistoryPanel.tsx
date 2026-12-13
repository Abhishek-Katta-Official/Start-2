import { humanize } from '../../formatting/humanize';
import { shortDate } from '../../formatting/shortDate';
import { useMemberHistory } from '../../hooks/useMemberHistory';
import { mapStatusTimeline } from '../../mappers/memberRowsMapper';
import type { MemberPanelProps } from '../../types/MemberPanelProps';
import { ChangeTimeline } from '../display/ChangeTimeline';
import { InfoCard } from '../display/InfoCard';
import { ResponsiveGrid } from '../layout/ResponsiveGrid';

export function MemberHistoryPanel({ details }: MemberPanelProps) {
  const history = useMemberHistory(details.member.id);
  const registration = history.registration.data;
  return (
    <>
      {registration && (
        <ResponsiveGrid>
          <InfoCard title="Registration" value={humanize(registration.registrationKind)} description={`${humanize(registration.registrationChannel)} on ${shortDate(registration.registeredOn)}`} />
          <InfoCard title="Source" value={registration.sourceName ?? '—'} description={registration.registrationReference ?? undefined} />
          <InfoCard title="Merges" value={String(history.merges.data?.length ?? 0)} description={history.merges.data?.[0]?.mergeReference ?? undefined} />
        </ResponsiveGrid>
      )}
      <ChangeTimeline title="Status history" items={mapStatusTimeline(history.history.data ?? [])} emptyMessage="No status changes yet." />
    </>
  );
}
