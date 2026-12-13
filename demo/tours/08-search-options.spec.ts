import { test } from '@playwright/test';
import { hideCyclePeople } from '../data/cycle1/hideCyclePeople';
import { expectNoSkippedChapters } from '../journey/expectNoSkippedChapters';
import { runSearchOptionsJourney } from '../journey/searchOptionsJourney';
import { installCursor } from '../support/installCursor';

test.afterAll(async () => {
  await hideCyclePeople();
});

test('Search options: gender lock, contacted profiles and recent activity', async ({ page }) => {
  await page.context().addInitScript(installCursor);
  await runSearchOptionsJourney(page);
  expectNoSkippedChapters();
});
