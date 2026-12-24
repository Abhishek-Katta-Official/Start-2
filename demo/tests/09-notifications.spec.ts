import { expect, test, type Page } from '@playwright/test';
import { sendInterest } from '../data/qa/qaInterests';
import { clearNotifications, countUnread, listByType, listNotifications } from '../data/qa/qaNotifications';
import { createQaPerson, type QaPerson } from '../data/qa/qaPeople';
import { okApi, rawApi } from '../data/qa/rawApi';
import { runSql } from '../data/qa/runSql';
import { dropdown, exactText, expectNoHorizontalOverflow, listUnnamedControls, openPortalPath, pick, portals, saveShot, signInOnPortal } from '../support/qaPortal';

const bell = (page: Page, unread?: number) => page.getByRole('button', { name: unread ? `Notifications, ${unread} unread` : /^Notifications/ }).first();

async function openQuietly(page: Page, person: QaPerson, route: string) {
  await expect.poll(async () => (await listByType(person, 'profile.published')).length).toBe(1);
  await clearNotifications(person);
  const socket = page.waitForEvent('websocket', { predicate: (candidate) => candidate.url().includes('/hubs/realtime') });
  await signInOnPortal(page, portals.public, person.phone);
  await socket;
  await openPortalPath(page, portals.public, route);
  await page.waitForTimeout(1_500);
}

test.describe('NTF-01, NTF-07, NTF-18 the bell and the notification centre', () => {
  let bride: QaPerson;
  let first: QaPerson;
  let second: QaPerson;

  test.beforeAll(async () => {
    [bride, first, second] = [await createQaPerson('Anjali', 'Female'), await createQaPerson('Bharat', 'Male'), await createQaPerson('Chetan', 'Male')];
  });

  test('NTF-17 one approval gives exactly one "Your profile is live"', async () => {
    await expect.poll(async () => (await listByType(bride, 'profile.published')).length).toBe(1);
    expect(Number(runSql(`SELECT ISNULL(SUM(DuplicateCount), 0) FROM notification.NotificationInboxEntries WHERE RecipientUserId = '${bride.userId}'`)), 'events delivered more than once').toBe(0);
  });

  test('the bell rises within 2 seconds, groups two interests, and opening the item lands on Interests', async ({ page }) => {
    await openQuietly(page, bride, '/matches');
    await sendInterest(first, bride);
    await expect(bell(page, 1)).toBeVisible({ timeout: 2_000 });
    await sendInterest(second, bride);
    await expect.poll(async () => (await listByType(bride, 'interest.received')).map((item) => item.groupCount)).toEqual([2]);
    await bell(page).click();
    await expect(page.getByText('You have 2 new interests')).toBeVisible();
    await expect(page.getByText('2 alerts')).toBeVisible();
    await saveShot(page, 'ntf07-centre-grouped');
    expect(await listUnnamedControls(page)).toEqual([]);
    await page.getByText('You have 2 new interests').click();
    await expect(page).toHaveURL(/\/interests/);
    await expect.poll(() => countUnread(bride)).toBe(0);
    await expect(page.getByRole('button', { name: 'Notifications', exact: true }).first()).toBeVisible();
  });

  test('INT-44 a new interest appears on the open Interests page without a reload', async ({ page }) => {
    const third = await createQaPerson('Dinesh', 'Male');
    await openQuietly(page, bride, '/interests');
    const loads: string[] = [];
    page.on('framenavigated', (frame) => loads.push(frame.url()));
    await sendInterest(third, bride);
    await expect(page.getByRole('button', { name: new RegExp(`^Accept: ${third.firstName}`) })).toBeVisible({ timeout: 5_000 });
    expect(loads).toEqual([]);
  });

  test('mark all read, filter by category and dismiss', async ({ page }) => {
    await signInOnPortal(page, portals.public, first.phone);
    await openPortalPath(page, portals.public, '/notifications');
    await expect(page.getByText(/\d+ unread/).first()).toBeVisible();
    await page.getByRole('button', { name: exactText('Mark all read') }).click();
    await expect(page.getByText('Nothing unread')).toBeVisible();
    const before = (await listNotifications(first)).length;
    await page.getByRole('button', { name: /^More/ }).first().click();
    await page.getByRole('menuitem', { name: /Dismiss|Remove/i }).click();
    await expect.poll(async () => (await listNotifications(first)).length).toBe(before - 1);
    await pick(page, 'Category', 'Offers and news');
    await expect(page.getByText(/all caught up|No .* notifications|Nothing/i).first()).toBeVisible();
  });

  test('NTF-016 only the recipient can read, mark or dismiss a notification', async () => {
    const [item] = await listNotifications(bride);
    for (const [method, route] of [['GET', ''], ['POST', '/read'], ['POST', '/dismiss']]) {
      expect((await rawApi(`notifications/${item.id}${route}`, { method, token: await second.token(), body: method === 'POST' ? {} : undefined })).status, `${method} ${route}`).toBe(404);
    }
    expect((await rawApi('notifications/mine')).status).toBe(401);
    expect((await rawApi('notifications/statistics', { token: await second.token() })).status).toBe(403);
  });

  test('with the live connection blocked the bell still updates within 60 seconds', async ({ page }) => {
    test.setTimeout(120_000);
    const quiet = await createQaPerson('Esha', 'Female');
    await expect.poll(async () => (await listByType(quiet, 'profile.published')).length).toBe(1);
    await clearNotifications(quiet);
    await page.routeWebSocket(/hubs\/realtime/, (socket) => socket.close());
    await signInOnPortal(page, portals.public, quiet.phone);
    await openPortalPath(page, portals.public, '/matches');
    await expect(page.getByRole('button', { name: 'Notifications', exact: true }).first()).toBeVisible();
    await sendInterest(first, quiet);
    await expect(bell(page, 1)).toBeVisible({ timeout: 65_000 });
  });

  test('the bell badge and the list fit a phone', async ({ browser }) => {
    const context = await browser.newContext({ viewport: { width: 390, height: 844 } });
    const page = await context.newPage();
    await signInOnPortal(page, portals.public, bride.phone);
    await openPortalPath(page, portals.public, '/notifications');
    await expect(page.getByText('Your profile is live').first()).toBeVisible();
    await expectNoHorizontalOverflow(page);
    await saveShot(page, 'ntf07-centre-phone');
    await context.close();
  });
});

test.describe('NTF-03 and NTF-10 notification settings', () => {
  let member: QaPerson;

  test.beforeAll(async () => {
    member = await createQaPerson('Farida', 'Female');
  });

  test('a switched-off channel and quiet hours survive a reload; Security is always on', async ({ page }) => {
    await signInOnPortal(page, portals.public, member.phone);
    await openPortalPath(page, portals.public, '/notifications/preferences');
    const security = page.getByRole('switch', { name: /always on for your safety/ }).first();
    await expect(security).toHaveAttribute('aria-checked', 'true');
    await expect(security).toHaveAttribute('aria-disabled', 'true');
    const stored = await okApi('notifications/preferences', { token: await member.token() });
    const quietSwitch = page.getByRole('switch', { name: 'Quiet hours' });
    await expect(quietSwitch).toHaveAttribute('aria-checked', String(stored.quietHours.isEnabled));
    const choice = page.getByRole('switch', { name: / on (In the app|In-app|App)/i }).and(page.locator(':not([aria-disabled="true"])')).first();
    const name = (await choice.getAttribute('aria-label')) ?? '';
    const wasOn = await choice.getAttribute('aria-checked');
    await choice.click();
    await pick(page, 'Quiet hours start', '21:00');
    await pick(page, 'Quiet hours end', '06:00');
    await page.getByRole('button', { name: exactText('Save settings') }).click();
    await expect(page.getByText('Notification settings saved')).toBeVisible();
    await saveShot(page, 'ntf03-settings');
    await page.reload();
    await expect(page.getByRole('switch', { name, exact: true })).toHaveAttribute('aria-checked', String(wasOn !== 'true'));
    await expect(dropdown(page, 'Quiet hours start')).toContainText('21:00');
    await expect(dropdown(page, 'Quiet hours end')).toContainText('06:00');
  });

  test('Security cannot be switched off and a stale save is refused', async () => {
    const token = await member.token();
    const stored = await okApi('notifications/preferences', { token });
    const off = await rawApi('notifications/preferences', { method: 'PUT', token, body: { expectedVersion: stored.version, preferences: [{ category: 'Security', channel: 'InApp', isEnabled: false }] } });
    expect(off.status).toBe(400);
    const stale = await rawApi('notifications/preferences', { method: 'PUT', token, body: { expectedVersion: stored.version - 1, preferences: [] } });
    expect(stale.status).toBe(409);
  });
});
