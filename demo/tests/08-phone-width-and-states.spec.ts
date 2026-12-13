import { expect, test, type Page } from '@playwright/test';
import { sendInterest } from '../data/qa/qaInterests';
import { createQaPerson, type QaPerson } from '../data/qa/qaPeople';
import { uploadApprovedPhoto } from '../data/qa/qaPhotos';
import { okApi, rawApi } from '../data/qa/rawApi';
import { expectNoHorizontalOverflow, exactText, listDuplicateButtonNames, listUnnamedControls, openPortalPath, portals, saveShot, signInOnPortal } from '../support/qaPortal';

const phone = { width: 390, height: 844 };
const tablet = { width: 800, height: 1024 };

async function checkScreen(page: Page, route: string, readyText: string, shot: string) {
  await openPortalPath(page, portals.public, route);
  await expect(page.getByText(readyText).first()).toBeVisible();
  await page.waitForTimeout(800);
  await saveShot(page, shot);
  await expectNoHorizontalOverflow(page);
  expect(await listUnnamedControls(page)).toEqual([]);
}

test.describe('New screens at phone width (390 px)', () => {
  test.use({ viewport: phone });
  let busy: QaPerson;

  test.beforeAll(async () => {
    busy = await createQaPerson('Uma', 'Female');
    const admirer = await createQaPerson('Vinod', 'Male');
    await uploadApprovedPhoto(busy, 'OnRequest', [120, 60, 160]);
    await sendInterest(admirer, busy, 'A message long enough to wrap across several lines on a narrow phone screen without breaking the layout of the card.');
    await rawApi(`profiles/${busy.profileId}/photo-requests`, { method: 'POST', token: await admirer.token(), body: {} });
    await okApi('privacy-safety/blocks', { method: 'POST', token: await busy.token(), body: { blockedUserId: (await createQaPerson('Wasim', 'Male')).userId, reasonCode: null, reason: null } });
  });

  test('/privacy: Visibility, Blocked and Consents fit and every control is named', async ({ page }) => {
    await signInOnPortal(page, portals.public, busy.phone);
    await checkScreen(page, '/privacy', 'Who can find my profile', 'phone-privacy-visibility');
    await page.getByRole('tab', { name: exactText('Blocked') }).click();
    await expect(page.getByRole('button', { name: exactText('Unblock') })).toBeVisible();
    await saveShot(page, 'phone-privacy-blocked');
    await expectNoHorizontalOverflow(page);
    expect(await listUnnamedControls(page)).toEqual([]);
    await page.getByRole('tab', { name: exactText('Consents') }).click();
    await expect(page.getByText('No consents recorded').first()).toBeVisible();
    await expectNoHorizontalOverflow(page);
  });

  test('/photo-requests fits and every control is named', async ({ page }) => {
    await signInOnPortal(page, portals.public, busy.phone);
    await checkScreen(page, '/photo-requests', 'Photo requests', 'phone-photo-requests');
    await expect(page.getByRole('button', { name: /^Approve / })).toBeVisible();
  });

  test('/interests fits, every control is named and card buttons say who they act on', async ({ page }) => {
    await signInOnPortal(page, portals.public, busy.phone);
    await checkScreen(page, '/interests', 'Interests', 'phone-interests');
    await expect(page.getByRole('button', { name: /^Accept: / })).toBeVisible();
  });
});

test.describe('New screens at tablet width (800 px)', () => {
  test.use({ viewport: tablet });

  test('QA-20261213-8 /privacy, /photo-requests and /interests fit without horizontal scrolling', async ({ page }) => {
    test.fail(true, 'QA-20261213-8: the tablet top navigation does not wrap or scroll, so the whole page is about 1227 px wide');
    const member = await createQaPerson('Yamini', 'Female');
    await signInOnPortal(page, portals.public, member.phone);
    for (const [route, text] of [['/privacy', 'Who can find my profile'], ['/photo-requests', 'Photo requests'], ['/interests', 'Interests']]) {
      await openPortalPath(page, portals.public, route);
      await expect(page.getByText(text).first()).toBeVisible();
      if (route === '/privacy') await saveShot(page, 'tablet-privacy-overflow');
      await expectNoHorizontalOverflow(page);
    }
  });
});

test.describe('Empty and error states', () => {
  let fresh: QaPerson;

  test.beforeAll(async () => {
    fresh = await createQaPerson('Zarina', 'Female');
  });

  test('empty states explain what will appear', async ({ page }) => {
    await signInOnPortal(page, portals.public, fresh.phone);
    await openPortalPath(page, portals.public, '/photo-requests');
    await expect(page.getByText('No photo requests')).toBeVisible();
    await openPortalPath(page, portals.public, '/interests');
    await expect(page.getByText('No interests received yet')).toBeVisible();
    await openPortalPath(page, portals.public, '/privacy');
    await page.getByRole('tab', { name: exactText('Blocked') }).click();
    await expect(page.getByText("You haven't blocked anyone")).toBeVisible();
  });

  test('server errors show a message and a Retry that recovers', async ({ page }) => {
    await signInOnPortal(page, portals.public, fresh.phone);
    let failing = true;
    await page.route('**/api/privacy-safety/preferences', (route) => (failing ? route.fulfill({ status: 500, contentType: 'application/problem+json', body: JSON.stringify({ title: 'Server error', status: 500 }) }) : route.fallback()));
    await page.route('**/api/profiles/me/photo-requests*', (route) => (failing ? route.fulfill({ status: 500, contentType: 'application/problem+json', body: JSON.stringify({ title: 'Server error', status: 500 }) }) : route.fallback()));
    await openPortalPath(page, portals.public, '/privacy');
    await expect(page.getByText("We couldn't load this")).toBeVisible({ timeout: 60_000 });
    await saveShot(page, 'state-privacy-error');
    failing = false;
    await page.getByRole('button', { name: exactText('Retry') }).click();
    await expect(page.getByText('Who can find my profile').first()).toBeVisible();
    failing = true;
    await openPortalPath(page, portals.public, '/photo-requests');
    await expect(page.getByText('Photo requests could not load')).toBeVisible({ timeout: 60_000 });
    failing = false;
    await page.getByRole('button', { name: exactText('Retry') }).click();
    await expect(page.getByText('No photo requests')).toBeVisible();
  });

  test('QA-20261213-7 search result buttons say which profile they act on', async ({ page }) => {
    test.fail(true, 'QA-20261213-7: every search card has identical "Shortlist", "Send interest" and "View profile" button names');
    const searcher = await createQaPerson('Abhay', 'Male');
    await signInOnPortal(page, portals.public, searcher.phone);
    await openPortalPath(page, portals.public, '/search');
    await page.getByRole('button', { name: exactText('Search') }).click();
    await expect(page.getByRole('button', { name: exactText('View profile') }).first()).toBeVisible();
    expect(await listDuplicateButtonNames(page)).toEqual([]);
  });
});
