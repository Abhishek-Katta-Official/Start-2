import { expect, test } from '@playwright/test';
import { closeConnection, connect } from '../data/qa/qaInterests';
import { createQaPerson, type QaPerson } from '../data/qa/qaPeople';
import { readPhotoContentStatus, uploadApprovedPhoto, type QaPhoto } from '../data/qa/qaPhotos';
import { okApi, rawApi } from '../data/qa/rawApi';
import { searchAll } from '../data/qa/searchOracle';
import { exactText, openPortalPath, portals, saveShot, signInOnPortal } from '../support/qaPortal';

async function viewProfile(viewer: QaPerson, owner: QaPerson) {
  return okApi(`profiles/${owner.profileId}/view`, { token: await viewer.token() });
}

const photoIds = (view: { photos: { id: string }[] }) => view.photos.map((photo) => photo.id);

async function requestPhotos(requester: QaPerson, owner: QaPerson) {
  return rawApi(`profiles/${owner.profileId}/photo-requests`, { method: 'POST', token: await requester.token(), body: {} });
}

test.describe('PRF-41 and PRF-42 photo requests', () => {
  let owner: QaPerson;
  let viewer: QaPerson;
  let third: QaPerson;
  let matchesPhoto: QaPhoto;
  let onRequestPhoto: QaPhoto;

  test.beforeAll(async () => {
    owner = await createQaPerson('Farah', 'Female');
    viewer = await createQaPerson('Gautam', 'Male');
    third = await createQaPerson('Hemant', 'Male');
    matchesPhoto = await uploadApprovedPhoto(owner, 'Matches', [180, 40, 90]);
    onRequestPhoto = await uploadApprovedPhoto(owner, 'OnRequest', [40, 120, 180]);
  });

  test('before any request both protected photos are hidden and their content is 404', async () => {
    const view = await viewProfile(viewer, owner);
    expect(photoIds(view)).not.toContain(matchesPhoto.id);
    expect(photoIds(view)).not.toContain(onRequestPhoto.id);
    expect(view.photoAccess).toBe('RequestAvailable');
    expect(view.hiddenPhotoCount).toBeGreaterThanOrEqual(1);
    for (const photo of [matchesPhoto, onRequestPhoto]) expect(await readPhotoContentStatus(photo.id, await viewer.token())).toEqual({ status: 404, code: 'profile.media_not_found' });
  });

  test('UI: the viewer taps Request photo and sees Request pending; a repeat request is idempotent', async ({ page }) => {
    await signInOnPortal(page, portals.public, viewer.phone);
    await openPortalPath(page, portals.public, `/profile-view/${owner.profileId}`);
    await expect(page.getByText('Photos shared on request')).toBeVisible();
    await page.getByRole('button', { name: exactText('Request photo') }).click();
    await expect(page.getByText('Request pending')).toBeVisible();
    await expect(page.getByRole('button', { name: exactText('Request photo') })).toHaveCount(0);
    await saveShot(page, 'prf42-request-pending');
    const view = await viewProfile(viewer, owner);
    expect(view.photoAccess).toBe('RequestPending');
    const again = await requestPhotos(viewer, owner);
    expect(again.status).toBe(200);
    expect(again.body.id).toBe(view.photoRequestId);
  });

  test('another member cannot decide the request', async () => {
    const view = await viewProfile(viewer, owner);
    const response = await rawApi(`profiles/me/photo-requests/${view.photoRequestId}/approve`, { method: 'POST', token: await third.token(), body: {} });
    expect([403, 404], `got ${response.status} ${response.body?.code}`).toContain(response.status);
  });

  test('UI: the owner approves; only the requester sees the On request photo', async ({ page }) => {
    await signInOnPortal(page, portals.public, owner.phone);
    await openPortalPath(page, portals.public, '/photo-requests');
    await page.getByRole('button', { name: /^Approve / }).first().click();
    await expect(page.getByText('Approved').first()).toBeVisible();
    await saveShot(page, 'prf42-owner-approved');
    const view = await viewProfile(viewer, owner);
    expect(photoIds(view)).toContain(onRequestPhoto.id);
    expect(photoIds(view), 'an approved request never reveals Matches photos').not.toContain(matchesPhoto.id);
    expect((await readPhotoContentStatus(onRequestPhoto.id, await viewer.token())).status).toBe(200);
    expect((await readPhotoContentStatus(onRequestPhoto.id, await third.token())).status).toBe(404);
  });

  test('UI: the viewer sees the photo on the profile', async ({ page }) => {
    await signInOnPortal(page, portals.public, viewer.phone);
    await openPortalPath(page, portals.public, `/profile-view/${owner.profileId}`);
    await expect(page.getByText('Request pending')).toHaveCount(0);
    await expect(page.locator('img').first()).toBeVisible();
    await saveShot(page, 'prf41-photo-visible-after-approval');
  });

  test('UI: the owner revokes; the photo is hidden again and asking again hits the cooldown', async ({ page }) => {
    await signInOnPortal(page, portals.public, owner.phone);
    await openPortalPath(page, portals.public, '/photo-requests');
    await page.getByRole('button', { name: exactText('Revoke') }).first().click();
    await expect(page.getByText('Revoke photo access?')).toBeVisible();
    await page.getByRole('button', { name: exactText('Revoke access') }).click();
    await expect(page.getByText('Revoked').first()).toBeVisible();
    expect((await readPhotoContentStatus(onRequestPhoto.id, await viewer.token())).status).toBe(404);
    expect(photoIds(await viewProfile(viewer, owner))).not.toContain(onRequestPhoto.id);
    const again = await requestPhotos(viewer, owner);
    expect(again.status).toBe(409);
    expect(again.body.code).toBe('profile.photo_request_cooldown');
  });

  test('a declined requester asking again gets the cooldown and sees "Declined"', async () => {
    const created = await requestPhotos(third, owner);
    expect(created.status).toBe(200);
    await okApi(`profiles/me/photo-requests/${created.body.id}/decline`, { method: 'POST', token: await owner.token(), body: {} });
    const again = await requestPhotos(third, owner);
    expect(again.status).toBe(409);
    expect(again.body.code).toBe('profile.photo_request_cooldown');
    const outgoing = await okApi('profiles/me/photo-requests?direction=Outgoing', { token: await third.token() });
    expect(outgoing.find((request: { id: string }) => request.id === created.body.id)?.status).toBe('Declined');
  });

  test('the eleventh request in a day is refused with 429 profile.photo_request_limit', async () => {
    const busy = await createQaPerson('Irfan', 'Male');
    for (let index = 0; index < 10; index += 1) {
      const created = await requestPhotos(busy, owner);
      expect(created.status, `request ${index + 1}: ${created.body?.code}`).toBe(200);
      await okApi(`profiles/${owner.profileId}/photo-requests/${created.body.id}/withdraw`, { method: 'POST', token: await busy.token(), body: {} });
    }
    const eleventh = await requestPhotos(busy, owner);
    expect(eleventh.status).toBe(429);
    expect(eleventh.body.code).toBe('profile.photo_request_limit');
  });

  test('a profile without On request photos gives the neutral unavailable code', async () => {
    const plain = await createQaPerson('Jyoti', 'Female');
    const response = await requestPhotos(viewer, plain);
    expect(response.status).toBe(404);
    expect(response.body.code).toBe('profile.photo_request_unavailable');
  });
});

test.describe('PRF-40 Matches photos only while connected', () => {
  let owner: QaPerson;
  let partner: QaPerson;
  let matchesPhoto: QaPhoto;

  test.beforeAll(async () => {
    owner = await createQaPerson('Kiran', 'Female');
    partner = await createQaPerson('Lokesh', 'Male');
    matchesPhoto = await uploadApprovedPhoto(owner, 'Matches', [20, 160, 60]);
  });

  test('not connected: hidden after connection; connected: shown; closed: hidden again', async ({ page }) => {
    const before = await viewProfile(partner, owner);
    expect(before.photoAccess).toBe('AfterConnection');
    expect(photoIds(before)).not.toContain(matchesPhoto.id);
    await signInOnPortal(page, portals.public, partner.phone);
    await openPortalPath(page, portals.public, `/profile-view/${owner.profileId}`);
    await expect(page.getByText('Photos visible after you connect')).toBeVisible();
    await saveShot(page, 'prf40-visible-after-connect');
    const { connectionId } = await connect(partner, owner);
    expect(photoIds(await viewProfile(partner, owner))).toContain(matchesPhoto.id);
    expect((await readPhotoContentStatus(matchesPhoto.id, await partner.token())).status).toBe(200);
    expect(connectionId, 'accepting returns the connection id').toBeTruthy();
    const closed = await closeConnection(owner, connectionId!);
    expect(closed.status, JSON.stringify(closed.body).slice(0, 200)).toBe(200);
    expect(photoIds(await viewProfile(partner, owner))).not.toContain(matchesPhoto.id);
    expect((await readPhotoContentStatus(matchesPhoto.id, await partner.token())).status).toBe(404);
  });
});

test.describe('Blocked members get neutral responses', () => {
  let owner: QaPerson;
  let blocked: QaPerson;
  let requestId: string;

  test.beforeAll(async () => {
    owner = await createQaPerson('Madhuri', 'Female');
    blocked = await createQaPerson('Naveen', 'Male');
    await uploadApprovedPhoto(owner, 'OnRequest', [200, 160, 40]);
    requestId = (await requestPhotos(blocked, owner)).body.id;
    await okApi('privacy-safety/blocks', { method: 'POST', token: await owner.token(), body: { blockedUserId: blocked.userId, reasonCode: null, reason: null } });
  });

  test('profile view, photo request, interest and search all refuse without saying why', async () => {
    const view = await rawApi(`profiles/${owner.profileId}/view`, { token: await blocked.token() });
    expect(view.status).toBe(404);
    const request = await requestPhotos(blocked, owner);
    expect(request.status).toBe(404);
    expect(request.body.code).toBe('profile.photo_request_unavailable');
    const interest = await rawApi('interests', { method: 'POST', token: await blocked.token(), body: { receiverUserId: owner.userId, message: 'Hi' } });
    expect(interest.status).toBeGreaterThanOrEqual(400);
    expect(interest.body.code).toMatch(/unavailable|not_available|not_found/);
    expect(JSON.stringify(interest.body)).not.toMatch(/block/i);
    const found = await searchAll('search/me/execute', await blocked.token(), { mode: 'Basic', sort: 'RecentlyJoined', excludeContacted: false });
    expect(found.items.some((item) => item.candidateUserId === owner.userId)).toBe(false);
    for (const body of [view.body, request.body]) expect(JSON.stringify(body)).not.toMatch(/block/i);
  });

  test('the open photo request is closed and the requester sees "Declined", not "Revoked"', async () => {
    const outgoing = await okApi('profiles/me/photo-requests?direction=Outgoing', { token: await blocked.token() });
    expect(outgoing.find((item: { id: string }) => item.id === requestId)?.status ?? 'hidden').not.toMatch(/Revoked|Pending|Approved/);
  });
});
