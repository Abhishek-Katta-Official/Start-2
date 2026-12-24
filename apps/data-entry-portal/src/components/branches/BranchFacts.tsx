import { InfoCard, ResponsiveGrid } from '@matrimony/ui';
import { describeBranchKind } from '../../mappers/branchFormMapper';
import type { BranchSectionProps } from '../../types/BranchSectionProps';

export function BranchFacts({ detail }: BranchSectionProps) {
  const { branch } = detail;
  return (
    <ResponsiveGrid>
      <InfoCard title="Address" value={branch.address} description={branch.city} />
      <InfoCard title="Phone" value={branch.phoneNumber} description={branch.email ?? undefined} />
      <InfoCard title="Kind of branch" value={describeBranchKind(branch.kind)} description={branch.timeZoneId} />
    </ResponsiveGrid>
  );
}
