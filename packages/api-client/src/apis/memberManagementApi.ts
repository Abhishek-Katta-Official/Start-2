import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import { toQueryString } from '../request/toQueryString';
import type { GrantAccessRequest } from '../types/GrantAccessRequest';
import type { LifecycleRequest } from '../types/LifecycleRequest';
import type { LinkUserRequest } from '../types/LinkUserRequest';
import type { MemberAccessGrant } from '../types/MemberAccessGrant';
import type { MemberBranchAssignment } from '../types/MemberBranchAssignment';
import type { MemberConsent } from '../types/MemberConsent';
import type { MemberDeletionRequest } from '../types/MemberDeletionRequest';
import type { MemberDetails } from '../types/MemberDetails';
import type { MemberInvitation } from '../types/MemberInvitation';
import type { MemberMerge } from '../types/MemberMerge';
import type { MemberRegistration } from '../types/MemberRegistration';
import type { MemberRelationship } from '../types/MemberRelationship';
import type { MemberSearchQuery } from '../types/MemberSearchQuery';
import type { MemberSearchResult } from '../types/MemberSearchResult';
import type { MemberStatusChange } from '../types/MemberStatusChange';
import type { MemberTagAssignment } from '../types/MemberTagAssignment';
import type { MemberTenant } from '../types/MemberTenant';
import type { MemberUserLink } from '../types/MemberUserLink';
import type { MergePreview } from '../types/MergePreview';

const send = (method: string, body?: object) => ({ method, body: body ? JSON.stringify(body) : undefined });
const member = (memberId: string, path = '') => apiUrl(`members/${memberId}${path}`);

export const memberManagementApi = {
  search: (query: MemberSearchQuery) => requestJson<MemberSearchResult>(apiUrl(`members/search?${toQueryString(query)}`)),
  read: (memberId: string) => requestJson<MemberDetails>(member(memberId)),
  readByNumber: (memberNumber: string) => requestJson<MemberDetails>(apiUrl(`members/by-number/${encodeURIComponent(memberNumber)}`)),
  update: (memberId: string, body: { memberType?: string; isTestRecord?: boolean }) => requestJson<MemberDetails>(member(memberId), send('PATCH', body)),
  applyAction: (memberId: string, action: string, body: LifecycleRequest) => requestJson<MemberDetails>(member(memberId, `/${action}`), send('POST', body)),
  listStatusHistory: (memberId: string) => requestJson<MemberStatusChange[]>(member(memberId, '/status-history')),
  readRegistration: (memberId: string) => requestJson<MemberRegistration>(member(memberId, '/registration')),
  listUsers: (memberId: string) => requestJson<MemberUserLink[]>(member(memberId, '/users')),
  linkUser: (memberId: string, body: LinkUserRequest) => requestJson<MemberInvitation>(member(memberId, '/users'), send('POST', body)),
  updateLink: (memberId: string, linkId: string, body: Omit<LinkUserRequest, 'identityUserId' | 'reason'>) => requestJson<MemberUserLink>(member(memberId, `/users/${linkId}`), send('PATCH', body)),
  revokeLink: (memberId: string, linkId: string, reason: string) => requestJson<MemberUserLink>(member(memberId, `/users/${linkId}?${toQueryString({ reason })}`), send('DELETE')),
  resendInvitation: (memberId: string, linkId: string) => requestJson<MemberInvitation>(member(memberId, `/users/${linkId}/resend-invitation`), send('POST')),
  listGrants: (memberId: string) => requestJson<MemberAccessGrant[]>(member(memberId, '/access-grants')),
  grantAccess: (memberId: string, body: GrantAccessRequest) => requestJson<MemberAccessGrant>(member(memberId, '/access-grants'), send('POST', body)),
  revokeGrant: (memberId: string, grantId: string) => requestJson<MemberAccessGrant>(member(memberId, `/access-grants/${grantId}`), send('DELETE')),
  listTenants: (memberId: string) => requestJson<MemberTenant[]>(member(memberId, '/tenants')),
  associateTenant: (memberId: string, body: { tenantId: string; isPrimary: boolean; externalMemberReference: string | null; branchId: string | null }) => requestJson<MemberTenant[]>(member(memberId, '/tenants'), send('POST', body)),
  transferTenant: (memberId: string, membershipId: string, body: { destinationTenantId: string; destinationBranchId: string | null; reason: string }) => requestJson<MemberTenant[]>(member(memberId, `/tenants/${membershipId}/transfer`), send('POST', body)),
  listBranchHistory: (memberId: string) => requestJson<MemberBranchAssignment[]>(member(memberId, '/branches/history')),
  transferBranch: (memberId: string, body: { branchId: string; reason: string }) => requestJson<MemberBranchAssignment[]>(member(memberId, '/branches/transfer'), send('POST', body)),
  listRelationships: (memberId: string) => requestJson<MemberRelationship[]>(member(memberId, '/relationships')),
  relate: (memberId: string, body: { relatedMemberNumber: string; relationshipType: string }) => requestJson<MemberRelationship[]>(member(memberId, '/relationships'), send('POST', body)),
  decideRelationship: (memberId: string, relationshipId: string, body: { status: string; isVerified: boolean | null }) => requestJson<MemberRelationship[]>(member(memberId, `/relationships/${relationshipId}`), send('PATCH', body)),
  listConsents: (memberId: string) => requestJson<MemberConsent[]>(member(memberId, '/consents')),
  recordConsent: (memberId: string, body: { consentType: string; isGranted: boolean; channel?: string | null; evidenceReference?: string | null }) => requestJson<MemberConsent[]>(member(memberId, '/consents'), send('POST', body)),
  listTags: (memberId: string) => requestJson<MemberTagAssignment[]>(member(memberId, '/tags')),
  assignTag: (memberId: string, tagId: string) => requestJson<MemberTagAssignment[]>(member(memberId, '/tags'), send('POST', { tagId })),
  removeTag: (memberId: string, assignmentId: string) => requestJson<MemberTagAssignment[]>(member(memberId, `/tags/${assignmentId}`), send('DELETE')),
  requestDeletion: (memberId: string, body: { requestType: string; reasonCode: string; remarks: string | null }) => requestJson<MemberDeletionRequest>(member(memberId, '/deletion-requests'), send('POST', body)),
  listDeletionRequests: (memberId: string) => requestJson<MemberDeletionRequest[]>(member(memberId, '/deletion-requests')),
  reviewDeletion: (memberId: string, requestId: string, body: { decision: string; remarks: string | null }) => requestJson<MemberDeletionRequest>(member(memberId, `/deletion-requests/${requestId}/review`), send('POST', body)),
  listOpenDeletionRequests: () => requestJson<MemberDeletionRequest[]>(apiUrl('members/deletion-requests')),
  previewMerge: (memberId: string, targetMemberId: string) => requestJson<MergePreview>(member(memberId, `/merge/preview?${toQueryString({ targetMemberId })}`)),
  merge: (memberId: string, body: { targetMemberId: string; reason: string; confirm: boolean }) => requestJson<MemberMerge>(member(memberId, '/merge'), send('POST', body)),
  listMerges: (memberId: string) => requestJson<MemberMerge[]>(member(memberId, '/merges')),
};
