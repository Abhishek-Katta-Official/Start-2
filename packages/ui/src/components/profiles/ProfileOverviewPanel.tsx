import { humanize } from '../../formatting/humanize';
import { mapLifecycleActions, mapSectionRows, sectionColumns } from '../../mappers/profileManagementMapper';
import type { ProfilePanelProps } from '../../types/ProfilePanelProps';
import { ActionRow } from '../actions/ActionRow';
import { DataTable } from '../display/DataTable';
import { InfoCard } from '../display/InfoCard';
import { Notice } from '../feedback/Notice';
import { ResponsiveGrid } from '../layout/ResponsiveGrid';

export function ProfileOverviewPanel({ management, profile, canRestoreArchived = false }: ProfilePanelProps) {
  return (
    <>
      <ResponsiveGrid>
        <InfoCard title="Profile number" value={profile.profileNumber} description={`For ${humanize(profile.profileFor)} · managed by ${humanize(profile.managedBy)}`} />
        <InfoCard title="Status" value={humanize(profile.status)} description={`Version ${profile.versionNumber}${profile.publishedVersionNumber ? ` · published v${profile.publishedVersionNumber}` : ''}`} />
        <InfoCard title="Completion" value={`${profile.completionPercent}%`} description="Weighted by section. Optional fields never lower it." />
        <InfoCard title="Quality" value={`${Math.round(profile.qualityScore)} / 100`} description="Valid required fields, consistency, an approved photo and a full About me." />
      </ResponsiveGrid>
      {profile.isReviewRequired && <Notice tone="warning" title="Review needed" message="Important details changed after approval. The profile goes back to review before it is shown again." />}
      {profile.missingFields.length > 0 && <Notice tone="info" title="Required before submitting" message={profile.missingFields.join(', ')} />}
      {profile.qualityIssues.length > 0 && <Notice tone="warning" title="Check these details" message={profile.qualityIssues.join(' ')} />}
      <DataTable title="Sections" columns={sectionColumns} rows={mapSectionRows(profile)} hasStatusColumn={false} />
      <ActionRow actions={mapLifecycleActions(profile, management, canRestoreArchived)} />
    </>
  );
}
