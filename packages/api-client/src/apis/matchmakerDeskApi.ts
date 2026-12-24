import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { DeskMember } from '../types/DeskMember';
import type { DeskMemberDetail } from '../types/DeskMemberDetail';
import type { DeskMemberScope } from '../types/DeskMemberScope';
import type { MatchmakerPermissionRecording } from '../types/MatchmakerPermissionRecording';
import type { MatchmakerProposalRequest } from '../types/MatchmakerProposalRequest';
import type { MatchmakerReassignment } from '../types/MatchmakerReassignment';
import type { MatchmakerWorkload } from '../types/MatchmakerWorkload';

const url = (path: string) => apiUrl(`matchmakers/desk/${path}`);

const post = (memberUserId: string, path: string, body?: object) =>
  requestJson<DeskMemberDetail>(url(`members/${memberUserId}/${path}`), { method: 'POST', body: body ? JSON.stringify(body) : undefined });

export const matchmakerDeskApi = {
  listMembers: (scope: DeskMemberScope) => requestJson<DeskMember[]>(url(`members?scope=${scope}`)),
  readMember: (memberUserId: string) => requestJson<DeskMemberDetail>(url(`members/${memberUserId}`)),
  recordPermission: (memberUserId: string, recording: MatchmakerPermissionRecording) => post(memberUserId, 'permission', recording),
  withdrawPermission: (memberUserId: string) => post(memberUserId, 'permission/withdraw'),
  propose: (memberUserId: string, proposal: MatchmakerProposalRequest) => post(memberUserId, 'proposals', proposal),
  withdrawProposal: (memberUserId: string, proposalId: string) => post(memberUserId, `proposals/${proposalId}/withdraw`),
  assign: (memberUserId: string, reassignment: MatchmakerReassignment) => post(memberUserId, 'assignment', reassignment),
  listWorkload: () => requestJson<MatchmakerWorkload[]>(url('workload')),
  saveCapacity: (matchmakerId: string, capacityLimit: number) =>
    requestJson<MatchmakerWorkload[]>(url(`workload/${matchmakerId}`), { method: 'PUT', body: JSON.stringify({ capacityLimit }) }),
};
