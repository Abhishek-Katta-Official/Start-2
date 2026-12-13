import type { DemoTour } from '../support/DemoTour';
import { demoSettings } from '../support/demoSettings';
import { signInWithOtp } from '../support/signInWithOtp';

export const publicPortalTour: DemoTour = {
  portal: 'Public Portal',
  baseUrl: demoSettings.portalUrls.public,
  stops: [
    { title: 'Discover', path: '/', narration: 'The royal welcome page: hero, two paths, four steps and the trust promise. Guests see only Discover, Plans and Sign in; the banner comes from the Portal UI settings.' },
    { title: 'Plans (as a guest)', link: 'Plans', narration: 'Published plan versions are public. Prices are in minor units; "On request" plans are not self-service.' },
    {
      title: 'Sign in with a mobile code',
      path: '/sign-in',
      narration: `Phone OTP sign-in. In Development the code is shown on screen. Number ${demoSettings.memberPhone} becomes a new member on first sign-in.`,
      act: (page) => signInWithOtp(page, demoSettings.memberPhone),
    },
    { title: 'My profile', link: 'Profile', narration: 'The member workspace: profile number, lifecycle status, completion and quality score, and every section (basic, personal, family, career, lifestyle, horoscope, contact).' },
    { title: 'Profile wizard', path: '/profile-wizard', narration: 'Ten guided steps, including a mandatory profile photo and an optional gallery. Every saved step writes a new profile version.' },
    {
      title: 'Close and open the sidebar',
      link: 'Profile',
      narration: 'Every portal sidebar collapses to a rail of gold seals and opens again. Tabs are grouped and shown only when the signed-in user can use them.',
      act: async (page) => {
        await page.getByRole('button', { name: 'Close sidebar' }).first().click();
        await page.waitForTimeout(1500);
        await page.getByRole('button', { name: 'Open sidebar' }).first().click();
      },
    },
    { title: 'Partner preferences', link: 'Preferences', narration: 'Criteria with modes (must-have, preferred, excluded) are edited in a draft, then activated as an immutable version used by Matching and Search.' },
    { title: 'Onboarding progress', link: 'Onboarding', narration: 'System 01 tracks each member from registration to publication: profile, preferences, consent and plan steps.' },
    { title: 'Search', link: 'Search', narration: 'Basic, advanced, preference and combined search over published profiles, with saved searches, alerts and history. Blocked members never appear.' },
    { title: 'Daily matches', link: 'Matches', narration: 'Recommendations recalculated every night with a compatibility score, a "Why?" explanation and "Not interested".' },
    { title: 'Interests', link: 'Interests', narration: 'Send, accept, decline and withdraw interests. Daily limits depend on the plan; unanswered interests expire.' },
    { title: 'Shortlists', link: 'Shortlists', narration: 'Private named lists with priorities, notes, tags, reminders and side-by-side comparison of 2 to 4 profiles.' },
    { title: 'Chat', link: 'Chat', narration: 'Conversations open only for connected members who pass the privacy and safety checks. Messages are idempotent and editable for 15 minutes.' },
    { title: 'Choose a plan', link: 'Plans', narration: 'Signed in, the member can choose a plan. The subscription stays pending until Payment confirms the order.' },
    {
      title: 'Checkout (simulated gateway)',
      path: '/checkout?plan=BASIC',
      narration: 'Checkout opens a payment order. In Development the Simulated gateway captures it at once and the subscription activates a moment later.',
      act: (page) => page.getByText(/^Pay /).first().click(),
    },
    { title: 'Payment history', link: 'Payments', narration: 'Every order with its PAY- number, amount and status. Refunds and offline payments show here too.' },
    { title: 'Memberships', link: 'Memberships', narration: 'Accounts this login manages: self, family-managed or bureau-assisted, each with explicit access flags.' },
    { title: 'Marriage bureau', path: '/bureau', narration: 'Path B: members can take the assisted bureau service and get a matchmaker.' },
    { title: 'Account and security', link: 'Account', narration: 'Contacts, password, active sessions and sign-out. Sign-out and suspension apply on the very next request.' },
  ],
};
