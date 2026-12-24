import type { NavigationItem } from '@matrimony/ui';

export const navigationItems: readonly NavigationItem[] = [
  { label: 'Workspace', path: '/', audience: 'staff', group: 'Workspace' },
  { label: 'Members', path: '/members', audience: 'staff', group: 'Workspace' },
  { label: 'Memberships', path: '/memberships', audience: 'staff', group: 'Workspace' },
  { label: 'Register', path: '/register', audience: 'staff', group: 'Workspace' },
  { label: 'Onboarding', path: '/onboarding', audience: 'staff', group: 'Review' },
  { label: 'Verification', path: '/verification', audience: 'staff', group: 'Review', matches: ['/profiles'] },
  { label: 'History', path: '/history', audience: 'staff', group: 'Review' },
  { label: 'Curate', path: '/curation', audience: 'staff', group: 'Review' },
  { label: 'My members', path: '/desk', audience: 'staff', group: 'Engagement' },
  { label: 'Interests', path: '/engagement', audience: 'staff', group: 'Engagement' },
  { label: 'Payments', path: '/payments', audience: 'staff', group: 'Engagement' },
  { label: 'Branches', path: '/branches', audience: 'staff', group: 'Bureau' },
  { label: 'Account', path: '/account', audience: 'signedIn', group: 'Account' },
  { label: 'Sign in', path: '/sign-in', audience: 'guest', group: 'Account', matches: ['/forgot-password'] },
];
