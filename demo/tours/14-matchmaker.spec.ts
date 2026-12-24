import { test } from '@playwright/test';
import { hideCyclePeople } from '../data/cycle1/hideCyclePeople';
import { expectNoSkippedChapters } from '../journey/expectNoSkippedChapters';
import { runMatchmakerJourney } from '../journey/matchmakerJourney';
import { installCursor } from '../support/installCursor';

test.afterAll(async () => {
  await hideCyclePeople();
});

test('Matchmaker service: proposal, permission, an interest in her name, and permission taken back', async ({ page, browser }) => {
  await page.context().addInitScript(installCursor);
  await runMatchmakerJourney(page, browser);
  expectNoSkippedChapters();
});
