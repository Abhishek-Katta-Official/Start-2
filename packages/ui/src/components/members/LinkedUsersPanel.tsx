import { useLinkedUsers } from '../../hooks/useLinkedUsers';
import { mapLinkRows, linkColumns } from '../../mappers/memberRowsMapper';
import { can } from '../../mappers/memberWorkspaceMapper';
import type { MemberPanelProps } from '../../types/MemberPanelProps';
import { DataTable } from '../display/DataTable';
import { Notice } from '../feedback/Notice';
import { ChangeError } from './ChangeError';
import { InviteUserForm } from './InviteUserForm';
import { SelectedLinkActions } from './SelectedLinkActions';

export function LinkedUsersPanel({ details }: MemberPanelProps) {
  const users = useLinkedUsers(details.member.id);
  return (
    <>
      <ChangeError error={users.change.error} />
      {users.invitationCode && <Notice tone="success" title={`Invitation code: ${users.invitationCode}`} message="Share this code. The person signs in and enters it under Memberships › Accept invitation. It expires in 14 days." />}
      <DataTable title="People who can manage this membership" columns={linkColumns} rows={mapLinkRows(users.links.data ?? [], users.setSelected)} emptyMessage="No one is linked yet." />
      {users.selected && can(details, 'LinkUser') && <SelectedLinkActions users={users} link={users.selected} />}
      {can(details, 'LinkUser') && <InviteUserForm users={users} isStaff={details.accessRole === 'Staff'} />}
    </>
  );
}
