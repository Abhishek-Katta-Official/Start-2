import { test } from '@playwright/test';
import { hideCyclePeople } from '../data/cycle1/hideCyclePeople';
import { expectNoSkippedChapters } from '../journey/expectNoSkippedChapters';
import { runVerificationJourney } from '../journey/verificationJourney';
import { installCursor } from '../support/installCursor';

test.afterAll(async () => {
  await hideCyclePeople();
});

test('Checked details: consent, document, review, search and a check that ends', async ({ page, browser }) => {
  await page.context().addInitScript(installCursor);
  await runVerificationJourney(page, browser);
  expectNoSkippedChapters();
});
