import type { MemberSearchQuery } from './types/MemberSearchQuery';

export const memberKeys = {
  all: ['members'] as const,
  lists: () => [...memberKeys.all, 'list'] as const,
  list: (filters: MemberSearchQuery) => [...memberKeys.lists(), filters] as const,
  mine: () => [...memberKeys.all, 'mine'] as const,
  details: (memberId: string) => [...memberKeys.all, 'details', memberId] as const,
  linkedUsers: (memberId: string) => [...memberKeys.details(memberId), 'users'] as const,
  accessGrants: (memberId: string) => [...memberKeys.details(memberId), 'grants'] as const,
  tenantAssociations: (memberId: string) => [...memberKeys.details(memberId), 'tenants'] as const,
  branchHistory: (memberId: string) => [...memberKeys.details(memberId), 'branches'] as const,
  statusHistory: (memberId: string) => [...memberKeys.details(memberId), 'status-history'] as const,
  records: (memberId: string, kind: string) => [...memberKeys.details(memberId), kind] as const,
  administration: (kind: string) => [...memberKeys.all, 'administration', kind] as const,
  options: () => [...memberKeys.all, 'options'] as const,
};
