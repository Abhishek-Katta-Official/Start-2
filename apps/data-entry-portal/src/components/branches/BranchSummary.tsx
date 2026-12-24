import { FormCard, InfoCard, ResponsiveGrid, StatusBadge, describeOpening } from '@matrimony/ui';
import { describeBranchStatus } from '../../helpers/describeBranchStatus';
import { readWork } from '../../mappers/branchRowMapper';
import type { BranchSectionProps } from '../../types/BranchSectionProps';

export function BranchSummary({ detail }: BranchSectionProps) {
  const { branch, opening, work } = detail;
  return (
    <FormCard title={`${branch.name} (${branch.code})`} subtitle={branch.status === 'Active' ? describeOpening(opening) : "Members don't see this branch in their list."}>
      <StatusBadge label={describeBranchStatus(branch.status)} tone={branch.status === 'Active' ? 'verified' : branch.status === 'Closed' ? 'rejected' : 'pending'} />
      <ResponsiveGrid>
        <InfoCard title="Members" value={String(readWork(work, 'members'))} />
        <InfoCard title="Matchmakers" value={String(readWork(work, 'matchmakers'))} />
        <InfoCard title="Staff with access" value={String(readWork(work, 'staff'))} />
        <InfoCard title="Open moves" value={String(readWork(work, 'moves'))} />
      </ResponsiveGrid>
    </FormCard>
  );
}
