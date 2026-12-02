import { useState } from 'react';
import { memberManagementApi, type MemberUserLink } from '@matrimony/api-client';
import { emptyInvite, mapLinkRequest, mapPrimaryRequest } from '../mappers/memberFormMapper';
import { useFormState } from './useFormState';
import { useMemberChange } from './useMemberChange';
import { useMemberRecords } from './useMemberRecords';

export function useLinkedUsers(memberId: string) {
  const links = useMemberRecords(memberId, 'users', memberManagementApi.listUsers);
  const [selected, setSelected] = useState<MemberUserLink | null>(null);
  const [invitationCode, setInvitationCode] = useState<string | null>(null);
  const form = useFormState(emptyInvite);
  const change = useMemberChange();
  return {
    links, selected, setSelected, invitationCode, form, change,
    link: () => change.run(() => memberManagementApi.linkUser(memberId, mapLinkRequest(form.values)).then((created) => setInvitationCode(created.invitationCode || null))),
    revoke: (link: MemberUserLink) => change.run(() => memberManagementApi.revokeLink(memberId, link.id, form.values.reason || 'Removed by a manager').then(() => setSelected(null))),
    makePrimary: (link: MemberUserLink) => change.run(() => memberManagementApi.updateLink(memberId, link.id, mapPrimaryRequest(link))),
    resend: (link: MemberUserLink) => change.run(() => memberManagementApi.resendInvitation(memberId, link.id).then((reissued) => setInvitationCode(reissued.invitationCode))),
  };
}
