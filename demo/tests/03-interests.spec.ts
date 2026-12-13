import { expect, test, type Page } from '@playwright/test';
import { sriLakshmiTenantId } from '../data/demoPeople';
import { actOnInterest, findReceived, readInterestDetail, sendInterest } from '../data/qa/qaInterests';
import { adminToken, createQaPeople, createQaPerson, type QaPerson } from '../data/qa/qaPeople';
import { okApi, rawApi } from '../data/qa/rawApi';
import { backdateReceivedInterests, expireInterest } from '../data/qa/runSql';
import { exactText, openPortalPath, portals, saveShot, signInOnPortal } from '../support/qaPortal';

const kindMessage = 'They have decided not to take this forward. We wish you the very best.';
const actionLabels: Record<string, string> = { accept: 'Accept', decline: 'Decline', withdraw: 'Withdraw', remind: 'Send a reminder', 'request-information': 'Ask for more information', 'respond-information': 'Answer their question' };

async function listCardButtons(page: Page, personName: string) {
  const buttons = page.getByRole('button', { name: new RegExp(`: ${personName}`) });
  return (await buttons.allTextContents()).map((text) => text.trim()).sort();
}

test.describe('INT-40 and INT-41 decline with a reason, cards from availableActions', () => {
  let sender: QaPerson;
  let receiver: QaPerson;
  let interestId: string;

  test.beforeAll(async () => {
    sender = await createQaPerson('Omkar', 'Male');
    receiver = await createQaPerson('Pallavi', 'Female');
    interestId = (await sendInterest(sender, receiver, 'Would love to connect.')).id;
  });

  test('the received card shows exactly the server actions; decline with Family decision', async ({ page }) => {
    const received = await findReceived(receiver, sender);
    expect(received?.availableActions.length).toBeGreaterThan(0);
    await signInOnPortal(page, portals.public, receiver.phone);
    await openPortalPath(page, portals.public, '/interests');
    const shownName = (await okApi('interests', { token: await receiver.token() })).received.find((item: { id: string }) => item.id === interestId).otherDisplayName;
    await expect(page.getByText(shownName).first()).toBeVisible();
    expect(await listCardButtons(page, shownName)).toEqual(received!.availableActions.map((action) => actionLabels[action]).sort());
    await page.getByRole('button', { name: `Decline: ${shownName}` }).click();
    await expect(page.getByText(`Decline ${shownName}'s interest`)).toBeVisible();
    await page.getByRole('radio', { name: exactText('Family decision') }).click();
    await page.getByRole('button', { name: exactText('Confirm decline') }).click();
    await expect.poll(async () => (await readInterestDetail(receiver, interestId)).interest.status).toBe('Declined');
    await expect(page.getByRole('button', { name: `Decline: ${shownName}` })).toHaveCount(0);
    await saveShot(page, 'int40-receiver-after-decline');
    const forReceiver = await readInterestDetail(receiver, interestId);
    expect(forReceiver.declineReasonCode).toBe('FAMILY_DECISION');
  });

  test('the sender sees only the kind message and never the reason', async ({ page }) => {
    const forSender = await readInterestDetail(sender, interestId);
    expect(forSender.declineReasonCode).toBeNull();
    expect(JSON.stringify(forSender)).not.toContain('FAMILY_DECISION');
    expect(forSender.messages.every((message) => message.reasonCode === null)).toBe(true);
    await signInOnPortal(page, portals.public, sender.phone);
    await openPortalPath(page, portals.public, '/interests');
    await page.getByRole('radio', { name: exactText('Sent') }).click();
    await expect(page.getByText(kindMessage).first()).toBeVisible();
    await expect(page.getByText('Family decision')).toHaveCount(0);
    await saveShot(page, 'int40-sender-kind-message');
  });

  test('an unknown reason is refused, no reason is accepted', async () => {
    const other = await createQaPerson('Qasim', 'Male');
    const first = await sendInterest(other, receiver);
    const invalid = await rawApi(`interests/${first.id}/decline`, { method: 'POST', token: await receiver.token(), body: { reasonCode: 'TOO_TALL' } });
    expect(invalid.status).toBe(400);
    expect(invalid.body.code).toBe('interest.invalid_reason');
    expect((await actOnInterest(receiver, first.id, 'decline')).status).toBe('Declined');
  });

  test('an expired interest has no actions and reads Expired', async ({ page }) => {
    const late = await createQaPerson('Rakesh', 'Male');
    const sent = await sendInterest(late, receiver);
    expireInterest(sent.id);
    await expect.poll(async () => (await findReceived(receiver, late))?.status).toBe('Expired');
    expect((await findReceived(receiver, late))?.availableActions).toEqual([]);
    await signInOnPortal(page, portals.public, receiver.phone);
    await openPortalPath(page, portals.public, '/interests');
    const shownName = (await findReceived(receiver, late) as unknown as { otherDisplayName: string }).otherDisplayName;
    await expect(page.getByText(shownName).first()).toBeVisible();
    expect(await listCardButtons(page, shownName)).toEqual([]);
    await expect(page.getByText('Expired').first()).toBeVisible();
  });
});

test.describe('INT-42 reply-pending pause', () => {
  let busy: QaPerson;
  let senders: QaPerson[];
  let target: QaPerson;
  let bypassTarget: QaPerson;

  test.beforeAll(async () => {
    busy = await createQaPerson('Sneha', 'Female');
    target = await createQaPerson('Tarun', 'Male');
    bypassTarget = await createQaPerson('Uday', 'Male');
    senders = await createQaPeople(10, ['Vikram', 'Waman', 'Xavier', 'Yash', 'Zubin', 'Amit', 'Balu', 'Chetan', 'Dinesh', 'Eshwar'], 'Male');
    for (const sender of senders) await sendInterest(sender, busy);
    backdateReceivedInterests(busy.userId, 4);
  });

  test('the summary reports 10 overdue and sending is paused with 409 interest.reply_pending', async () => {
    const summary = await okApi('interests/summary', { token: await busy.token() });
    expect(summary).toMatchObject({ overdueReplyCount: 10, isSendingPaused: true, replyNudgeThreshold: 10, replyNudgeAfterDays: 3 });
    const refused = await rawApi('interests', { method: 'POST', token: await busy.token(), body: { receiverUserId: target.userId, message: 'Hi' } });
    expect(refused.status).toBe(409);
    expect(refused.body.code).toBe('interest.reply_pending');
    expect(refused.body.details).toEqual(expect.arrayContaining(['overdueCount=10', 'threshold=10']));
  });

  test('UI: the banner explains the pause and sending from search shows the reason', async ({ page }) => {
    await signInOnPortal(page, portals.public, busy.phone);
    await openPortalPath(page, portals.public, '/interests');
    await expect(page.getByText('10 interests are waiting for your reply')).toBeVisible();
    await expect(page.getByText(/Sending new interests is paused/)).toBeVisible();
    await saveShot(page, 'int42-reply-pending-banner');
    await openPortalPath(page, portals.public, '/search');
    await page.getByRole('radio', { name: exactText('Recently joined') }).click();
    await page.getByRole('button', { name: exactText('Search') }).click();
    await expect(page.getByText(bypassTarget.firstName).first()).toBeVisible();
    await page.getByRole('button', { name: exactText('Send interest') }).first().click();
    await page.getByRole('button', { name: exactText('Send interest') }).first().click();
    await expect(page.getByText(/Reply to your waiting interests first/).first()).toBeVisible();
    await saveShot(page, 'int42-send-refused-in-search');
  });

  test('a platform admin sending for the member bypasses the pause', async () => {
    const response = await rawApi(`interests/members/${busy.userId}`, { method: 'POST', token: await adminToken(), body: { receiverUserId: bypassTarget.userId, message: 'Sent by the bureau' } });
    expect(response.status, JSON.stringify(response.body).slice(0, 200)).toBe(200);
  });

  test('after answering one interest the member can send again', async () => {
    const waiting = await findReceived(busy, senders[0]);
    await actOnInterest(busy, waiting!.id, 'decline', { reasonCode: 'NOT_MY_PREFERENCE' });
    expect((await okApi('interests/summary', { token: await busy.token() })).isSendingPaused).toBe(false);
    expect((await sendInterest(busy, target)).status).toBe('Pending');
  });

  test('a tenant policy cannot loosen the platform nudge', async () => {
    const effective = await okApi('interests/policies/effective', { token: await busy.token() });
    const created = await rawApi('interests/admin/policies', { method: 'POST', token: await adminToken(), body: { scope: 'Tenant', scopeId: sriLakshmiTenantId, settings: { ...effective.settings, replyNudgeThreshold: 20 }, notes: 'QA: looser nudge must be refused' } });
    const refusal = created.status === 400 ? created : await rawApi(`interests/admin/policies/${created.body.id}/publish`, { method: 'POST', token: await adminToken(), body: {} });
    expect(refusal.status).toBe(400);
    expect(refusal.body.code).toBe('interest.policy_too_loose');
  });
});
