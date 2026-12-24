import { expect, test } from '@playwright/test';
import { adminToken, createQaPerson, staffToken, type QaPerson } from '../data/qa/qaPeople';
import { certificatePng, decideCheck, infectedPng, readCentre, readEvidenceStatus, requestCheck, submitCheck, uploadEvidence } from '../data/qa/qaVerification';
import { okApi, rawApi } from '../data/qa/rawApi';
import { searchAll } from '../data/qa/searchOracle';
import { demoSettings } from '../support/demoSettings';
import { exactText, openPortalPath, pick, portals, saveShot, signInOnPortal } from '../support/qaPortal';

const education = 'EDUCATION_CREDENTIAL';
const age = 'AGE_OR_DOB';
const job = 'EMPLOYMENT_CLAIM';

const viewBadges = async (viewer: QaPerson, owner: QaPerson) =>
  (await okApi(`profiles/${owner.profileId}/view`, { token: await viewer.token() })).verifiedDetails.map((detail: { label: string }) => detail.label);

test.describe('VER verification of age, education and job', () => {
  let bride: QaPerson;
  let groom: QaPerson;

  test.beforeAll(async () => {
    bride = await createQaPerson('Ishita', 'Female');
    groom = await createQaPerson('Kunal', 'Male');
  });

  test('UI: the member agrees, uploads and sends a certificate', async ({ page }) => {
    await signInOnPortal(page, portals.public, bride.phone);
    await openPortalPath(page, portals.public, '/verification');
    await page.getByRole('button', { name: exactText('Get this checked: Education') }).click();
    await expect(page.getByRole('button', { name: exactText('Agree and continue') })).toBeDisabled();
    await page.getByRole('switch', { name: exactText('Agree to the education check') }).click();
    await page.getByRole('button', { name: exactText('Agree and continue') }).click();
    const [chooser] = await Promise.all([page.waitForEvent('filechooser'), page.getByRole('button', { name: exactText('Choose a document') }).click()]);
    await chooser.setFiles({ name: 'degree.png', mimeType: 'image/png', buffer: certificatePng() });
    await expect(page.getByText('degree.png')).toBeVisible();
    await page.getByRole('button', { name: exactText('Send for review') }).click();
    await expect(page.getByText('Waiting for review')).toBeVisible();
    await saveShot(page, 'ver-member-waiting');
    expect(await viewBadges(groom, bride), 'nothing shows before a decision').toEqual([]);
  });

  test('UI: staff open the document, approve and see the audit', async ({ page }) => {
    await signInOnPortal(page, portals.dataEntry, demoSettings.platformAdminPhone);
    await openPortalPath(page, portals.dataEntry, '/verification');
    await page.getByRole('tab', { name: exactText('Checks') }).click();
    await page.getByText(bride.displayName).click();
    await page.getByRole('button', { name: exactText('Start review') }).click();
    await page.getByRole('button', { name: exactText('Save decision') }).click();
    await expect(page.getByText(/open every document/i).first()).toBeVisible();
    await page.getByRole('button', { name: exactText('Open degree.png') }).click();
    await expect(page.getByRole('button', { name: exactText('Open degree.png (opened)') })).toBeVisible();
    await page.getByRole('button', { name: exactText('Save decision') }).click();
    await expect(page.getByText('Verified', { exact: true }).first()).toBeVisible();
    await expect(page.getByText('Opened a document').first()).toBeVisible();
    await saveShot(page, 'ver-staff-approved');
  });

  test('UI: another member reads what was checked, when and what it does not prove', async ({ page }) => {
    await signInOnPortal(page, portals.public, groom.phone);
    await openPortalPath(page, portals.public, `/profile-view/${bride.profileId}`);
    await expect(page.getByText('Education checked')).toBeVisible();
    await expect(page.getByText(/We did not contact the institution/)).toBeVisible();
    await saveShot(page, 'ver-profile-badge');
  });

  test('UI: search finds only members with a checked detail', async ({ page }) => {
    await expect.poll(async () => (await searchAll('search/me/execute', await groom.token(), { mode: 'Basic', sort: 'RecentlyJoined', filters: [{ fieldCode: 'VERIFIED_DETAILS', operator: 'In', values: [education] }] })).items.some((item) => item.candidateUserId === bride.userId), { timeout: 20_000 }).toBe(true);
    const jobOnly = await searchAll('search/me/execute', await groom.token(), { mode: 'Basic', filters: [{ fieldCode: 'VERIFIED_DETAILS', operator: 'In', values: [job] }] });
    expect(jobOnly.items.some((item) => item.candidateUserId === bride.userId)).toBe(false);
    await signInOnPortal(page, portals.public, groom.phone);
    await openPortalPath(page, portals.public, '/search');
    await pick(page, 'Sort by', 'Recently joined');
    await page.getByRole('combobox', { name: 'Checked details', exact: true }).click();
    const dialog = page.getByRole('dialog').last();
    await dialog.getByText('Education checked').click();
    await dialog.getByRole('button', { name: 'Done', exact: true }).click();
    await page.getByRole('button', { name: exactText('Search') }).click();
    await expect(page.getByText(new RegExp(bride.firstName)).first()).toBeVisible();
    await expect(page.getByText('Education checked').first()).toBeVisible();
    await saveShot(page, 'ver-search-checked');
  });

  test('consent, file content, malware and other people\'s cases are refused', async () => {
    expect((await requestCheck(bride, age, false)).body.code).toBe('verification.consent_required');
    const opened = await requestCheck(bride, age);
    expect(opened.status).toBe(200);
    const id = opened.body.id as string;
    expect((await requestCheck(bride, age)).status).toBe(409);
    expect((await uploadEvidence(bride, id, Buffer.from('<html>not a picture</html>'), 'fake.png')).status).toBe(400);
    expect((await uploadEvidence(bride, id, infectedPng(), 'infected.png')).status).toBe(400);
    expect((await uploadEvidence(groom, id, certificatePng(), 'other.png')).status).toBe(404);
    expect((await okApi('verification/me', { token: await bride.token() })).cases.find((item: { id: string }) => item.id === id).evidence).toEqual([]);
    expect((await rawApi(`verification/me/cases/${id}/submit`, { method: 'POST', token: await bride.token() })).body.code).toBe('verification.evidence_required');
    await okApi(`verification/me/cases/${id}/withdraw`, { method: 'POST', token: await bride.token() });
  });

  test('members and staff outside the scope never reach the queue or a document', async () => {
    const id = await submitCheck(groom, age);
    const evidenceId = (await readCentre(groom)).cases.find((item: { id: string }) => item.id === id).evidence[0].id as string;
    const matchmaker = staffToken(demoSettings.bureauStaffPhone);
    expect((await rawApi('verification/admin/queue', { token: await groom.token() })).status).toBe(403);
    expect(await readEvidenceStatus(id, evidenceId, await bride.token())).toBe(403);
    expect((await rawApi(`verification/admin/cases/${id}`, { token: await matchmaker() })).status).toBe(404);
    expect(await readEvidenceStatus(id, evidenceId, await matchmaker())).toBe(404);
    expect(await readEvidenceStatus(id, evidenceId, await adminToken()), 'the review has to be started first').not.toBe(200);
  });

  test('UI: a rejected member reads the reason and can ask for a second review once', async ({ page }) => {
    const id = await submitCheck(groom, education);
    expect((await decideCheck(id, 'Reject', 'DETAILS_DO_NOT_MATCH')).status).toBe(200);
    await signInOnPortal(page, portals.public, groom.phone);
    await openPortalPath(page, portals.public, '/verification');
    await expect(page.getByText('Not approved')).toBeVisible();
    await expect(page.getByText(/show different details/)).toBeVisible();
    await page.getByRole('button', { name: exactText('Ask for a second review') }).click();
    await page.getByRole('textbox', { name: /Why is the decision wrong/ }).fill('The certificate uses my old surname.');
    await page.getByRole('button', { name: exactText('Send to a second reviewer') }).click();
    await expect(page.getByText('Second review')).toBeVisible();
    await saveShot(page, 'ver-appeal');
    const same = await rawApi(`verification/admin/cases/${id}/claim`, { method: 'POST', token: await adminToken() });
    expect(same.status, 'the first reviewer cannot decide the appeal').toBeGreaterThanOrEqual(400);
  });

  test('the badge ends when the checked detail changes', async () => {
    const profile = await okApi('profiles/me', { token: await bride.token() });
    await okApi('profiles/me/career', { method: 'PUT', token: await bride.token(), body: { ...profile.career, highestEducation: 'MBA' } });
    await expect.poll(async () => viewBadges(groom, bride), { timeout: 20_000 }).toEqual([]);
    const ended = (await readCentre(bride)).cases.find((item: { typeCode: string }) => item.typeCode === education);
    expect(ended.status).toBe('Expired');
    const notifications = await okApi('notifications/mine', { token: await bride.token() });
    expect(JSON.stringify(notifications)).toContain('verification.ended');
  });
});
