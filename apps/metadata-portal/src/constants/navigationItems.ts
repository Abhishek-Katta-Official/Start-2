import type { NavigationItem } from '@matrimony/ui';

export const navigationItems: readonly NavigationItem[] = [
  { label: 'Overview', path: '/', audience: 'staff', group: 'Overview' },
  { label: 'Users', path: '/users', audience: 'platformAdmin', group: 'Access' },
  { label: 'Roles', path: '/roles', audience: 'platformAdmin', group: 'Access' },
  { label: 'Permissions', path: '/permissions', audience: 'platformAdmin', group: 'Access' },
  { label: 'Portal UI', path: '/portal-ui', audience: 'platformAdmin', group: 'Experience' },
  { label: 'Preferences', path: '/preferences', audience: 'platformAdmin', group: 'Experience' },
  { label: 'Master Data', path: '/master-data', audience: 'platformAdmin', group: 'Experience' },
  { label: 'Member settings', path: '/member-settings', audience: 'platformAdmin', group: 'Member rules' },
  { label: 'Profile fields', path: '/profile-settings', audience: 'platformAdmin', group: 'Member rules' },
  { label: 'Preference fields', path: '/preference-fields', audience: 'platformAdmin', group: 'Member rules' },
  { label: 'Search filters', path: '/search-fields', audience: 'platformAdmin', group: 'Member rules' },
  { label: 'Matching', path: '/matching', audience: 'platformAdmin', group: 'Member rules' },
  { label: 'Engagement', path: '/engagement', audience: 'platformAdmin', group: 'Member rules' },
  { label: 'Plans', path: '/plans', audience: 'platformAdmin', group: 'Commerce' },
  { label: 'Payments', path: '/payments', audience: 'platformAdmin', group: 'Commerce' },
  { label: 'Gateway', path: '/gateway', audience: 'platformAdmin', group: 'Commerce' },
  { label: 'Back office', path: '/back-office', audience: 'platformAdmin', group: 'Organisation' },
  { label: 'Tenants', path: '/tenants', audience: 'platformAdmin', group: 'Organisation' },
  { label: 'Account', path: '/account', audience: 'signedIn', group: 'Account' },
  { label: 'Sign in', path: '/sign-in', audience: 'guest', group: 'Account', matches: ['/forgot-password'] },
];
