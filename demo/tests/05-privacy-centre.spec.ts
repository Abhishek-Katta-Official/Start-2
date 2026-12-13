import { expect, test, type Page } from '@playwright/test';
import { createQaPerson, type QaPerson } from '../data/qa/qaPeople';
import { okApi, rawApi } from '../data/qa/rawApi';
import { exactText, openPortalPath, portals, readSelectedChips, saveShot, signInOnPortal } from '../support/qaPortal';

const visibilityGroup = (page: Page, label: string) => page.getByRole('radiogroup', { name: label });

async function chooseVisibility(page: Page, groupLabel: string, option: string) {
  await visibilityGroup(page, groupLabel).getByRole('radio', { name: exactText(option) }).click();
}

async function findInSearch(searcher: QaPerson, candidate: QaPerson) {
  const result = await okApi('search/me/execute', { method: 'POST', token: await searcher.token(), body: { mode: 'Basic', sort: 'RecentlyJoined', pageSize: 50, excludeContacted: false } });
  return (result.results as { candidateUserId: string }[]).some((item) => item.candidateUserId === candidate.userId);
}

test.describe('PS-15 privacy centre: visibility', () => {
  let owner: QaPerson;
  let searcher: QaPerson;

  test.beforeAll(async () => {
    owner = await createQaPerson('Priya', 'Female');
    searcher = await createQaPerson('Karan', 'Male');
  });

  test('Profile has a Privacy link and the screen shows the stored settings', async ({ page }) => {
    const stored = await okApi('privacy-safety/preferences', { token: await owner.token() });
    await signInOnPortal(page, portals.public, owner.phone);
    await openPortalPath(page, portals.public, '/profile');
    await page.getByRole('button', { name: exactText('Privacy') }).click();
    await expect(page).toHaveURL(/\/privacy$/);
    await expect(page.getByText('Privacy centre').first()).toBeVisible();
    expect(stored.profileDiscoverability).toBe('PublicToEligible');
    await expect(visibilityGroup(page, 'Who can find my profile').getByRole('radio').first()).toBeVisible();
    expect(await readSelectedChips(visibilityGroup(page, 'Who can find my profile'))).toEqual(['Everyone eligible']);
    expect(await readSelectedChips(visibilityGroup(page, 'Who can see when I was last seen'))).toEqual([stored.lastSeenVisibility]);
  });

  test('QA-20261213-5 the selected privacy option is announced to screen readers', async ({ page }) => {
    test.fail(true, 'QA-20261213-5: ChoiceChips set accessibilityState.checked, which react-native-web does not render, so no chip has aria-checked');
    await signInOnPortal(page, portals.public, owner.phone);
    await openPortalPath(page, portals.public, '/privacy');
    await expect(visibilityGroup(page, 'Who can find my profile').getByRole('radio').first()).toBeVisible();
    await saveShot(page, 'ps15-privacy-centre-laptop');
    await expect(visibilityGroup(page, 'Who can find my profile').getByRole('radio', { name: exactText('Everyone eligible') })).toHaveAttribute('aria-checked', 'true', { timeout: 3_000 });
  });

  test('Hidden removes the member from another member search', async ({ page }) => {
    expect(await findInSearch(searcher, owner), 'the owner is found before hiding').toBe(true);
    await signInOnPortal(page, portals.public, owner.phone);
    await openPortalPath(page, portals.public, '/privacy');
    await chooseVisibility(page, 'Who can find my profile', 'Hidden from search and matches');
    await expect(page.getByText('You have unsaved changes')).toBeVisible();
    await page.getByRole('button', { name: exactText('Save privacy settings') }).click();
    await expect(page.getByText('Privacy settings saved')).toBeVisible();
    expect((await okApi('privacy-safety/preferences', { token: await owner.token() })).profileDiscoverability).toBe('Hidden');
    await expect.poll(() => findInSearch(searcher, owner), { timeout: 30_000 }).toBe(false);
  });

  test('A stale save from a second tab is refused with a conflict notice', async ({ page, context }) => {
    await signInOnPortal(page, portals.public, owner.phone);
    await openPortalPath(page, portals.public, '/privacy');
    const second = await context.newPage();
    await openPortalPath(second, portals.public, '/privacy');
    await expect(visibilityGroup(second, 'Who can see my photos')).toBeVisible();
    const before = await okApi('privacy-safety/preferences', { token: await owner.token() });
    await chooseVisibility(page, 'Who can see my photos', 'Connections');
    await page.getByRole('button', { name: exactText('Save privacy settings') }).click();
    await expect(page.getByText('Privacy settings saved')).toBeVisible();
    await chooseVisibility(second, 'Who can see my photos', 'Nobody');
    await second.getByRole('button', { name: exactText('Save privacy settings') }).click();
    await expect(second.getByText('These settings changed on another device. We loaded the latest.')).toBeVisible();
    await saveShot(second, 'ps15-conflict-second-tab');
    expect((await okApi('privacy-safety/preferences', { token: await owner.token() })).photoVisibility).toBe('Connections');
    const stale = await rawApi('privacy-safety/preferences', { method: 'PUT', token: await owner.token(), body: { ...before, photoVisibility: 'Everyone', expectedVersion: before.version } });
    expect(stale.status).toBe(409);
    expect(stale.body.code).toBe('privacy_safety.conflict');
  });

  test('Unknown audience values are refused with 400', async () => {
    const current = await okApi('privacy-safety/preferences', { token: await owner.token() });
    const response = await rawApi('privacy-safety/preferences', { method: 'PUT', token: await owner.token(), body: { ...current, photoVisibility: 'Friends', expectedVersion: current.version } });
    expect(response.status).toBe(400);
  });
});

test.describe('PS-15 privacy centre: blocks and consents', () => {
  let blocker: QaPerson;
  let blocked: QaPerson;

  test.beforeAll(async () => {
    blocker = await createQaPerson('Lavanya', 'Female');
    blocked = await createQaPerson('Mohan', 'Male');
  });

  test('Blocked tab shows the name and date, and Unblock removes the block', async ({ page }) => {
    await okApi('privacy-safety/blocks', { method: 'POST', token: await blocker.token(), body: { blockedUserId: blocked.userId, reasonCode: null, reason: null } });
    const blocks = await okApi('privacy-safety/blocks', { token: await blocker.token() });
    expect(blocks).toHaveLength(1);
    expect(Object.keys(blocks[0]).sort()).toEqual(['blockedDisplayName', 'blockedOn', 'blockedUserId', 'reason', 'reasonCode']);
    await signInOnPortal(page, portals.public, blocker.phone);
    await openPortalPath(page, portals.public, '/privacy');
    await page.getByRole('tab', { name: exactText('Blocked') }).click();
    await expect(page.getByText(blocks[0].blockedDisplayName).first()).toBeVisible();
    await expect(page.getByText(/Blocked on|blocked/i).first()).toBeVisible();
    await page.getByRole('button', { name: exactText('Unblock') }).click();
    await expect(page.getByText(`Unblock ${blocks[0].blockedDisplayName}?`)).toBeVisible();
    await page.getByRole('button', { name: exactText('Unblock') }).first().click();
    await expect(page.getByText("You haven't blocked anyone")).toBeVisible();
    expect(await okApi('privacy-safety/blocks', { token: await blocker.token() })).toHaveLength(0);
    expect((await rawApi(`privacy-safety/blocks/${blocked.userId}`, { method: 'DELETE', token: await blocker.token() })).status).toBe(404);
  });

  test('QA-20261213-4 the blocked list names the blocked member', async () => {
    test.fail(true, 'QA-20261213-4: IUserDisplayNameReader reads Identity DisplayName, which is empty for members who signed up by OTP, so every block reads "Member"');
    const other = await createQaPerson('Suman', 'Male');
    await okApi('privacy-safety/blocks', { method: 'POST', token: await blocker.token(), body: { blockedUserId: other.userId, reasonCode: null, reason: null } });
    const blocks = await okApi('privacy-safety/blocks', { token: await blocker.token() });
    await rawApi(`privacy-safety/blocks/${other.userId}`, { method: 'DELETE', token: await blocker.token() });
    expect(blocks.find((block: { blockedUserId: string }) => block.blockedUserId === other.userId).blockedDisplayName).toContain(other.firstName);
  });

  test('Consents tab withdraws a granted consent, and a second withdraw is refused', async ({ page }) => {
    const granted = await okApi('privacy-safety/consents', { method: 'POST', token: await blocker.token(), body: { purposeCode: 'PROFILE_VISIBILITY', isGranted: true, channel: 'Web', evidenceReference: null } });
    await signInOnPortal(page, portals.public, blocker.phone);
    await openPortalPath(page, portals.public, '/privacy');
    await page.getByRole('tab', { name: exactText('Consents') }).click();
    await expect(page.getByText('Show my profile to eligible members').first()).toBeVisible();
    await page.getByRole('button', { name: exactText('Withdraw') }).first().click();
    await expect(page.getByText('Withdraw consent for Show my profile to eligible members?')).toBeVisible();
    await page.getByRole('button', { name: exactText('Withdraw') }).first().click();
    await expect(page.getByText('Withdrawn').first()).toBeVisible();
    const records = await okApi('privacy-safety/consents', { token: await blocker.token() });
    expect(records.find((record: { id: string }) => record.id === granted.id).status).toBe('Withdrawn');
    const again = await rawApi(`privacy-safety/consents/${granted.id}/withdraw`, { method: 'POST', token: await blocker.token(), body: {} });
    expect(again.status).toBe(409);
    expect(again.body.code).toBe('privacy_safety.invalid_transition');
  });

  test('QA-20261213-3 consents given at registration appear in the privacy centre', async () => {
    test.fail(true, 'QA-20261213-3: registration consents are stored by the Member brick only, so the consent authority has no record of them');
    const fresh = await createQaPerson('Rekha', 'Female');
    const records = await okApi('privacy-safety/consents', { token: await fresh.token() });
    const codes = (records as { purposeCode: string }[]).map((record) => record.purposeCode);
    expect(codes).toEqual(expect.arrayContaining(['TERMS', 'PRIVACY_NOTICE']));
  });
});
