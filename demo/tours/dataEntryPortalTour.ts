import type { DemoTour } from '../support/DemoTour';
import { demoSettings } from '../support/demoSettings';
import { signInWithOtp } from '../support/signInWithOtp';

export const dataEntryPortalTour: DemoTour = {
  portal: 'Data Entry Portal',
  baseUrl: demoSettings.portalUrls.dataEntry,
  stops: [
    {
      title: 'Staff sign in',
      path: '/sign-in',
      narration: `Bureau Workbench for brokers, matchmakers and branch staff. Signing in as matchmaker ${demoSettings.bureauStaffPhone} (seeded: Lakshmi P., Sri Lakshmi Marriage Bureau).`,
      act: (page) => signInWithOtp(page, demoSettings.bureauStaffPhone),
    },
    { title: 'Workspace', link: 'Workspace', narration: 'The day at a glance for the signed-in staff member and their branch.' },
    { title: 'Members', link: 'Members', narration: 'Every member record inside the staff scope. Each edit is recorded and can be reverted.' },
    {
      title: 'Edit a member',
      link: 'Members',
      narration: 'Opening a member shows every section with "Edited" markers, change history, preferences and versions, and search on the member\'s behalf.',
      act: (page) => page.getByText(/^\d{1,3}%$/).first().click(),
    },
    { title: 'Memberships', link: 'Memberships', narration: 'Server-side search over member accounts, with membership details, managers and access grants.' },
    { title: 'Register a walk-in', link: 'Register', narration: 'Register a client who walks into the bureau: account, member record and consent in one flow.' },
    { title: 'Onboarding cases', link: 'Onboarding', narration: 'System 01 cases for the branch: which step each member is on, overrides and approval for publication.' },
    { title: 'Verification', link: 'Verification', narration: 'Review queues for profiles, photos and documents before they are published.' },
    { title: 'Change history', link: 'History', narration: 'Field-level history of profile and member changes. Supervisors can revert a change, and the revert is recorded too.' },
    { title: 'Curate matches', link: 'Curate', narration: 'Matchmakers override recommendations for assisted members; the engine recalculates afterwards.' },
    { title: 'Interests for members', link: 'Interests', narration: 'Send and answer interests on behalf of assisted members. The acting staff member is recorded.' },
    { title: 'Payments desk', link: 'Payments', narration: 'Orders awaiting payment, recording offline payments (cash, UPI, cheque), confirmations by a second person, and refund requests and approvals.' },
    { title: 'Leads', path: '/leads', narration: 'Placeholder: the CRM brick is not built yet (see docs/reports/missing-parts-2026-12-12.md).' },
    { title: 'Account', link: 'Account', narration: 'The staff member\'s own contacts, password and sessions.' },
  ],
};
