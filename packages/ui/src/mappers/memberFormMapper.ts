import type { GrantAccessRequest, LinkUserRequest, MemberUserLink } from '@matrimony/api-client';
import type { MemberGrantForm } from '../types/MemberGrantForm';
import type { MemberInviteForm } from '../types/MemberInviteForm';
import type { MemberReasonForm } from '../types/MemberReasonForm';

export const accessFlags = ['Primary manager', 'Can manage membership', 'Can edit profile', 'Receives notifications'] as const;

export const emptyInvite: MemberInviteForm = { identityUserId: '', relationshipType: 'Parent', access: ['Can manage membership', 'Receives notifications'], reason: '' };

export const emptyGrant: MemberGrantForm = { identityUserId: '', accessScope: 'Profile', expiresInDays: '30', reason: '' };

export const emptyReason: MemberReasonForm = { kind: '', reasonCode: '', remarks: '', target: '' };

export const mapLinkRequest = (values: MemberInviteForm): LinkUserRequest => ({
  identityUserId: values.identityUserId.trim() || null,
  relationshipType: values.relationshipType,
  isPrimary: values.access.includes('Primary manager'),
  canManageMembership: values.access.includes('Can manage membership'),
  canEditProfile: values.access.includes('Can edit profile'),
  canReceiveNotifications: values.access.includes('Receives notifications'),
  reason: values.reason.trim() || null,
});

export const mapPrimaryRequest = (link: MemberUserLink) => ({
  relationshipType: link.relationshipType,
  isPrimary: true,
  canManageMembership: link.canManageMembership,
  canEditProfile: link.canEditProfile,
  canReceiveNotifications: link.canReceiveNotifications,
});

export const mapGrantRequest = (values: MemberGrantForm): GrantAccessRequest => ({
  identityUserId: values.identityUserId.trim(),
  accessScope: values.accessScope,
  expiresOn: Number(values.expiresInDays) > 0 ? new Date(Date.now() + Number(values.expiresInDays) * 86_400_000).toISOString() : null,
  reason: values.reason.trim() || null,
});

export const toReasonCode = (value: string) => value.trim().toUpperCase().replace(/\s+/g, '_');
