import type { Page } from '@playwright/test';
import type { DemoTour } from '../support/DemoTour';
import { demoSettings } from '../support/demoSettings';

async function glideTo(page: Page, text: string) {
  await page.getByText(text, { exact: true }).first().evaluate((node) => node.scrollIntoView({ behavior: 'smooth', block: 'start' }));
  await page.waitForTimeout(1500);
}

async function hoverPathCards(page: Page) {
  await glideTo(page, 'Choose how you search');
  await page.getByText('Digital Matrimony', { exact: true }).first().hover();
  await page.waitForTimeout(1500);
  await page.getByText('Marriage Bureau', { exact: true }).first().hover();
}

async function followPath(page: Page) {
  await glideTo(page, 'Choose how you search');
  await page.getByText('Explore plans', { exact: true }).first().click();
  await page.waitForTimeout(2500);
  await page.goBack();
}

async function toggleSidebar(page: Page) {
  await page.evaluate(() => window.scrollTo({ top: 0, behavior: 'smooth' }));
  await page.getByRole('button', { name: 'Close sidebar' }).first().click();
  await page.waitForTimeout(2200);
  await page.getByRole('button', { name: 'Open sidebar' }).first().click();
}

async function showWidth(page: Page, width: number, height: number) {
  await page.setViewportSize({ width, height });
  await page.waitForTimeout(1200);
  for (const top of [600, 1400, 2400, 0]) {
    await page.evaluate((offset) => window.scrollTo({ top: offset, behavior: 'smooth' }), top);
    await page.waitForTimeout(1200);
  }
}

export const welcomePageTour: DemoTour = {
  portal: 'Welcome page',
  baseUrl: demoSettings.portalUrls.public,
  stops: [
    { title: 'A royal beginning to forever', path: '/', narration: 'The Public Portal welcome page in the royal look: maroon, antique gold and parchment, serif headlines and ornamental dividers. As a guest, the sidebar shows only Discover, Plans and Sign in.' },
    { title: 'Two paths', narration: 'Digital Matrimony (self-service) and Marriage Bureau (a matchmaker at a branch), each with what it includes and one action.', act: hoverPathCards },
    { title: 'Four graceful steps', narration: 'How it works: create your profile with a required photo, set preferences, discover matches, connect with families.', act: (page) => glideTo(page, 'Four graceful steps') },
    { title: 'Built on trust', narration: 'Three promises (verified profiles, privacy you control, matchmakers on call) and a live count of published profiles from the API.', act: (page) => glideTo(page, 'Built on trust') },
    { title: 'Follow a path', narration: 'Each path card leads somewhere useful: Explore plans opens the published plans, and Back returns to the welcome page.', act: followPath },
    { title: 'Close and open the sidebar', narration: 'The sidebar collapses to a rail of gold seals and opens again, on every portal.', act: toggleSidebar },
    { title: 'Tablet width', narration: 'Between 768 and 1023 px the sidebar becomes a menu drawer and the cards reflow.', act: (page) => showWidth(page, 900, 1000) },
    { title: 'Phone width', narration: 'Under 768 px: compact header, bottom tab bar and single-column sections.', act: (page) => showWidth(page, 390, 844) },
  ],
};
