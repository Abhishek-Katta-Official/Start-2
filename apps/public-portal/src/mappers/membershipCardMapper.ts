import type { MyMembership } from '@matrimony/api-client';
import { humanize, shortDate, type BureauNames } from '@matrimony/ui';

export const describeMembership = (membership: MyMembership, names: BureauNames) => {
  const { member, primaryManager, primaryTenant, currentBranchId } = membership.details;
  return [
    `${humanize(member.memberType)} · registered ${shortDate(member.registeredOn)}`,
    `Primary manager: ${primaryManager ? humanize(primaryManager.relationshipType) : 'none'} · ${membership.linkedUsers.filter((link) => link.status === 'Active').length || 1} linked`,
    `${names.tenantName(primaryTenant?.tenantId)} · ${names.branchName(currentBranchId)}`,
    membership.recentHistory[0] ? `Last change: ${humanize(membership.recentHistory[0].newStatus)} on ${shortDate(membership.recentHistory[0].changedOn)}` : 'No status changes yet',
  ];
};

export const describeMyRole = (membership: MyMembership) =>
  membership.details.accessRole === 'Self' ? 'Your own membership' : `You manage this as ${humanize(membership.myLink?.relationshipType ?? 'delegate')}`;
