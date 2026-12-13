import { expect, test } from '@playwright/test';
import { actOnInterest, connect, sendInterest } from '../data/qa/qaInterests';
import { createQaPerson, type QaPerson } from '../data/qa/qaPeople';
import { okApi } from '../data/qa/rawApi';
import { searchAll, type SearchCandidate } from '../data/qa/searchOracle';
import { exactText, openPortalPath, portals, saveShot, signInOnPortal } from '../support/qaPortal';

async function search(searcher: QaPerson, body: Record<string, unknown>) {
  return searchAll('search/me/execute', await searcher.token(), { mode: 'Basic', sort: 'RecentlyJoined', ...body });
}

const find = (items: SearchCandidate[], person: QaPerson) => items.find((item) => item.candidateUserId === person.userId);
const activityFilter = { fieldCode: 'ACTIVITY_LAST_ACTIVE', values: ['7'] };

async function setLastSeen(person: QaPerson, lastSeenVisibility: string) {
  const current = await okApi('privacy-safety/preferences', { token: await person.token() });
  await okApi('privacy-safety/preferences', { method: 'PUT', token: await person.token(), body: { ...current, lastSeenVisibility, expectedVersion: current.version } });
}

test.describe('SRCH-36 hide profiles already contacted', () => {
  let groom: QaPerson;
  let sentTo: QaPerson;
  let receivedFrom: QaPerson;
  let declined: QaPerson;
  let withdrawn: QaPerson;

  test.beforeAll(async () => {
    groom = await createQaPerson('Nikhil', 'Male');
    sentTo = await createQaPerson('Anjali', 'Female');
    receivedFrom = await createQaPerson('Bhavana', 'Female');
    declined = await createQaPerson('Charu', 'Female');
    withdrawn = await createQaPerson('Deepa', 'Female');
  });

  test('sent, received and declined interests are hidden; withdrawn ones come back', async () => {
    const before = await search(groom, {});
    for (const person of [sentTo, receivedFrom, declined, withdrawn]) expect(find(before.items, person), `${person.firstName} is found before any interest`).toBeTruthy();
    await sendInterest(groom, sentTo);
    await sendInterest(receivedFrom, groom);
    const toDecline = await sendInterest(declined, groom);
    await actOnInterest(groom, toDecline.id, 'decline', { reasonCode: 'LOCATION' });
    const toWithdraw = await sendInterest(groom, withdrawn);
    await actOnInterest(groom, toWithdraw.id, 'withdraw');
    const after = await search(groom, {});
    expect(after.first.isContactedExcluded).toBe(true);
    expect([sentTo, receivedFrom, declined].filter((person) => find(after.items, person)).map((person) => person.firstName)).toEqual([]);
    expect(find(after.items, withdrawn), 'a withdrawn interest does not count as contacted').toBeTruthy();
  });

  test('excludeContacted=false shows them again marked as contacted', async () => {
    const shown = await search(groom, { excludeContacted: false });
    for (const person of [sentTo, receivedFrom, declined]) expect(find(shown.items, person)?.isContacted, `${person.firstName} is marked contacted`).toBe(true);
    expect(find(shown.items, withdrawn)?.isContacted).toBe(false);
  });

  test('QA-20261213-6 contacted cards show the interest status, not only "Contacted"', async () => {
    test.fail(true, 'QA-20261213-6: SearchCandidateResponse carries only IsContacted; SRCH-36 asks for the interest status chip (Sent, Received, Declined)');
    const shown = await search(groom, { excludeContacted: false });
    expect(find(shown.items, sentTo)).toHaveProperty('interestStatus');
  });

  test('UI: the hidden notice appears and Show brings the contacted profile back', async ({ page }) => {
    await signInOnPortal(page, portals.public, groom.phone);
    await openPortalPath(page, portals.public, '/search');
    await page.getByRole('radio', { name: exactText('Recently joined') }).click();
    await page.getByRole('button', { name: exactText('Search') }).click();
    await expect(page.getByText("Profiles you've already contacted are hidden")).toBeVisible();
    await expect(page.getByText(sentTo.firstName)).toHaveCount(0);
    await page.getByRole('radio', { name: exactText('Show') }).click();
    await page.getByRole('button', { name: exactText('Search') }).click();
    await expect(page.getByText(sentTo.firstName).first()).toBeVisible();
    await expect(page.getByText("Profiles you've already contacted are hidden")).toHaveCount(0);
    await saveShot(page, 'srch36-contacted-shown');
  });
});

test.describe('SRCH-35 recently active filter and band', () => {
  let searcher: QaPerson;
  let stranger: QaPerson;
  let sharesWithMembers: QaPerson;
  let sharesWithNobody: QaPerson;
  let sharesWithConnections: QaPerson;

  test.beforeAll(async () => {
    searcher = await createQaPerson('Ganesh', 'Male');
    stranger = await createQaPerson('Harish', 'Male');
    sharesWithMembers = await createQaPerson('Ishani', 'Female');
    sharesWithNobody = await createQaPerson('Jaya', 'Female');
    sharesWithConnections = await createQaPerson('Kavya', 'Female');
    await setLastSeen(sharesWithMembers, 'Members');
    await setLastSeen(sharesWithNobody, 'Nobody');
    await setLastSeen(sharesWithConnections, 'Connections');
    await connect(searcher, sharesWithConnections);
  });

  test('the filter returns members who share activity with Members and hides Nobody', async () => {
    await expect.poll(async () => Boolean(find((await search(searcher, { filters: [activityFilter] })).items, sharesWithMembers)), { timeout: 90_000, intervals: [3_000] }).toBe(true);
    const filtered = await search(searcher, { filters: [activityFilter] });
    expect(find(filtered.items, sharesWithMembers)?.activityBand).toBe('ActiveThisWeek');
    expect(find(filtered.items, sharesWithNobody)).toBeFalsy();
    expect(find(filtered.items, sharesWithConnections), 'Connections audience counts as unknown for the filter').toBeFalsy();
  });

  test('the band follows the audience: never for Nobody, Connections only when connected', async () => {
    await expect.poll(async () => find((await search(searcher, { excludeContacted: false })).items, sharesWithConnections)?.activityBand ?? null, { timeout: 60_000, intervals: [3_000] }).not.toBeNull();
    const forSearcher = await search(searcher, { excludeContacted: false });
    expect(find(forSearcher.items, sharesWithNobody)?.activityBand ?? null).toBeNull();
    expect(find(forSearcher.items, sharesWithConnections)?.activityBand).toBe('ActiveThisWeek');
    const forStranger = await search(stranger, {});
    expect(find(forStranger.items, sharesWithConnections)?.activityBand ?? null).toBeNull();
    expect(find(forStranger.items, sharesWithMembers)?.activityBand).toBe('ActiveThisWeek');
  });

  test('results never carry an activity timestamp', async () => {
    const result = await search(searcher, { filters: [activityFilter] });
    const keys = Object.keys(result.items[0] ?? {});
    expect(keys.filter((key) => /lastActive|lastSeen|activeOn/i.test(key))).toEqual([]);
  });

  test('a day count other than 7, 30 or 90 is refused', async () => {
    const response = await fetch(`${process.env.DEMO_API_URL ?? 'http://localhost:5001'}/api/search/me/execute`, { method: 'POST', headers: { 'Content-Type': 'application/json', Authorization: `Bearer ${await searcher.token()}` }, body: JSON.stringify({ mode: 'Basic', filters: [{ fieldCode: 'ACTIVITY_LAST_ACTIVE', values: ['5'] }] }) });
    expect(response.status).toBe(400);
  });

  test('changing last seen to Nobody drops the member out of the filtered search', async () => {
    await setLastSeen(sharesWithMembers, 'Nobody');
    await expect.poll(async () => Boolean(find((await search(searcher, { filters: [activityFilter] })).items, sharesWithMembers)), { timeout: 60_000, intervals: [3_000] }).toBe(false);
    await setLastSeen(sharesWithMembers, 'Members');
  });

  test('UI: This week filter shows the Active this week chip', async ({ page }) => {
    await expect.poll(async () => Boolean(find((await search(searcher, { filters: [activityFilter] })).items, sharesWithMembers)), { timeout: 60_000, intervals: [3_000] }).toBe(true);
    await signInOnPortal(page, portals.public, searcher.phone);
    await openPortalPath(page, portals.public, '/search');
    await page.getByRole('radio', { name: exactText('Recently joined') }).click();
    await page.getByRole('radio', { name: exactText('This week') }).click();
    await page.getByRole('button', { name: exactText('Search') }).click();
    await expect(page.getByText(sharesWithMembers.firstName).first()).toBeVisible();
    await expect(page.getByText('Active this week').first()).toBeVisible();
    await expect(page.getByText(sharesWithNobody.firstName)).toHaveCount(0);
    await saveShot(page, 'srch35-active-this-week');
  });
});
