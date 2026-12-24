import { expect, test } from '@playwright/test';
import { answerMove, askToMove, createQaStaff } from '../data/qa/qaBranches';
import { chooseLakshmi, givePermission, kiran, lakshmi, propose, readService, sendFor, withdrawPermission } from '../data/qa/qaMatchmaker';
import { adminToken, createQaPerson, type QaPerson } from '../data/qa/qaPeople';
import { findReceived, sendInterest } from '../data/qa/qaInterests';
import { okApi, rawApi } from '../data/qa/rawApi';
import { demoSettings } from '../support/demoSettings';
import { exactText, expectNoHorizontalOverflow, listUnnamedControls, openPortalPath, portals, saveShot, signInOnPortal } from '../support/qaPortal';

test.describe('MM a matchmaker who works with permission', () => {
  let bride: QaPerson;
  let groom: QaPerson;
  let second: QaPerson;
  let third: QaPerson;
  let fourth: QaPerson;

  test.beforeAll(async () => {
    bride = await createQaPerson('Meera', 'Female');
    [groom, second, third, fourth] = [await createQaPerson('Naveen', 'Male'), await createQaPerson('Omkar', 'Male'), await createQaPerson('Pranav', 'Male'), await createQaPerson('Rohan', 'Male')];
  });

  test('UI: without a matchmaker the page says so', async ({ page }) => {
    await signInOnPortal(page, portals.public, bride.phone);
    await openPortalPath(page, portals.public, '/matchmaker');
    await expect(page.getByText('You do not have a matchmaker yet')).toBeVisible();
  });

  test('an assignment alone allows nothing, for any staff account', async () => {
    expect((await chooseLakshmi(bride)).status).toBe(200);
    for (const token of [await lakshmi.token(), await kiran.token(), await adminToken()]) expect((await sendFor(bride, groom, token)).status).toBe(403);
    expect((await sendFor(bride, groom, await lakshmi.token())).body.code).toBe('matchmaker.permission_missing');
    expect((await rawApi(`shortlists/members/${bride.userId}`, { token: await lakshmi.token() })).status).toBe(403);
  });

  test('UI: the member gives permission for one action', async ({ page }) => {
    await signInOnPortal(page, portals.public, bride.phone);
    await openPortalPath(page, portals.public, '/matchmaker');
    await expect(page.getByText(lakshmi.name).first()).toBeVisible();
    await expect(page.getByText('You have not given permission')).toBeVisible();
    await saveShot(page, 'mm-member-no-permission');
    await page.getByRole('switch').first().click();
    await page.getByRole('button', { name: exactText('Save') }).click();
    await expect(page.getByText(/Allowed until/).first()).toBeVisible();
    await saveShot(page, 'mm-member-permission');
    expect((await readService(bride)).permission.actions).toHaveLength(1);
  });

  test('only the allowed action works, and only for the assigned matchmaker', async () => {
    await givePermission(bride, ['interest.send']);
    expect((await sendFor(bride, groom, await kiran.token())).status).toBe(403);
    expect((await sendFor(bride, groom, await adminToken())).status).toBe(403);
    const sent = await sendFor(bride, groom, await lakshmi.token());
    expect(sent.status, JSON.stringify(sent.body).slice(0, 200)).toBe(200);
    expect((await rawApi(`shortlists/members/${bride.userId}`, { token: await lakshmi.token() })).status).toBe(403);
    await expect.poll(async () => (await readService(bride)).activity.some((item: { targetUserId: string | null }) => item.targetUserId === groom.userId), { timeout: 20_000 }).toBe(true);
  });

  test('UI: the matchmaker proposes a match and the member answers', async ({ page, browser }) => {
    await signInOnPortal(page, portals.dataEntry, lakshmi.phone);
    await openPortalPath(page, portals.dataEntry, '/desk');
    await expect(page.getByText(bride.displayName).first()).toBeVisible();
    await saveShot(page, 'mm-desk');
    expect((await propose(bride, second)).status).toBe(200);
    await openPortalPath(page, portals.dataEntry, `/desk/${bride.userId}`);
    await expect(page.getByText('Same city, and both families speak Telugu.').first()).toBeVisible();
    await saveShot(page, 'mm-desk-member');
    const member = await (await browser.newContext()).newPage();
    await signInOnPortal(member, portals.public, bride.phone);
    await openPortalPath(member, portals.public, '/matchmaker');
    await expect(member.getByText(new RegExp(second.firstName)).first()).toBeVisible();
    await saveShot(member, 'mm-member-proposal');
    await member.getByRole('button', { name: /^\s*Interested/ }).first().click();
    await expect(member.getByText('No interest has been sent yet')).toBeVisible();
    await saveShot(member, 'mm-member-interested');
    await page.reload();
    await expect(page.getByText(/Interested/).first()).toBeVisible();
    await member.context().close();
  });

  test('a proposal never reaches the candidate', async () => {
    const token = await second.token();
    const inbox = await okApi('interests', { token });
    expect(inbox.received).toHaveLength(0);
    const notices = await okApi('notifications/mine', { token });
    expect(JSON.stringify(notices)).not.toMatch(/matchmaker/i);
  });

  test('proposal rules: no duplicate, not oneself, no second answer', async () => {
    const first = await propose(bride, third);
    expect(first.status).toBe(200);
    expect((await propose(bride, third)).body.code).toBe('matchmaker.proposal_open');
    expect((await propose(bride, bride)).body.code).toBe('matchmaker.candidate_unavailable');
    const proposal = first.body.proposals.find((item: { candidateUserId: string }) => item.candidateUserId === third.userId);
    const answer = (body: object) => bride.token().then((token) => rawApi(`matchmakers/my-service/proposals/${proposal.id}/answer`, { method: 'POST', token, body }));
    expect((await answer({ isInterested: false, reasonCode: 'location', note: 'Too far from my parents' })).status).toBe(200);
    expect((await answer({ isInterested: true })).body.code).toBe('matchmaker.proposal_closed');
  });

  test('permission to send does not answer an interest that is waiting', async () => {
    await givePermission(bride, ['interest.send']);
    await sendInterest(second, bride);
    const refused = await sendFor(bride, second, await lakshmi.token());
    expect([refused.status, refused.body.code]).toEqual([403, 'matchmaker.permission_missing']);
    expect((await findReceived(bride, second))?.status).toBe('Pending');
    await givePermission(bride, ['interest.send', 'interest.answer']);
    expect((await sendFor(bride, second, await lakshmi.token())).status).toBe(200);
  });

  test('staff cannot give themselves or anyone else a voice in the member\'s name', async () => {
    const member = await okApi('members/me', { token: await bride.token() });
    const grant = async (identityUserId: string, accessScope: string) =>
      (await rawApi(`members/${member.id}/access-grants`, { method: 'POST', token: await lakshmi.token(), body: { identityUserId, accessScope, expiresOn: null, reason: 'QA' } })).body.code;
    const lakshmiUserId = (await okApi('matchmakers/me', { token: await lakshmi.token() })).userId;
    expect(await grant(third.userId, 'Communication')).toBe('member.only_member_can_give');
    expect(await grant(third.userId, 'FullManagement')).toBe('member.only_member_can_give');
    expect(await grant(lakshmiUserId, 'Profile')).toBe('member.staff_recipient');
    expect((await rawApi(`chat/conversations?memberUserId=${bride.userId}`, { token: await lakshmi.token() })).status).toBe(403);
  });

  test('staff cannot decide photo requests for a member', async () => {
    const asked = await rawApi(`profiles/members/${bride.userId}/photo-requests/${bride.userId}/approve`, { method: 'POST', token: await lakshmi.token() });
    expect([asked.status, asked.body.code]).toEqual([403, 'profile.forbidden']);
  });

  test('withdrawing stops the matchmaker at once, and staff cannot record it back', async () => {
    expect((await withdrawPermission(bride)).status).toBe(200);
    expect((await sendFor(bride, second, await lakshmi.token())).body.code).toBe('matchmaker.permission_missing');
    const recorded = await rawApi(`matchmakers/desk/members/${bride.userId}/permission`, { method: 'POST', token: await lakshmi.token(), body: { actions: ['interest.send'], days: 90, method: 'Phone', note: 'Said yes on the phone' } });
    expect(recorded.status).toBe(409);
    expect(recorded.body.code).toBe('matchmaker.permission_withdrawn');
  });

  test('staff cannot use the member side, other people cannot read the service', async () => {
    for (const token of [await lakshmi.token(), await kiran.token(), await adminToken(), await groom.token()]) expect((await rawApi(`matchmakers/members/${bride.userId}/service`, { token })).status).toBe(403);
    expect((await rawApi(`matchmakers/desk/members/${bride.userId}`, { token: await kiran.token() })).status).toBeGreaterThanOrEqual(403);
    expect((await rawApi(`members/assigned?matchmakerId=${lakshmi.id}`, { token: await kiran.token() })).status).toBe(403);
    const listing = await okApi<Record<string, unknown>[]>('matchmakers', { token: await groom.token() });
    expect(listing.some((item) => 'userId' in item || 'tenantId' in item)).toBe(false);
    expect((await rawApi('matchmakers/records', { token: await groom.token() })).status).toBe(403);
  });

  test('UI: the matchmaker records a permission given by phone and the member sees who did', async ({ page }) => {
    await chooseLakshmi(groom);
    await signInOnPortal(page, portals.dataEntry, lakshmi.phone);
    await openPortalPath(page, portals.dataEntry, `/desk/${groom.userId}`);
    await expect(page.getByText('Record only what the member told you')).toBeVisible();
    await page.getByRole('switch').first().click();
    await page.getByLabel('Note', { exact: true }).fill('Agreed on the phone with his father present');
    await page.getByRole('button', { name: exactText('Record permission') }).click();
    await expect(page.getByText(/Allowed until/).first()).toBeVisible();
    await saveShot(page, 'mm-desk-recorded');
    const service = await readService(groom);
    expect(service.permission).toMatchObject({ method: expect.stringMatching(/Phone|InPerson/), recordedByName: lakshmi.name });
    await expect.poll(async () => JSON.stringify(await okApi('notifications/mine', { token: await groom.token() })), { timeout: 20_000 }).toMatch(/permission_recorded/);
  });

  test('UI: a supervisor sees the change request and the workload', async ({ page }) => {
    const asked = await rawApi('matchmakers/my-service/change-request', { method: 'POST', token: await groom.token(), body: { reason: 'We would like someone who speaks Marathi' } });
    expect(asked.status).toBe(200);
    await signInOnPortal(page, portals.dataEntry, demoSettings.platformAdminPhone);
    await openPortalPath(page, portals.dataEntry, `/desk/${groom.userId}`);
    await expect(page.getByText('We would like someone who speaks Marathi').first()).toBeVisible();
    await openPortalPath(page, portals.dataEntry, '/desk/workload');
    await expect(page.getByText(lakshmi.name).first()).toBeVisible();
    await saveShot(page, 'mm-workload');
  });

  test('moving a member to another branch ends the matchmaker and the permission', async () => {
    await chooseLakshmi(third);
    await givePermission(third, ['interest.send', 'shortlist.manage']);
    const supervisor = await createQaStaff('Vikram', 'BRANCH_ADMIN', kiran.branchId);
    const asked = await askToMove(third, kiran.branchId, await adminToken());
    expect(asked.status, JSON.stringify(asked.body).slice(0, 200)).toBe(200);
    const moved = await answerMove(asked.body.id, 'accept', await supervisor.token());
    expect(moved.status, JSON.stringify(moved.body).slice(0, 200)).toBe(200);
    await expect.poll(async () => (await readService(third)).assignment, { timeout: 20_000 }).toBeNull();
    expect((await rawApi(`shortlists/members/${third.userId}`, { token: await lakshmi.token() })).status).toBe(403);
  });

  test('a full matchmaker takes nobody else', async () => {
    const token = await adminToken();
    const setLimit = (capacityLimit: number) => rawApi(`matchmakers/desk/workload/${lakshmi.id}`, { method: 'PUT', token, body: { capacityLimit } });
    const { activeCount, capacityLimit } = (await okApi<{ matchmakerId: string; activeCount: number; capacityLimit: number }[]>('matchmakers/desk/workload', { token })).find((row) => row.matchmakerId === lakshmi.id)!;
    expect((await setLimit(activeCount + 1)).status).toBe(200);
    try {
      const choices = await Promise.all([chooseLakshmi(second), chooseLakshmi(fourth)]);
      expect(choices.map((choice) => choice.status).sort()).toEqual([200, 409]);
      const refused = choices[0].status === 409 ? second : fourth;
      expect((await okApi('members/me', { token: await refused.token() })).matchmakerId).toBeNull();
    } finally {
      await setLimit(capacityLimit);
    }
  });

  for (const route of ['/matchmaker']) {
    test(`UI: ${route} fits a phone and names every control`, async ({ page }) => {
      await page.setViewportSize({ width: 375, height: 800 });
      await signInOnPortal(page, portals.public, bride.phone);
      await openPortalPath(page, portals.public, route);
      await expect(page.getByText(lakshmi.name).first()).toBeVisible();
      await expectNoHorizontalOverflow(page);
      expect(await listUnnamedControls(page)).toEqual([]);
      await saveShot(page, 'mm-phone');
    });
  }
});
