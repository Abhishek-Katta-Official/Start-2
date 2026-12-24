import { expect, test } from '@playwright/test';
import { demoBrokers } from '../data/demoPeople';
import { signInByPhone } from '../data/signInByPhone';
import { createQaPerson, type QaPerson } from '../data/qa/qaPeople';
import { rawApi } from '../data/qa/rawApi';
import { signOutLikeAPerson } from '../journey/signOutLikeAPerson';
import { captureBearerToken, exactText, openPortalPath, portals, saveShot, signInOnPortal } from '../support/qaPortal';

test.describe('Whole application: members are kept out of staff areas', () => {
  let member: QaPerson;
  let other: QaPerson;

  test.beforeAll(async () => {
    member = await createQaPerson('Pooja', 'Female');
    other = await createQaPerson('Ramesh', 'Male');
  });

  test('a member token gets 403 on staff routes', async () => {
    const routes: [string, string, unknown?][] = [
      ['GET', 'identity/users'],
      ['POST', 'identity/users', { phoneNumber: '9999999999' }],
      ['POST', 'search/staff/execute', { mode: 'Basic' }],
      ['GET', 'profiles/photos/review-queue'],
      ['GET', 'interests/admin/policies'],
      ['GET', 'privacy-safety/admin/moderation/queue'],
      ['GET', 'admin/history'],
      ['GET', `profiles/members/${other.userId}`],
      ['GET', `profiles/members/${other.userId}/photo-requests`],
      ['POST', `search/members/${other.userId}/execute`, { mode: 'Basic' }],
      ['POST', `interests/members/${other.userId}`, { receiverUserId: member.userId, message: 'x' }],
      ['GET', `privacy-safety/members/${other.userId}/consents`],
    ];
    const allowed: string[] = [];
    for (const [method, route, body] of routes) {
      const response = await rawApi(route, { method, token: await member.token(), body });
      if (response.status !== 403) allowed.push(`${method} ${route.replace(other.userId, '{other}')} -> ${response.status}`);
    }
    expect(allowed).toEqual([]);
  });

  test('UI: a member signing in to the Data Entry Portal never reaches staff screens', async ({ page }) => {
    await signInOnPortal(page, portals.dataEntry, member.phone).catch(() => undefined);
    await openPortalPath(page, portals.dataEntry, '/register');
    await expect(page.getByText('Register walk-in member')).toHaveCount(0);
    await openPortalPath(page, portals.dataEntry, '/members');
    await page.waitForTimeout(2_000);
    await expect(page.getByText('Staff sign in').first()).toBeVisible();
    await saveShot(page, 'access-member-in-data-entry');
  });

  test('UI: the Metadata Portal refuses a member at sign-in and shows a matchmaker "Platform admins only"', async ({ browser }) => {
    const memberContext = await browser.newContext();
    const memberPage = await memberContext.newPage();
    await signInOnPortal(memberPage, portals.metadata, member.phone).catch(() => undefined);
    await expect(memberPage.getByText('This portal is for bureau staff. Members should use the Public Portal.')).toBeVisible();
    await saveShot(memberPage, 'access-member-in-metadata');
    await memberContext.close();
    const staffContext = await browser.newContext();
    const staffPage = await staffContext.newPage();
    await signInOnPortal(staffPage, portals.metadata, demoBrokers[0].phoneNumber);
    await openPortalPath(staffPage, portals.metadata, '/users');
    await expect(staffPage.getByText('Platform admins only')).toBeVisible();
    await staffContext.close();
  });
});

test.describe('Whole application: sign-out applies at once', () => {
  test('API: the access token is refused right after logout', async () => {
    const person = await createQaPerson('Sanjana', 'Female');
    const session = await signInByPhone(person.phone);
    expect((await rawApi('members/me', { token: session.accessToken })).status).toBe(200);
    const logout = await rawApi('identity/logout', { method: 'POST', token: session.accessToken, body: {} });
    expect(logout.status).toBeLessThan(300);
    expect((await rawApi('members/me', { token: session.accessToken })).status).toBe(401);
  });

  test('UI: after Sign out the token captured from the portal gets 401 and a second tab is signed out', async ({ page, context }) => {
    const person = await createQaPerson('Tejas', 'Male');
    const readToken = captureBearerToken(page);
    await signInOnPortal(page, portals.public, person.phone);
    await openPortalPath(page, portals.public, '/interests');
    await expect.poll(() => readToken()).not.toBeNull();
    const token = readToken()!;
    expect((await rawApi('members/me', { token })).status).toBe(200);
    const second = await context.newPage();
    await openPortalPath(second, portals.public, '/privacy');
    await expect(second.getByText('Who can find my profile').first()).toBeVisible();
    await signOutLikeAPerson(page);
    await expect.poll(async () => (await rawApi('members/me', { token })).status).toBe(401);
    await second.reload();
    await expect(second.getByText('Who can find my profile')).toHaveCount(0);
    await saveShot(second, 'signout-second-tab');
    await expect(second.getByRole('button', { name: exactText('Save privacy settings') })).toHaveCount(0);
  });

  test('ID-27 the same person can sign in on several devices at the same moment', async () => {
    const person = await createQaPerson('Lavanya', 'Female');
    const sessions = await Promise.all(Array.from({ length: 6 }, () => signInByPhone(person.phone)));
    const statuses = await Promise.all(sessions.map(async (session) => (await rawApi('members/me', { token: session.accessToken })).status));
    expect(new Set(sessions.map((session) => session.accessToken)).size).toBe(6);
    expect(statuses).toEqual([200, 200, 200, 200, 200, 200]);
  });

  test('ID-27 one code opens one session, even when it is sent twice at the same moment', async () => {
    const person = await createQaPerson('Harini', 'Female');
    const challenge = (await rawApi('identity/otp/request', { method: 'POST', body: { phoneNumber: person.phone } })).body;
    const verify = () => rawApi('identity/otp/verify', { method: 'POST', body: { challengeId: challenge.challengeId, code: challenge.developmentCode } });
    const answers = await Promise.all([verify(), verify(), verify()]);
    expect(answers.map((answer) => answer.status).sort()).toEqual([200, 400, 400]);
    expect(answers.filter((answer) => answer.status === 400).map((answer) => answer.body.code)).toEqual(['identity.otp_expired', 'identity.otp_expired']);
  });
});
