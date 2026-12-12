import type { DemoTour } from '../support/DemoTour';
import { demoSettings } from '../support/demoSettings';
import { signInWithOtp } from '../support/signInWithOtp';

export const metadataPortalTour: DemoTour = {
  portal: 'Metadata Portal',
  baseUrl: demoSettings.portalUrls.metadata,
  stops: [
    {
      title: 'Platform admin sign in',
      path: '/sign-in',
      narration: `Control Center for platform admins. Signing in as the seeded PlatformAdmin ${demoSettings.platformAdminPhone}.`,
      act: (page) => signInWithOtp(page, demoSettings.platformAdminPhone),
    },
    { title: 'Overview', link: 'Overview', narration: 'Platform statistics from every brick.' },
    { title: 'Users', link: 'Users', narration: 'Find users, change roles, lock and unlock accounts (never your own).' },
    { title: 'Roles', link: 'Roles', narration: 'Roles from the Identity catalogue and the permissions each one holds.' },
    { title: 'Permissions', link: 'Permissions', narration: 'MODULE.RESOURCE.ACTION permissions with allow and deny overrides per user; deny always wins.' },
    { title: 'Portal UI', link: 'Portal UI', narration: 'Draft and publish what each portal shows: hidden tabs, a maintenance notice and the Discover banner.' },
    { title: 'Preference profiles', link: 'Preferences', narration: 'Preference profiles and how they are allocated to users.' },
    { title: 'Back office', link: 'Back office', narration: 'Cases such as refunds, data exports, deletions and duplicate merges, approved or rejected here.' },
    { title: 'Master data', link: 'Master Data', narration: 'Reference lists used across the portals (read-only for now).' },
    { title: 'Member settings', link: 'Member settings', narration: 'Member field configuration per platform, tenant and branch.' },
    { title: 'Profile fields', link: 'Profile fields', narration: 'Profile field settings. Lower levels can only tighten them, and private fields can never become public.' },
    { title: 'Preference fields', link: 'Preference fields', narration: 'The 52 preference fields and their overrides (narrow only).' },
    { title: 'Search filters', link: 'Search filters', narration: 'The 35 search filters and which levels may use them.' },
    { title: 'Plans', link: 'Plans', narration: 'Immutable plan versions: Draft, Published, Retired, with prices and entitlements.' },
    { title: 'Payments', link: 'Payments', narration: 'All orders with statistics, and an order review with transactions, refunds, offline payments and webhooks.' },
    { title: 'Gateway', link: 'Gateway', narration: 'The active payment provider, its webhook URL and the webhook receipts.' },
    { title: 'Matching', link: 'Matching', narration: 'Scoring weights for the match engine. Changing them triggers recalculation.' },
    { title: 'Engagement', link: 'Engagement', narration: 'Interest limits, expiry and shortlist settings.' },
    { title: 'Tenants', link: 'Tenants', narration: 'Marriage bureaus as tenants: provisioning, activation, suspension and closure.' },
  ],
};
