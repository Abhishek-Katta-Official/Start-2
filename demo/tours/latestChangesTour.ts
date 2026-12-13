import type { Page } from '@playwright/test';
import { callApi } from '../data/callApi';
import { signInByPhone } from '../data/signInByPhone';
import type { DemoTour } from '../support/DemoTour';
import { demoSettings } from '../support/demoSettings';
import { renderCaption } from '../support/renderCaption';
import { signInWithOtp } from '../support/signInWithOtp';

const viewerPhone = '9833300005';
const featuredPhone = '9833300001';

async function scrollSlowly(page: Page) {
  for (const offset of [500, 1000, 1600, 0]) {
    await page.evaluate((top) => window.scrollTo({ top, behavior: 'smooth' }), offset);
    await page.waitForTimeout(1200);
  }
}

async function toggleSidebar(page: Page) {
  await page.getByRole('button', { name: 'Close sidebar' }).first().click();
  await page.waitForTimeout(2000);
  await page.getByRole('button', { name: 'Open sidebar' }).first().click();
}

async function openDropdown(page: Page) {
  await page.getByText('▾').first().click();
  await page.waitForTimeout(2500);
  await page.getByRole('dialog').last().getByText('Done', { exact: true }).click().catch(() => page.keyboard.press('Escape'));
}

async function openFeaturedProfile(page: Page) {
  const session = await signInByPhone(featuredPhone);
  const profile = await callApi<{ profileId: string }>('profiles/me', { token: session.accessToken });
  await page.goto(new URL(`/profile-view/${profile.profileId}`, demoSettings.portalUrls.public).toString());
  await page.waitForLoadState('domcontentloaded');
  await page.evaluate(renderCaption, { portal: 'Latest changes', title: 'New member detail page', narration: 'Portrait hero with highlights, interest and shortlist buttons, the gallery, and section cards.', position: '7 of 10' });
  await page.waitForTimeout(2500);
}

async function browseGallery(page: Page) {
  await page.getByLabel(/^Open photo 1 of/).first().click();
  await page.waitForTimeout(1800);
  await page.getByLabel('Next photo').click();
  await page.waitForTimeout(1800);
  await page.getByLabel('Close gallery').click();
}

async function showTabletDrawer(page: Page) {
  await page.setViewportSize({ width: 900, height: 900 });
  await page.getByRole('button', { name: 'Open menu' }).first().click();
  await page.waitForTimeout(2500);
  await page.getByRole('button', { name: 'Close menu' }).first().click();
}

async function showPhone(page: Page) {
  await page.setViewportSize({ width: 390, height: 844 });
  await page.waitForTimeout(1500);
  await scrollSlowly(page);
}

export const latestChangesTour: DemoTour = {
  portal: 'Latest changes',
  baseUrl: demoSettings.portalUrls.public,
  stops: [
    { title: 'Royal welcome page', path: '/', narration: 'The new royal and classic look: maroon, antique gold and parchment, serif headlines and ornamental dividers. A guest sees only Discover, Plans and Sign in in the sidebar.', act: scrollSlowly },
    { title: 'Sign in', path: '/sign-in', narration: `Aditya (${viewerPhone}) signs in with a mobile code. The sidebar tabs change with the session.`, act: (page) => signInWithOtp(page, viewerPhone) },
    { title: 'Grouped sidebar, active tab tracked', link: 'Matches', narration: 'Signed in, the sidebar shows grouped tabs (Discover, Connect, My profile, Membership) and keeps the current tab highlighted, even on pages without their own tab.' },
    { title: 'Close and open the sidebar', link: 'Search', narration: 'Every portal sidebar collapses to a rail of gold seals with unique monograms, and opens again.', act: toggleSidebar },
    { title: 'Dropdowns for every choice', link: 'Search', narration: 'Option chips are gone: every choice is a dropdown with search (from 8 options), Clear and Done, on every portal.', act: openDropdown },
    { title: 'Profile photo is mandatory', link: 'Profile', narration: 'A profile cannot be submitted without a profile photo. The Photos tab has the required profile photo card and the gallery.', act: (page) => page.getByText('Photos', { exact: true }).first().click() },
    { title: 'New member detail page', narration: 'The detail page: portrait hero with highlights, interest and shortlist buttons, the gallery, and section cards for personal, family, career and horoscope.', act: openFeaturedProfile },
    { title: 'Gallery with full-screen viewer', narration: 'Each member has a gallery. Tap a photo to open the full-screen viewer, move with Next and Previous, and close it.', act: browseGallery },
    { title: 'Tablet: menu drawer', narration: 'Between 768 and 1023 px the sidebar becomes a drawer that slides in from the menu button.', act: showTabletDrawer },
    { title: 'Phone width', path: '/', narration: 'Under 768 px: bottom tab bar, compact header and the same royal welcome.', act: showPhone },
  ],
};
