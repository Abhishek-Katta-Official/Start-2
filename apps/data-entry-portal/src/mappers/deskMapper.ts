import type { DeskMember, DeskMemberDetail } from '@matrimony/api-client';
import { shortDate, type DataTableRow } from '@matrimony/ui';

export const deskColumns = ['Member', 'Matchmaker', 'May do', 'Permission ends', 'Open proposals', 'Change request'] as const;

const actionLabels: Readonly<Record<string, string>> = { 'interest.send': 'Send interests', 'interest.answer': 'Answer interests', 'shortlist.manage': 'Shortlists' };

export const describeAllowedActions = (member: DeskMember, actions: DeskMemberDetail['actions'] = []) =>
  member.allowedActions.map((code) => actions.find((action) => action.code === code)?.title ?? actionLabels[code] ?? code).join(', ') || 'Nothing yet';

export const mapDeskRows = (members: DeskMember[], onOpen: (memberUserId: string) => void): DataTableRow[] =>
  members.map((member) => ({
    key: member.memberUserId,
    cells: [member.displayName, member.matchmakerName, describeAllowedActions(member), shortDate(member.permissionExpiresOn), String(member.openProposalCount), member.changeRequestedOn ? 'Asked' : '—'],
    onPress: () => onOpen(member.memberUserId),
  }));
