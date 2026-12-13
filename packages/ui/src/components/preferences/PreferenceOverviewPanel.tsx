import { humanize } from '../../formatting/humanize';
import { shortDate } from '../../formatting/shortDate';
import { describePreferenceIssues, mapPreferenceLifecycleActions } from '../../mappers/preferenceManagementMapper';
import type { PreferencePanelProps } from '../../types/PreferencePanelProps';
import { ActionRow } from '../actions/ActionRow';
import { DataTable } from '../display/DataTable';
import { InfoCard } from '../display/InfoCard';
import { Notice } from '../feedback/Notice';
import { ResponsiveGrid } from '../layout/ResponsiveGrid';

export function PreferenceOverviewPanel({ management, preference }: PreferencePanelProps) {
  const blocking = describePreferenceIssues(preference);
  return (
    <>
      <ResponsiveGrid>
        <InfoCard title="Preference number" value={preference.preferenceNumber ?? '—'} description={preference.name} />
        <InfoCard title="Status" value={humanize(preference.status)} description={preference.currentVersionNumber ? `Active version v${preference.currentVersionNumber} · ${shortDate(preference.publishedOn)}` : 'Not activated yet'} />
        <InfoCard title="Completion" value={`${preference.completionPercent}%`} description="Optional sections never lower it." />
        <InfoCard title="Last confirmed" value={shortDate(preference.lastConfirmedOn) || '—'} description={preference.effectiveTo ? `Ends ${shortDate(preference.effectiveTo)}` : 'No end date'} />
      </ResponsiveGrid>
      {preference.hasUnpublishedChanges && <Notice tone="warning" title="Unpublished changes" message="Matching keeps using the active version until you activate these changes." />}
      {blocking.length > 0 && <Notice tone="danger" title="Fix these before activating" items={blocking} />}
      {management.confirmation && <Notice tone="warning" title="These changes exclude more candidates" message="Confirm to activate stricter criteria for:" items={management.confirmation} />}
      <DataTable title="Draft criteria" columns={['Criterion', 'Importance', 'Value', 'Negotiable']} rows={preference.criteria.map((criterion) => ({ key: criterion.id, cells: [criterion.label, humanize(criterion.matchMode), criterion.summary, criterion.isNegotiable ? 'Yes' : 'No'] }))} emptyMessage="No criteria yet. Open Criteria to add some." hasStatusColumn={false} />
      <ActionRow actions={mapPreferenceLifecycleActions(preference, management)} />
    </>
  );
}
