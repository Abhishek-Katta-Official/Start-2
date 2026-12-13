import { test } from '@playwright/test';
import { expectNoSkippedChapters } from '../journey/expectNoSkippedChapters';
import { runWalkInJourney } from '../journey/walkInJourney';
import { installCursor } from '../support/installCursor';

test('Walk-in registration: branch scope, phone-only identity and duplicates', async ({ page, browser }) => {
  await page.context().addInitScript(installCursor);
  await runWalkInJourney(page, browser);
  expectNoSkippedChapters();
});
