import type { NavigationItem } from '@matrimony/ui';

export const navigationItems: readonly NavigationItem[] = [
  { label: 'Discover', path: '/', audience: 'everyone', group: 'Discover' },
  { label: 'Search', path: '/search', audience: 'signedIn', group: 'Discover' },
  { label: 'Matches', path: '/matches', audience: 'signedIn', group: 'Discover' },
  { label: 'Interests', path: '/interests', audience: 'signedIn', group: 'Connect' },
  { label: 'Chat', path: '/chat', audience: 'signedIn', group: 'Connect' },
  { label: 'Shortlists', path: '/shortlists', audience: 'signedIn', group: 'Connect' },
  { label: 'Matchmaker', path: '/matchmaker', audience: 'signedIn', group: 'Connect' },
  { label: 'Photo requests', path: '/photo-requests', audience: 'signedIn', group: 'Connect' },
  { label: 'Onboarding', path: '/onboarding', audience: 'signedIn', group: 'My profile', matches: ['/profile-wizard', '/path'] },
  { label: 'Profile', path: '/profile', audience: 'signedIn', group: 'My profile' },
  { label: 'Preferences', path: '/preferences', audience: 'signedIn', group: 'My profile' },
  { label: 'Verification', path: '/verification', audience: 'signedIn', group: 'My profile' },
  { label: 'Privacy', path: '/privacy', audience: 'signedIn', group: 'My profile' },
  { label: 'Plans', path: '/plans', audience: 'everyone', group: 'Membership', matches: ['/checkout'] },
  { label: 'Payments', path: '/payments', audience: 'signedIn', group: 'Membership' },
  { label: 'Memberships', path: '/memberships', audience: 'signedIn', group: 'Membership', matches: ['/branches', '/bureau', '/invitation'] },
  { label: 'Notifications', path: '/notifications', audience: 'signedIn', group: 'Account' },
  { label: 'Account', path: '/account', audience: 'signedIn', group: 'Account' },
  { label: 'Sign in', path: '/sign-in', audience: 'guest', group: 'Account', matches: ['/forgot-password', '/register'] },
];
