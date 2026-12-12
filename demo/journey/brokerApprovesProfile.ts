import type { Browser } from '@playwright/test';
import { demoSettings } from '../support/demoSettings';
import { goToSection, pressInCard } from '../support/human';
import { installCursor } from '../support/installCursor';
import { JourneyNarrator } from './JourneyNarrator';
import { journeyPerson } from './journeyPerson';
import { signInLikeAPerson } from './signInLikeAPerson';
import { signOutLikeAPerson } from './signOutLikeAPerson';

export async function brokerApprovesProfile(browser: Browser) {
  const context = await browser.newContext({ viewport: { width: 1440, height: 900 }, recordVideo: { dir: 'demo/results/broker-video' } });
  await context.addInitScript(installCursor);
  const page = await context.newPage();
  const narrator = new JourneyNarrator('Data Entry Portal · broker', 3);
  await page.goto(new URL('/sign-in', demoSettings.portalUrls.dataEntry).toString());
  await narrator.chapter(page, 'Broker signs in', `Suresh (matchmaker broker, ${demoSettings.brokerPhone}) opens the Bureau Workbench.`, () => signInLikeAPerson(page, demoSettings.brokerPhone));
  await narrator.chapter(page, 'Verify and approve Ravi', 'The verification queue lists submitted profiles. Approving publishes Ravi\'s profile.', async () => {
    await goToSection(page, 'Verification');
    await pressInCard(page, journeyPerson.displayName, 'Approve');
  });
  await narrator.chapter(page, 'Broker signs out', 'Account → Security → Sign out ends the session at once.', () => signOutLikeAPerson(page));
  await context.close();
}
