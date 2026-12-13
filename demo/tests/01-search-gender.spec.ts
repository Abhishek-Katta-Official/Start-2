import { expect, test } from '@playwright/test';
import { adminToken, createQaPerson, type QaPerson } from '../data/qa/qaPeople';
import { okApi, rawApi } from '../data/qa/rawApi';
import { listUserIdsByGender, searchAll } from '../data/qa/searchOracle';
import { exactText, openPortalPath, portals, signInOnPortal } from '../support/qaPortal';

const modes = ['Basic', 'Advanced', 'Preference', 'Combined'] as const;

test.describe('SRCH-34 opposite-gender default', () => {
  let groom: QaPerson;
  let bride: QaPerson;
  let males: Set<string>;
  let females: Set<string>;

  test.beforeAll(async () => {
    groom = await createQaPerson('Arjun', 'Male');
    bride = await createQaPerson('Divya', 'Female');
    males = await listUserIdsByGender('Male');
    females = await listUserIdsByGender('Female');
    expect(males.has(groom.userId) && females.has(bride.userId), 'the staff search oracle knows both QA members').toBe(true);
  });

  for (const mode of modes) {
    test(`${mode} mode returns only the opposite gender with a system GENDER filter`, async () => {
      const forGroom = await searchAll('search/me/execute', await groom.token(), { mode, excludeContacted: false });
      expect(forGroom.items.filter((item) => males.has(item.candidateUserId)).map((item) => item.displayName)).toEqual([]);
      expect(forGroom.first.appliedFilters).toEqual(expect.arrayContaining([expect.objectContaining({ fieldCode: 'GENDER', values: ['Female'], isSystem: true })]));
      const forBride = await searchAll('search/me/execute', await bride.token(), { mode, excludeContacted: false });
      expect(forBride.items.filter((item) => females.has(item.candidateUserId)).map((item) => item.displayName)).toEqual([]);
    });
  }

  test('a different manual gender is refused with search.gender_locked; the same value is accepted once', async () => {
    const locked = await rawApi('search/me/execute', { method: 'POST', token: await groom.token(), body: { mode: 'Basic', filters: [{ fieldCode: 'GENDER', values: ['Male'] }] } });
    expect(locked.status).toBe(400);
    expect(locked.body.code).toBe('search.gender_locked');
    const validated = await rawApi('search/me/validate', { method: 'POST', token: await groom.token(), body: { mode: 'Basic', filters: [{ fieldCode: 'GENDER', values: ['Male'] }] } });
    expect(JSON.stringify(validated.body)).toContain('search.gender_locked');
    const same = await okApi('search/me/execute', { method: 'POST', token: await groom.token(), body: { mode: 'Basic', filters: [{ fieldCode: 'GENDER', values: ['Female'] }] } });
    expect(same.appliedFilters.filter((filter: { fieldCode: string }) => filter.fieldCode === 'GENDER')).toHaveLength(1);
  });

  test('the filters endpoint marks GENDER as locked to the opposite value', async () => {
    const fields = await okApi('search/me/filters', { token: await groom.token() });
    expect(fields.find((field: { code: string }) => field.code === 'GENDER')).toMatchObject({ isLocked: true, lockedValues: ['Female'] });
  });

  test('a staff tenant search without a gender returns both genders', async () => {
    const staff = await searchAll('search/staff/execute', await adminToken(), { mode: 'Basic' });
    expect(staff.items.some((item) => males.has(item.candidateUserId))).toBe(true);
    expect(staff.items.some((item) => females.has(item.candidateUserId))).toBe(true);
    expect(staff.first.appliedFilters.some((filter: { fieldCode: string }) => filter.fieldCode === 'GENDER')).toBe(false);
  });

  test('a matchmaker searching for a bride gets only grooms and cannot override', async () => {
    const forMember = await searchAll(`search/members/${bride.userId}/execute`, await adminToken(), { mode: 'Basic' });
    expect(forMember.items.length).toBeGreaterThan(0);
    expect(forMember.items.filter((item) => females.has(item.candidateUserId)).map((item) => item.displayName)).toEqual([]);
    const override = await rawApi(`search/members/${bride.userId}/execute`, { method: 'POST', token: await adminToken(), body: { mode: 'Basic', filters: [{ fieldCode: 'GENDER', values: ['Female'] }] } });
    expect(override.body.code).toBe('search.gender_locked');
  });

  test('a saved search run keeps the opposite-gender rule', async () => {
    const saved = await okApi('search/me/saved', { method: 'POST', token: await groom.token(), body: { name: `QA gender ${groom.firstName}`, mode: 'Basic', filters: [], sort: 'RecentlyJoined', alertFrequency: 'None' } });
    const run = await okApi(`search/me/saved/${saved.id}/execute`, { method: 'POST', token: await groom.token(), body: {} });
    expect((run.results as { candidateUserId: string }[]).filter((item) => males.has(item.candidateUserId))).toEqual([]);
    await rawApi(`search/me/saved/${saved.id}`, { method: 'DELETE', token: await groom.token() });
  });

  test('UI: the groom sees the locked gender and only brides', async ({ page }) => {
    await signInOnPortal(page, portals.public, groom.phone);
    await openPortalPath(page, portals.public, '/search');
    await expect(page.getByText('Gender: Female (read-only)')).toBeVisible();
    for (const mode of ['Basic', 'Advanced'] as const) {
      await page.getByRole('radio', { name: exactText(mode) }).first().click();
      const response = page.waitForResponse((candidate) => candidate.url().includes('/api/search/me/execute') && candidate.request().method() === 'POST');
      await page.getByRole('button', { name: exactText('Search') }).click();
      const body = await (await response).json();
      expect(body.results.filter((item: { candidateUserId: string }) => males.has(item.candidateUserId))).toEqual([]);
      await expect(page.getByText(/Gender: Female \(from your profile\)/).first()).toBeVisible();
    }
  });
});
