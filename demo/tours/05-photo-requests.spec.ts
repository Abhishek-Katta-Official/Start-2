import { test } from '@playwright/test';
import { hideCyclePeople } from '../data/cycle1/hideCyclePeople';
import { expectNoSkippedChapters } from '../journey/expectNoSkippedChapters';
import { runPhotoRequestsJourney } from '../journey/photoRequestsJourney';
import { installCursor } from '../support/installCursor';

test.afterAll(async () => {
  await hideCyclePeople();
});

test('Photo requests: request, decline, approve, withdraw and revoke', async ({ page, browser }) => {
  await page.context().addInitScript(installCursor);
  await runPhotoRequestsJourney(page, browser);
  expectNoSkippedChapters();
});
