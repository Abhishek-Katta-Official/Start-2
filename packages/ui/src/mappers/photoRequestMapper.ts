import type { PhotoAccessRequest, PhotoAccessRequestStatus } from '@matrimony/api-client';
import type { BadgeTone } from '../types/BadgeTone';
import type { PhotoRequestRowView } from '../types/PhotoRequestRowView';

const tones: Record<PhotoAccessRequestStatus, BadgeTone> = { Pending: 'pending', Approved: 'verified', Declined: 'rejected', Withdrawn: 'rejected', Revoked: 'rejected' };

const formatDate = (value: string) => new Date(value).toLocaleDateString(undefined, { day: 'numeric', month: 'short', year: 'numeric' });

const describePerson = (request: PhotoAccessRequest) =>
  request.counterpart ? `${request.counterpart.displayName}${request.counterpart.age ? `, ${request.counterpart.age}` : ''}` : 'A member';

const listActions = (request: PhotoAccessRequest, isConfirming: boolean): PhotoRequestRowView['actions'] =>
  isConfirming ? [{ label: 'Revoke access', decision: 'confirm-revoke', variant: 'primary' }, { label: 'Keep', decision: 'keep', variant: 'ghost' }]
  : request.direction === 'Outgoing' ? (request.status === 'Pending' ? [{ label: 'Withdraw request', decision: 'withdraw', variant: 'ghost' }] : [])
  : request.status === 'Pending' ? [{ label: `Approve ${describePerson(request)}`, decision: 'approve', variant: 'gold' }, { label: 'Decline', decision: 'decline', variant: 'ghost' }]
  : request.status === 'Approved' ? [{ label: 'Revoke', decision: 'revoke', variant: 'ghost' }]
  : [];

const describeStatus = (request: PhotoAccessRequest) =>
  request.direction === 'Outgoing' && request.status === 'Declined' ? 'Not available right now' : request.status;

export function mapPhotoRequestRow(request: PhotoAccessRequest, isConfirming: boolean): PhotoRequestRowView {
  return {
    title: describePerson(request),
    subtitle: `${request.counterpart?.headline ?? (request.counterpart ? `Profile ${request.counterpart.profileNumber}` : 'Profile details are not shared')} · asked ${formatDate(request.requestedOn)}${request.nextRequestAllowedOn && request.direction === 'Outgoing' ? ` · you can ask again after ${formatDate(request.nextRequestAllowedOn)}` : ''}`,
    badgeLabel: describeStatus(request),
    badgeTone: tones[request.status],
    confirmation: isConfirming ? 'They will no longer see these photos.' : null,
    actions: listActions(request, isConfirming),
  };
}
