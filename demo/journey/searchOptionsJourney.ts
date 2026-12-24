import { expect, type Page } from '@playwright/test';
import { waitUntilFound } from '../data/cycle1/cycleSearch';
import { candidateButton } from '../support/candidateButton';
import { createSearchOptionsCast } from '../data/cycle1/searchOptionsCast';
import { choose, goToSection, pointAt, press, typeInto } from '../support/human';
import { JourneyNarrator } from './JourneyNarrator';
import { publicUrl } from './portalUrl';
import { signInLikeAPerson } from './signInLikeAPerson';
import { signOutLikeAPerson } from './signOutLikeAPerson';

type Cast = Awaited<ReturnType<typeof createSearchOptionsCast>>;

const activeThisWeek = { filters: [{ fieldCode: 'ACTIVITY_LAST_ACTIVE', values: ['7'] }] };

async function prepareSearchIndex(cast: Cast) {
  await waitUntilFound(cast.vivek, cast.bhavya);
  await waitUntilFound(cast.vivek, cast.charitha, { excludeContacted: false });
  await waitUntilFound(cast.vivek, cast.ananya, activeThisWeek);
}

async function vivekSearches(page: Page, narrator: JourneyNarrator, cast: Cast) {
  await page.goto(publicUrl('/sign-in'));
  await narrator.chapter(page, 'Vivek signs in', `Vivek Chowdary (${cast.vivek.profileNumber}) signs in to look for a bride.`, () => signInLikeAPerson(page, cast.vivek.phone));
  await narrator.chapter(page, 'Gender is set from his profile', 'Search shows "Gender: Female (read-only)". Members always search the opposite gender; nobody can change it, not even a matchmaker searching for him.', async () => {
    await goToSection(page, 'Search');
    await pointAt(page, page.getByText('Gender: Female (read-only)').first());
  });
  await narrator.chapter(page, 'Only brides in the results', `He searches ${cast.city}, newest first. Sanjay Kumar lives there too, but grooms never appear.`, async () => {
    await choose(page, 'Sort by *', 'Recently joined');
    await typeInto(page, 'City', cast.city);
    await press(page, 'Search');
    await pointAt(page, page.getByText(cast.ananya.profileNumber).first());
    await pointAt(page, page.getByText(/Gender: Female \(from your profile\)/).first());
    await expect(page.getByText(cast.sanjay.profileNumber)).toHaveCount(0);
  });
}

async function vivekManagesContacted(page: Page, narrator: JourneyNarrator, cast: Cast) {
  await narrator.chapter(page, 'Contacted profiles are hidden', 'Vivek sent Charitha Naidu an interest yesterday, so she is hidden by default. Sent, received and declined interests count; withdrawn ones do not.', async () => {
    await pointAt(page, page.getByText("Profiles you've already contacted are hidden").first());
    await expect(page.getByText(cast.charitha.profileNumber)).toHaveCount(0);
  });
  await narrator.chapter(page, 'Show contacted profiles', 'Choosing "Show" brings Charitha back, marked as already contacted.', async () => {
    await choose(page, "Profiles you've already contacted", 'Show');
    await press(page, 'Search');
    await pointAt(page, page.getByText(cast.charitha.profileNumber).first());
    await expect(page.getByText("Profiles you've already contacted are hidden")).toHaveCount(0);
  });
}

async function vivekFiltersByActivity(page: Page, narrator: JourneyNarrator, cast: Cast) {
  await narrator.chapter(page, 'Active this week', '"Recently active: This week" keeps members active in the last 7 days. Ananya shares her last seen with members, so her card shows the badge.', async () => {
    await choose(page, "Profiles you've already contacted", 'Hide');
    await choose(page, 'Recently active', 'This week');
    await press(page, 'Search');
    await pointAt(page, page.getByText(cast.ananya.profileNumber).first());
    await pointAt(page, page.getByText('Active this week').first());
  });
  await narrator.chapter(page, 'Private activity stays private', 'Bhavya Reddy is active too, but she shares her last seen with nobody, so the activity filter never reveals her. Only a band is shown, never a time.', async () => {
    await expect(page.getByText(cast.bhavya.profileNumber)).toHaveCount(0);
    await pointAt(page, candidateButton(page, cast.ananya.profileNumber, 'Send interest'));
  });
  await narrator.chapter(page, 'Active this month', '"This month" widens the window to 30 days; the same privacy rule applies.', async () => {
    await choose(page, 'Recently active', 'This month');
    await press(page, 'Search');
    await pointAt(page, page.getByText(cast.ananya.profileNumber).first());
    await expect(page.getByText(cast.bhavya.profileNumber)).toHaveCount(0);
  });
  await narrator.chapter(page, 'Advanced search keeps the lock', 'Switching to Advanced adds more filters, and the gender stays read-only.', async () => {
    await choose(page, 'Search with *', 'Advanced');
    await pointAt(page, page.getByText('Gender: Female (read-only)').first());
  });
  await narrator.chapter(page, 'Vivek signs out', 'Account → Security → Sign out ends his session.', () => signOutLikeAPerson(page));
}

export async function runSearchOptionsJourney(page: Page) {
  const cast = await createSearchOptionsCast();
  await prepareSearchIndex(cast);
  const narrator = new JourneyNarrator('Public Portal · search options', 10);
  await vivekSearches(page, narrator, cast);
  await vivekManagesContacted(page, narrator, cast);
  await vivekFiltersByActivity(page, narrator, cast);
}
