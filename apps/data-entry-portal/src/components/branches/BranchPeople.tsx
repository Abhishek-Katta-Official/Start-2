import { DataTable } from '@matrimony/ui';
import { useMyPermissionCodes } from '../../hooks/useMyPermissionCodes';
import type { BranchSectionProps } from '../../types/BranchSectionProps';
import { BranchMatchmakers } from './BranchMatchmakers';

export function BranchPeople({ detail }: BranchSectionProps) {
  const codes = useMyPermissionCodes();
  return (
    <>
      {codes.includes('MATCHMAKER.ASSIGNMENT.VIEW') && <BranchMatchmakers detail={detail} />}
      <DataTable title="Staff with access" columns={['Name', 'Role']} rows={detail.staff.map((person) => ({ key: `${person.userId}-${person.roleCode}`, cells: [person.displayName, person.roleName] }))} emptyMessage="Nobody has a role at this branch yet. An administrator gives roles under Users in the Metadata Portal." hasStatusColumn={false} />
    </>
  );
}
