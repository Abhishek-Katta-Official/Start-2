import { expect, test, type Browser } from '@playwright/test';
import { openChat, readConversation, sendChat } from '../data/qa/qaChat';
import { closeConnection } from '../data/qa/qaInterests';
import { clearNotifications, listByType } from '../data/qa/qaNotifications';
import { adminToken, createQaPerson, type QaPerson } from '../data/qa/qaPeople';
import { okApi, rawApi } from '../data/qa/rawApi';
import { exactText, expectNoHorizontalOverflow, openPortalPath, portals, saveShot, signInOnPortal } from '../support/qaPortal';

async function openThread(browser: Browser, person: QaPerson, conversationId: string, isLiveBlocked = false) {
  const context = await browser.newContext();
  const page = await context.newPage();
  if (isLiveBlocked) await page.routeWebSocket(/hubs\/realtime/, (socket) => socket.close());
  await signInOnPortal(page, portals.public, person.phone);
  await openPortalPath(page, portals.public, `/chat/${conversationId}`);
  await expect(page.getByLabel('Message', { exact: true })).toBeVisible();
  await page.waitForTimeout(1_500);
  return { context, page };
}

test.describe('CHAT-07, CHAT-11, CHAT-16 live chat', () => {
  let asha: QaPerson;
  let balu: QaPerson;
  let conversationId: string;
  let connectionId: string;

  test.beforeAll(async () => {
    [asha, balu] = [await createQaPerson('Gita', 'Female'), await createQaPerson('Harish', 'Male')];
    const opened = await openChat(asha, balu);
    conversationId = opened.conversation.id;
    connectionId = opened.connectionId!;
  });

  test('a message appears in the other window within a second, and the sender sees Delivered', async ({ browser }) => {
    const [mine, theirs] = [await openThread(browser, asha, conversationId), await openThread(browser, balu, conversationId)];
    await mine.page.getByLabel('Message', { exact: true }).fill('Namaste from the QA run');
    await mine.page.getByRole('button', { name: exactText('Send') }).click();
    await expect(theirs.page.getByText('Namaste from the QA run')).toBeVisible({ timeout: 2_000 });
    await expect(mine.page.getByText('Delivered')).toBeVisible({ timeout: 5_000 });
    await expect(mine.page.getByLabel('Message', { exact: true })).toHaveValue('');
    await saveShot(mine.page, 'chat16-delivered');
    await mine.context.close();
    await theirs.context.close();
  });

  test('three messages sent while offline appear exactly once after reconnecting', async ({ browser }) => {
    test.setTimeout(120_000);
    const { context, page } = await openThread(browser, asha, conversationId);
    await context.setOffline(true);
    for (const text of ['Offline one', 'Offline two', 'Offline three']) await sendChat(balu, conversationId, text);
    await page.waitForTimeout(2_000);
    await context.setOffline(false);
    for (const text of ['Offline one', 'Offline two', 'Offline three']) await expect(page.getByText(text)).toHaveCount(1, { timeout: 60_000 });
    await context.close();
  });

  test('with the live connection blocked, messages arrive by polling and a quiet note is shown', async ({ browser }) => {
    const { context, page } = await openThread(browser, asha, conversationId, true);
    await expect(page.getByText('Live updates paused, refreshing every few seconds').first()).toBeVisible();
    await sendChat(balu, conversationId, 'By polling');
    await expect(page.getByText('By polling')).toBeVisible({ timeout: 6_000 });
    await context.close();
  });

  test('CHAT-11 a message raises the bell while elsewhere and opens the conversation', async ({ page }) => {
    await clearNotifications(asha);
    await signInOnPortal(page, portals.public, asha.phone);
    await openPortalPath(page, portals.public, '/matches');
    await page.waitForTimeout(1_500);
    await sendChat(balu, conversationId, 'Secret words stay out of alerts');
    await expect(page.getByRole('button', { name: /^Notifications, \d+ unread/ }).first()).toBeVisible({ timeout: 5_000 });
    const [alert] = await listByType(asha, 'chat.message_received');
    expect(JSON.stringify(alert)).not.toContain('Secret');
    expect(JSON.stringify(alert)).not.toContain(balu.firstName);
    await openPortalPath(page, portals.public, '/notifications');
    await page.getByText(alert.title).first().click();
    await expect(page).toHaveURL(new RegExp(`/chat/${conversationId}`));
  });

  test('the conversation fits a phone', async ({ browser }) => {
    const context = await browser.newContext({ viewport: { width: 390, height: 844 } });
    const page = await context.newPage();
    await signInOnPortal(page, portals.public, asha.phone);
    await openPortalPath(page, portals.public, `/chat/${conversationId}`);
    await expect(page.getByText('By polling')).toBeVisible();
    await expectNoHorizontalOverflow(page);
    await saveShot(page, 'chat07-phone');
    await context.close();
  });

  test('a third member cannot see, read or write the conversation', async () => {
    const stranger = await createQaPerson('Ila', 'Female');
    for (const [method, route, body] of [['GET', '', undefined], ['GET', '/messages', undefined], ['POST', '/messages', { clientMessageId: 'qa-stranger', text: 'x' }], ['POST', '/read', { upToSequence: 1 }]] as const) {
      expect((await rawApi(`chat/conversations/${conversationId}${route}`, { method, token: await stranger.token(), body })).status, `${method} ${route}`).toBe(404);
    }
  });

  test('CHAT-17 a suspended member cannot be written to until reactivated', async () => {
    const member = await okApi<{ id: string }>('members/me', { token: await balu.token() });
    const change = async (action: string) => okApi(`members/${member.id}/${action}`, { method: 'POST', token: await adminToken(), body: { reasonCode: 'POLICY_VIOLATION', remarks: 'QA run' } });
    await change('suspend');
    const refused = await rawApi(`chat/conversations/${conversationId}/messages`, { method: 'POST', token: await asha.token(), body: { clientMessageId: `qa-${Date.now()}`, text: 'Are you there?' } });
    expect(refused.status).toBeGreaterThanOrEqual(400);
    expect(refused.status).toBeLessThan(500);
    await change('reactivate');
    await sendChat(asha, conversationId, 'Welcome back');
  });

  test('closing the connection closes the conversation', async () => {
    expect((await closeConnection(asha, connectionId)).status).toBeLessThan(300);
    await expect.poll(async () => (await readConversation(asha, conversationId) as unknown as { status: string }).status).toBe('Closed');
    expect((await rawApi(`chat/conversations/${conversationId}/messages`, { method: 'POST', token: await balu.token(), body: { clientMessageId: `qa-${Date.now()}`, text: 'Hello?' } })).status).toBeGreaterThanOrEqual(400);
  });
});
