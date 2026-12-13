import { test } from '@playwright/test';
import { hideCyclePeople } from '../data/cycle1/hideCyclePeople';
import { expectNoSkippedChapters } from '../journey/expectNoSkippedChapters';
import { runInterestRepliesJourney } from '../journey/interestRepliesJourney';
import { installCursor } from '../support/installCursor';

test.afterAll(async () => {
  await hideCyclePeople();
});

test('Interest replies: reply nudge, polite decline and server actions', async ({ page, browser }) => {
  await page.context().addInitScript(installCursor);
  await runInterestRepliesJourney(page, browser);
  expectNoSkippedChapters();
});
