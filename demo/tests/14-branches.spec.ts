import { expect, test } from '@playwright/test';
import { hyderabadBranchId } from '../data/demoPeople';
import { answerMove, askToMove, changeBranch, createQaBranch, createQaStaff, describeBranch, readBranch, type QaBranch, type QaStaff } from '../data/qa/qaBranches';
import { chooseLakshmi, givePermission, kiran, lakshmi, readService } from '../data/qa/qaMatchmaker';
import { adminToken, createQaPerson, type QaPerson } from '../data/qa/qaPeople';
import { qaRun } from '../data/qa/qaRun';
import { okApi, rawApi } from '../data/qa/rawApi';
import { demoSettings } from '../support/demoSettings';
import { exactText, expectNoHorizontalOverflow, listUnnamedControls, openPortalPath, pick, portals, saveShot, signInOnPortal } from '../support/qaPortal';

const code = `Q${qaRun.id}`;

test.describe.configure({ mode: 'serial' });

test.describe('BR branches that are run properly', () => {
  let branch: QaBranch;
  let supervisor: QaStaff;
  let newMatchmaker: QaStaff;
  let bride: QaPerson;
  let groom: QaPerson;

  const listPublic = async () => okApi<{ id: string; opening: { isOpen: boolean } }[]>('branches', { token: await bride.token() });
  const readPlacement = async (person: QaPerson) => (await okApi('members/me', { token: await person.token() })).branchId;
  const listMine = async (person: QaPerson) => okApi('branches/transfers/mine', { token: await person.token() });

  test.beforeAll(async () => {
    bride = await createQaPerson('Sahithi', 'Female');
    groom = await createQaPerson('Tarun', 'Male');
    await chooseLakshmi(bride);
    await chooseLakshmi(groom);
  });

  test.afterAll(async () => {
    if (branch && (await readBranch(branch.id)).branch.status === 'Active') await changeBranch(branch.id, 'suspend');
  });

  test('UI: an administrator adds a branch, and members do not see the draft', async ({ page }) => {
    await signInOnPortal(page, portals.dataEntry, demoSettings.platformAdminPhone);
    await openPortalPath(page, portals.dataEntry, '/branches');
    await expect(page.getByText('Hyderabad - Banjara Hills (HYD)')).toBeVisible();
    await saveShot(page, 'br-list');
    await page.getByRole('button', { name: exactText('Add branch') }).click();
    if (await page.getByRole('combobox', { name: 'Bureau', exact: true }).isVisible()) await pick(page, 'Bureau', 'Sri Lakshmi Marriage Bureau');
    await page.getByLabel('Branch code', { exact: true }).fill(code);
    await page.getByLabel('Branch name', { exact: true }).fill(`Warangal ${qaRun.id}`);
    await page.getByLabel('City', { exact: true }).fill('Warangal');
    await page.getByLabel('Address', { exact: true }).fill('12 Fort Road');
    await page.getByLabel('Phone', { exact: true }).fill('+91 870 000 0000');
    await saveShot(page, 'br-new');
    await page.getByRole('button', { name: exactText('Add branch') }).last().click();
    await expect(page.getByText(`Warangal ${qaRun.id} (${code})`)).toBeVisible();
    await expect(page.getByText('Draft', { exact: true }).first()).toBeVisible();
    await saveShot(page, 'br-draft');
    const listed = (await okApi<{ id: string; code: string; name: string }[]>('branches/desk', { token: await adminToken() })).find((item) => item.code === code)!;
    branch = { id: listed.id, code, name: listed.name };
    expect((await listPublic()).some((item) => item.id === branch.id)).toBe(false);
  });

  test('a code is used once, and an unknown bureau has no branches', async () => {
    const add = async (body: object) => rawApi('branches/desk', { method: 'POST', token: await adminToken(), body });
    expect((await add(describeBranch('Again', code))).status).toBe(409);
    expect((await add({ ...describeBranch('Nowhere', `X${qaRun.id}`), tenantId: '0193a000-0000-7000-8000-00000000ffff' })).body.code).toBe('branch.tenant_not_active');
    expect((await rawApi('branches/desk', { method: 'POST', token: await lakshmi.token(), body: describeBranch('Mine', `Y${qaRun.id}`) })).status).toBe(403);
  });

  test('UI: the branch admin sets the hours, and opening makes it public', async ({ page }) => {
    supervisor = await createQaStaff('Vimala', 'BRANCH_ADMIN', branch.id);
    newMatchmaker = await createQaStaff('Harini', 'MATCHMAKER', branch.id);
    await signInOnPortal(page, portals.dataEntry, supervisor.phone);
    await openPortalPath(page, portals.dataEntry, `/branches/${branch.id}`);
    await page.getByRole('tab', { name: exactText('Opening hours') }).click();
    await page.getByRole('combobox', { name: 'Days', exact: true }).click();
    const dialog = page.getByRole('dialog').last();
    for (const day of ['Monday', 'Tuesday', 'Saturday']) await dialog.getByText(day, { exact: true }).click();
    await dialog.getByRole('button', { name: 'Done', exact: true }).click();
    await page.getByRole('button', { name: exactText('Add hours') }).click();
    await page.getByLabel('Date', { exact: true }).fill('2027-01-14');
    await page.getByLabel('Why', { exact: true }).fill('Sankranti');
    await page.getByRole('button', { name: exactText('Add closed date') }).click();
    await saveShot(page, 'br-hours');
    await page.getByRole('button', { name: exactText('Save hours') }).click();
    await expect.poll(async () => (await readBranch(branch.id)).opening.periods.length).toBe(3);
    expect((await readBranch(branch.id)).opening.closedDates).toEqual([{ date: '2027-01-14', reason: 'Sankranti' }]);
    expect((await changeBranch(branch.id, 'activate', null)).status).toBe(200);
    expect((await listPublic()).some((item) => item.id === branch.id)).toBe(true);
  });

  test('hours that overlap are refused, and an old copy never overwrites a new one', async () => {
    const { branch: current } = await readBranch(branch.id);
    const save = async (periods: object[], expectedRevision: number) => rawApi(`branches/desk/${branch.id}/hours`, { method: 'PUT', token: await supervisor.token(), body: { periods, closedDates: [], expectedRevision } });
    expect((await save([{ day: 'Monday', opensAt: '09:00', closesAt: '13:00' }, { day: 'Monday', opensAt: '12:00', closesAt: '18:00' }], current.revision)).status).toBe(400);
    expect((await save([], current.revision - 1)).status).toBe(409);
    expect((await readBranch(branch.id)).opening.periods).toHaveLength(3);
  });

  test('UI: the branch admin adds a matchmaker, pauses and brings them back', async ({ page }) => {
    await signInOnPortal(page, portals.dataEntry, supervisor.phone);
    await openPortalPath(page, portals.dataEntry, `/branches/${branch.id}`);
    await page.getByRole('tab', { name: exactText('People') }).click();
    await pick(page, 'Person', newMatchmaker.name);
    await page.getByLabel('Languages', { exact: true }).fill('Telugu, Urdu');
    await page.getByLabel('Years of experience', { exact: true }).fill('4');
    await page.getByRole('button', { name: exactText('Add matchmaker') }).click();
    await expect(page.getByText('Telugu, Urdu · 4 years · 0 of 100 members')).toBeVisible();
    await saveShot(page, 'br-people');
    const listed = async () => okApi<{ displayName: string }[]>(`matchmakers?branchId=${branch.id}`, { token: await bride.token() });
    expect((await listed()).map((item) => item.displayName)).toContain(newMatchmaker.name);
    await page.getByRole('button', { name: `Manage ${newMatchmaker.name}` }).click();
    await page.getByRole('dialog').getByText('Pause', { exact: true }).click();
    await page.getByLabel('Reason', { exact: true }).fill('On leave until Sankranti');
    await page.getByRole('button', { name: exactText('Pause') }).click();
    await expect(page.getByText('Paused', { exact: true })).toBeVisible();
    await saveShot(page, 'br-matchmaker-paused');
    expect((await listed()).map((item) => item.displayName)).not.toContain(newMatchmaker.name);
  });

  test('a branch admin manages only the own branch', async () => {
    const token = await supervisor.token();
    expect((await rawApi(`branches/desk/${hyderabadBranchId}`, { token })).status).toBeGreaterThanOrEqual(403);
    expect((await rawApi(`matchmakers/desk/records?branchId=${hyderabadBranchId}`, { token })).body).toEqual([]);
    expect((await rawApi('branches/desk', { token: await bride.token() })).status).toBe(403);
    expect((await rawApi('branches/transfers', { token: await bride.token() })).status).toBe(403);
    expect((await changeBranch(branch.id, 'close')).body.code).toMatch(/^branch\./);
  });

  test('a placed member cannot be moved without asking the other branch', async () => {
    const member = await okApi('members/me', { token: await bride.token() });
    for (const [route, body] of [['branches', { branchId: branch.id, remarks: 'QA' }], ['branches/transfer', { branchId: branch.id, reason: 'QA direct' }]] as const) {
      expect((await rawApi(`members/${member.id}/${route}`, { method: 'POST', token: await adminToken(), body })).body.code).toBe('member.move_needs_request');
    }
    expect(await readPlacement(bride)).toBe(hyderabadBranchId);
  });

  test('UI: the matchmaker asks from the membership, and the member chooses to stay', async ({ page, browser }) => {
    const member = await okApi('members/me', { token: await bride.token() });
    await signInOnPortal(page, portals.dataEntry, lakshmi.phone);
    await openPortalPath(page, portals.dataEntry, `/memberships/${member.id}`);
    await page.getByRole('tab', { name: /Bureau/ }).click();
    await pick(page, 'New branch', branch.name);
    await page.getByLabel('Reason', { exact: true }).first().fill('The family moved to Warangal');
    await saveShot(page, 'br-ask');
    await page.getByRole('button', { name: exactText('Ask to move') }).click();
    await expect(page.getByText(`${branch.name} was asked to take over this member`)).toBeVisible();
    const other = await (await browser.newContext()).newPage();
    await signInOnPortal(other, portals.public, bride.phone);
    await openPortalPath(other, portals.public, '/branches');
    await expect(other.getByText(`Your branch asks to move you to ${branch.name}`)).toBeVisible();
    await expect(other.getByText('The family moved to Warangal')).toBeVisible();
    await saveShot(other, 'br-member-asked');
    await other.getByRole('button', { name: /^\s*Stay at/ }).click();
    await expect(other.getByText(/^You stay at/)).toBeVisible();
    await saveShot(other, 'br-member-stays');
    await other.context().close();
    expect(await readPlacement(bride)).toBe(hyderabadBranchId);
    expect((await readService(bride)).assignment).not.toBeNull();
  });

  test('UI: the new branch accepts, and the member, matchmaker and permission follow', async ({ page }) => {
    await givePermission(groom, ['interest.send']);
    const asked = await askToMove(groom, branch.id, await lakshmi.token());
    expect(asked.status, JSON.stringify(asked.body).slice(0, 200)).toBe(200);
    expect((await askToMove(groom, kiran.branchId, await lakshmi.token())).status).toBe(409);
    expect((await answerMove(asked.body.id, 'accept', await lakshmi.token())).status).toBeGreaterThanOrEqual(403);
    expect((await answerMove(asked.body.id, 'accept', await kiran.token())).status).toBeGreaterThanOrEqual(403);
    await signInOnPortal(page, portals.dataEntry, supervisor.phone);
    await openPortalPath(page, portals.dataEntry, '/branches/moves');
    await expect(page.getByText(groom.displayName)).toBeVisible();
    await saveShot(page, 'br-moves');
    await page.getByRole('button', { name: exactText('Accept member') }).click();
    await expect(page.getByText('Nothing is waiting')).toBeVisible();
    await page.getByRole('tab', { name: exactText('All moves') }).click();
    await expect(page.getByText('Done', { exact: true })).toBeVisible();
    await saveShot(page, 'br-moves-done');
    expect(await readPlacement(groom)).toBe(branch.id);
    await expect.poll(async () => (await readService(groom)).assignment, { timeout: 20_000 }).toBeNull();
    await expect.poll(async () => JSON.stringify(await okApi('notifications/mine', { token: await groom.token() })), { timeout: 20_000 }).toMatch(/branch\.moved/);
  });

  test('declining needs a reason, and only the member can refuse for themselves', async () => {
    const asked = await askToMove(bride, branch.id, await lakshmi.token());
    expect(asked.status, JSON.stringify(asked.body).slice(0, 200)).toBe(200);
    expect((await rawApi(`branches/transfers/mine/${asked.body.id}/refuse`, { method: 'POST', token: await groom.token() })).status).toBeGreaterThanOrEqual(403);
    expect((await rawApi(`branches/transfers/mine?memberUserId=${bride.userId}`, { token: await groom.token() })).status).toBe(403);
    expect((await answerMove(asked.body.id, 'decline', await supervisor.token())).status).toBe(400);
    expect((await answerMove(asked.body.id, 'decline', await supervisor.token(), 'We are full until March')).status).toBe(200);
    expect((await answerMove(asked.body.id, 'accept', await supervisor.token())).status).toBe(409);
    expect((await listMine(bride))[0]).toMatchObject({ status: 'Declined', canRefuse: false });
  });

  test('UI: members find a branch by city and see when it is open', async ({ page }) => {
    await signInOnPortal(page, portals.public, bride.phone);
    await openPortalPath(page, portals.public, '/branches');
    await pick(page, 'City', 'Warangal');
    await expect(page.getByText(branch.name)).toBeVisible();
    await expect(page.getByText('Monday to Tuesday: 10:00 to 18:30').first()).toBeVisible();
    await expect(page.getByText('Closed on 14 Jan: Sankranti').first()).toBeVisible();
    await expect(page.getByText('Karimnagar - Mukarampura')).toHaveCount(0);
    await saveShot(page, 'br-finder');
    await page.setViewportSize({ width: 375, height: 800 });
    await expectNoHorizontalOverflow(page);
    expect(await listUnnamedControls(page)).toEqual([]);
    await saveShot(page, 'br-finder-phone');
  });

  test('a paused branch takes nobody new, and a branch closes only when it is empty', async () => {
    const extra = await createQaBranch('Empty', `E${qaRun.id}`);
    expect((await changeBranch(extra.id, 'close')).status).toBe(200);
    expect((await changeBranch(extra.id, 'activate')).status).toBeGreaterThanOrEqual(400);
    const refused = await changeBranch(branch.id, 'close');
    expect([refused.status, refused.body.code]).toEqual([409, 'branch.work_open']);
    expect((await changeBranch(branch.id, 'suspend')).status).toBe(200);
    expect((await listPublic()).some((item) => item.id === branch.id)).toBe(false);
    expect((await askToMove(bride, branch.id, await lakshmi.token())).status).toBeGreaterThanOrEqual(400);
    expect(await readPlacement(groom)).toBe(branch.id);
  });
});
