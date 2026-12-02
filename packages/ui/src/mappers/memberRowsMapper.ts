import type {
  MemberAccessGrant,
  MemberBranchAssignment,
  MemberConsent,
  MemberDeletionRequest,
  MemberRelationship,
  MemberStatusChange,
  MemberTagAssignment,
  MemberTenant,
  MemberUserLink,
} from '@matrimony/api-client';
import { humanize } from '../formatting/humanize';
import { shortDate } from '../formatting/shortDate';
import type { BureauNames } from '../types/BureauNames';
import type { DataTableRow } from '../types/DataTableRow';
import type { TimelineItem } from '../types/TimelineItem';

const shortId = (value: string | null) => (value ? `…${value.slice(-6)}` : 'Invitation pending');

const flags = (link: MemberUserLink) =>
  [link.isPrimary && 'Primary', link.canManageMembership && 'Membership', link.canEditProfile && 'Profile', link.canReceiveNotifications && 'Notifications'].filter(Boolean).join(', ') || 'None';

export const linkColumns = ['Person', 'Relationship', 'Access', 'Linked', 'Status'] as const;

export const mapLinkRows = (links: readonly MemberUserLink[], onSelect: (link: MemberUserLink) => void): DataTableRow[] =>
  links.map((link) => ({ key: link.id, cells: [shortId(link.identityUserId), humanize(link.relationshipType), flags(link), shortDate(link.linkedOn ?? link.invitationSentOn), link.status], onPress: () => onSelect(link) }));

export const grantColumns = ['Person', 'Scope', 'Granted', 'Expires', 'Status'] as const;

export const mapGrantRows = (grants: readonly MemberAccessGrant[], onSelect: (grant: MemberAccessGrant) => void): DataTableRow[] =>
  grants.map((grant) => ({ key: grant.id, cells: [shortId(grant.identityUserId), humanize(grant.accessScope), shortDate(grant.grantedOn), grant.expiresOn ? shortDate(grant.expiresOn) : 'Never', grant.isEffective ? 'Active' : 'Revoked'], onPress: () => onSelect(grant) }));

export const tenantColumns = ['Bureau', 'Primary', 'Joined', 'Left', 'Reference', 'Status'] as const;

export const mapTenantRows = (tenants: readonly MemberTenant[], names: BureauNames): DataTableRow[] =>
  tenants.map((membership) => ({ key: membership.id, cells: [names.tenantName(membership.tenantId), membership.isPrimary ? 'Yes' : 'No', shortDate(membership.joinedOn), shortDate(membership.leftOn), membership.externalMemberReference ?? '—', membership.membershipStatus] }));

export const branchColumns = ['Branch', 'Assigned', 'Until', 'Remarks', 'Reason'] as const;

export const mapBranchRows = (history: readonly MemberBranchAssignment[], names: BureauNames): DataTableRow[] =>
  history.map((assignment) => ({ key: assignment.id, cells: [names.branchName(assignment.branchId), shortDate(assignment.assignedOn), assignment.unassignedOn ? shortDate(assignment.unassignedOn) : 'Current', assignment.remarks ?? '—', humanize(assignment.assignmentReason)] }));

export const relationshipColumns = ['Related member', 'Relationship', 'Verified', 'Since', 'Status'] as const;

export const mapRelationshipRows = (relationships: readonly MemberRelationship[], onSelect: (relationship: MemberRelationship) => void): DataTableRow[] =>
  relationships.map((relationship) => ({ key: relationship.id, cells: [relationship.relatedMemberNumber ?? '—', humanize(relationship.relationshipType), relationship.isVerified ? 'Yes' : 'No', shortDate(relationship.createdOn), relationship.status], onPress: () => onSelect(relationship) }));

export const consentColumns = ['Consent', 'Version', 'Channel', 'Captured', 'Decision'] as const;

export const mapConsentRows = (consents: readonly MemberConsent[]): DataTableRow[] =>
  consents.map((consent) => ({ key: consent.id, cells: [humanize(consent.consentType), consent.consentVersion, humanize(consent.captureChannel), shortDate(consent.capturedOn), consent.isGranted ? 'Granted' : 'Withdrawn'] }));

export const tagColumns = ['Tag', 'Assigned', 'Removed', 'Status'] as const;

export const mapTagRows = (assignments: readonly MemberTagAssignment[], onSelect: (assignment: MemberTagAssignment) => void): DataTableRow[] =>
  assignments.map((assignment) => ({ key: assignment.id, cells: [assignment.tagName ?? assignment.tagCode ?? '—', shortDate(assignment.assignedOn), shortDate(assignment.removedOn), assignment.removedOn ? 'Removed' : 'Active'], onPress: assignment.removedOn ? undefined : () => onSelect(assignment) }));

export const requestColumns = ['Request', 'Reason', 'Requested', 'Reviewed', 'Status'] as const;

export const mapRequestRows = (requests: readonly MemberDeletionRequest[], onSelect: (request: MemberDeletionRequest) => void): DataTableRow[] =>
  requests.map((request) => ({ key: request.id, cells: [humanize(request.requestType), request.reasonCode, shortDate(request.requestedOn), shortDate(request.reviewedOn), humanize(request.status)], onPress: () => onSelect(request) }));

export const mapStatusTimeline = (history: readonly MemberStatusChange[]): TimelineItem[] =>
  history.map((change) => ({ key: change.id, title: `${change.previousStatus ? humanize(change.previousStatus) : 'New'} → ${humanize(change.newStatus)}`, detail: [change.reasonCode, change.remarks].filter(Boolean).join(' · '), meta: shortDate(change.changedOn) }));
