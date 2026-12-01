import type { UserSearchQuery } from '@matrimony/api-client';

export const userTabs: Record<string, UserSearchQuery> = {
  'All users': {},
  Staff: { isStaff: true },
  Members: { isStaff: false },
  Locked: { status: 'Locked' },
  Suspended: { status: 'Suspended' },
};

export const userTabNames = Object.keys(userTabs);

export const userDetailTabs = ['Overview', 'Roles', 'Access', 'Sessions', 'History'] as const;
