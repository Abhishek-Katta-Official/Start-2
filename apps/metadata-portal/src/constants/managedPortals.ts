import type { ManagedPortal } from '../types/config/ManagedPortal';

export const managedPortals: readonly ManagedPortal[] = [
  { key: 'public', name: 'Public', themeKey: 'public', navigation: ['Search', 'Matches', 'Interests', 'Plans', 'Profile'], hasBanner: true },
  { key: 'data-entry', name: 'Data Entry', themeKey: 'dataEntry', navigation: ['Members', 'Register', 'Verification', 'History', 'Curate', 'Interests'], hasBanner: false },
  { key: 'metadata', name: 'Metadata', themeKey: 'metadata', navigation: ['Users', 'Permissions', 'Preferences', 'Back office', 'Master Data', 'Plans', 'Matching', 'Engagement', 'Tenants'], hasBanner: false },
];

export const managedPortalNames = managedPortals.map((portal) => portal.name);
