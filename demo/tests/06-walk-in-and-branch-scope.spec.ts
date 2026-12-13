import { expect, test } from '@playwright/test';
import { demoBrokers } from '../data/demoPeople';
import { seedDemoData } from '../data/seedDemoData';
import { createQaPerson, staffToken } from '../data/qa/qaPeople';
import { qaRun } from '../data/qa/qaRun';
import { rawApi } from '../data/qa/rawApi';
import { countUserAccountsWithPhone } from '../data/qa/runSql';
import { exactText, openPortalPath, portals, saveShot, signInOnPortal } from '../support/qaPortal';

const matchmaker = demoBrokers[0];
const otherBranchStaff = demoBrokers[1];
const matchmakerToken = staffToken(matchmaker.phoneNumber);
const otherBranchToken = staffToken(otherBranchStaff.phoneNumber);

async function registerWalkIn(body: Record<string, unknown>) {
  return rawApi('identity/users', { method: 'POST', token: await matchmakerToken(), body });
}

test.describe('ID-24 walk-in registration refuses roles and placement', () => {
  let walkInUserId: string;

  test.beforeAll(async () => {
    await seedDemoData(() => undefined);
  });

  test('a staff role is refused and no account is created', async () => {
    for (const roleCode of ['MATCHMAKER', 'PLATFORM_ADMIN']) {
      const phone = qaRun.nextPhone();
      const response = await registerWalkIn({ phoneNumber: phone, roleCode });
      expect(response.status).toBe(400);
      expect(response.body.code).toBe('identity.walk_in_role_not_allowed');
      expect(countUserAccountsWithPhone(phone)).toBe(0);
    }
  });

  test('a client-sent tenant or branch is refused', async () => {
    for (const placement of [{ tenantId: matchmaker.tenantId }, { branchId: matchmaker.branchId }]) {
      const phone = qaRun.nextPhone();
      const response = await registerWalkIn({ phoneNumber: phone, ...placement });
      expect(response.status).toBe(400);
      expect(response.body.code).toBe('identity.walk_in_placement_not_allowed');
      expect(countUserAccountsWithPhone(phone)).toBe(0);
    }
  });

  test('an existing staff phone gets the neutral refusal; an existing member returns without sign-in data', async () => {
    const staff = await registerWalkIn({ phoneNumber: '9000000002' });
    expect(staff.status).toBe(400);
    expect(staff.body.code).toBe('identity.walk_in_unavailable');
    expect(JSON.stringify(staff.body)).not.toMatch(/Matchmaker|lastSignInOn/i);
    const member = await createQaPerson('Ojas', 'Male');
    const existing = await registerWalkIn({ phoneNumber: member.phone, roleCode: 'MEMBER' });
    expect(existing.status).toBe(200);
    expect(existing.body.isExisting).toBe(true);
    expect(existing.body.user.lastSignInOn ?? null).toBeNull();
  });

  test('UI: the Register walk-in screen sends only the phone number and opens the new member', async ({ page }) => {
    const phone = qaRun.nextPhone();
    const sent: Record<string, unknown>[] = [];
    page.on('request', (request) => {
      if (request.method() === 'POST' && request.url().endsWith('/api/identity/users')) sent.push(JSON.parse(request.postData() ?? '{}'));
    });
    await signInOnPortal(page, portals.dataEntry, matchmaker.phoneNumber);
    await openPortalPath(page, portals.dataEntry, '/register');
    await expect(page.getByText('Register walk-in member').first()).toBeVisible();
    await page.getByLabel('Phone', { exact: true }).fill(phone);
    await page.getByLabel('First name', { exact: true }).fill(`Walkin${qaRun.suffix}`);
    await page.getByLabel('Date of birth (YYYY-MM-DD)', { exact: true }).fill('1996-02-10');
    await page.getByRole('radio', { name: exactText('Female') }).first().click();
    await expect(page.getByRole('radio', { name: exactText('Hyderabad - Banjara Hills') })).toBeVisible();
    await expect(page.getByRole('radio', { name: exactText('Bengaluru - Jayanagar') })).toHaveCount(0);
    await saveShot(page, 'id24-walk-in-branch-choices');
    await page.getByRole('radio', { name: exactText('Hyderabad - Banjara Hills') }).click();
    await page.getByRole('radio', { name: exactText('Lakshmi P.') }).click();
    await page.getByRole('radio', { name: exactText('Yes') }).first().click();
    await page.getByRole('button', { name: exactText('Register and continue') }).click();
    await expect(page).toHaveURL(/\/members\/[0-9a-f-]{36}/, { timeout: 30_000 });
    walkInUserId = page.url().split('/members/')[1].split(/[?#]/)[0];
    await saveShot(page, 'id24-walk-in-registered');
    expect(sent).toHaveLength(1);
    expect(Object.keys(sent[0])).toEqual(['phoneNumber']);
    expect(countUserAccountsWithPhone(phone)).toBe(1);
  });

  test('staff of another branch cannot act on the walk-in member; the home branch can', async () => {
    test.skip(!walkInUserId, 'needs the walk-in member from the previous test');
    const own = await rawApi(`profiles/members/${walkInUserId}`, { token: await matchmakerToken() });
    expect(own.status).toBe(200);
    const routes: [string, string, unknown?][] = [
      ['GET', `profiles/members/${walkInUserId}`],
      ['GET', `preferences/members/${walkInUserId}`],
      ['POST', `search/members/${walkInUserId}/execute`, { mode: 'Basic' }],
      ['GET', `profiles/members/${walkInUserId}/photo-requests`],
      ['PUT', `profiles/members/${walkInUserId}/basic`, { firstName: 'Changed' }],
    ];
    const results: string[] = [];
    for (const [method, route, body] of routes) {
      const response = await rawApi(route, { method, token: await otherBranchToken(), body });
      results.push(`${method} ${route.replace(walkInUserId, '{id}')} -> ${response.status}`);
    }
    expect(results.filter((line) => !/-> 40[34]$/.test(line))).toEqual([]);
  });
});
