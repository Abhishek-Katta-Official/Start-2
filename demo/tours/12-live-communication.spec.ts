import { test } from '@playwright/test';
import { hideCyclePeople } from '../data/cycle1/hideCyclePeople';
import { expectNoSkippedChapters } from '../journey/expectNoSkippedChapters';
import { runLiveCommunicationJourney } from '../journey/liveCommunicationJourney';
import { installCursor } from '../support/installCursor';

test.afterAll(async () => {
  await hideCyclePeople();
});

test('Live communication: bell, grouped alerts, quiet hours and instant chat', async ({ page, browser }) => {
  await page.context().addInitScript(installCursor);
  await runLiveCommunicationJourney(page, browser);
  expectNoSkippedChapters();
});
