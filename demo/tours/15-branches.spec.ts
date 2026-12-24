import { test } from '@playwright/test';
import { hideCyclePeople } from '../data/cycle1/hideCyclePeople';
import { pauseTheNewBranch } from '../data/cycle5/branchCast';
import { runBranchJourney } from '../journey/branchJourney';
import { expectNoSkippedChapters } from '../journey/expectNoSkippedChapters';
import { installCursor } from '../support/installCursor';

test.afterAll(async () => {
  await pauseTheNewBranch();
  await hideCyclePeople();
});

test('Branches: open one, ask for a move, stay, accept, and keep a history', async ({ page }) => {
  await page.context().addInitScript(installCursor);
  await runBranchJourney(page);
  expectNoSkippedChapters();
});
