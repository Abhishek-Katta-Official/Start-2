import { test } from '@playwright/test';
import { runMemberJourney } from '../journey/memberJourney';
import { installCursor } from '../support/installCursor';

test('Member journey: sign in to sign out, every option, with the mouse', async ({ page, browser }) => {
  await page.context().addInitScript(installCursor);
  await runMemberJourney(page, browser);
});
