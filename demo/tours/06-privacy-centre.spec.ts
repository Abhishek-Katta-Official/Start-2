import { test } from '@playwright/test';
import { hideCyclePeople } from '../data/cycle1/hideCyclePeople';
import { expectNoSkippedChapters } from '../journey/expectNoSkippedChapters';
import { runPrivacyCentreJourney } from '../journey/privacyCentreJourney';
import { installCursor } from '../support/installCursor';

test.afterAll(async () => {
  await hideCyclePeople();
});

test('Privacy centre: visibility, blocked members and consents', async ({ page }) => {
  await page.context().addInitScript(installCursor);
  await runPrivacyCentreJourney(page);
  expectNoSkippedChapters();
});
