import { expect, type Page } from '@playwright/test';
import { branchCode, branchName, createBranchCast, harini, staffTheNewBranch, vimala } from '../data/cycle5/branchCast';
import { lakshmi } from '../data/qa/qaMatchmaker';
import { demoSettings } from '../support/demoSettings';
import { button, choose, clickOn, goToSection, openTab, pointAt, press, typeInto } from '../support/human';
import { JourneyNarrator } from './JourneyNarrator';
import { dataEntryUrl, publicUrl } from './portalUrl';
import { signInLikeAPerson } from './signInLikeAPerson';
import { signOutLikeAPerson } from './signOutLikeAPerson';

type Cast = Awaited<ReturnType<typeof createBranchCast>>;

async function theBureauOpensABranch(page: Page, narrator: JourneyNarrator) {
  await page.goto(dataEntryUrl('/sign-in'));
  await narrator.chapter(page, 'The administrator signs in', 'Families in Warangal ask for a branch nearby. The administrator adds one.', () => signInLikeAPerson(page, demoSettings.platformAdminPhone));
  await narrator.chapter(page, 'A new branch', 'Each branch has its own code, address and phone. It starts as a draft, so members do not see it yet.', async () => {
    await goToSection(page, 'Branches');
    await press(page, 'Add branch');
    await typeInto(page, 'Branch code', branchCode);
    await typeInto(page, 'Branch name', branchName);
    await typeInto(page, 'City', 'Warangal');
    await typeInto(page, 'Address', '6-1-20 Nakkalagutta, Hanamkonda');
    await typeInto(page, 'Phone', '+91 870 245 0000');
    await clickOn(page, page.getByRole('button', { name: /^\s*Add branch\s*$/ }).last());
    await pointAt(page, page.getByText('Draft', { exact: true }).first());
  });
  await narrator.chapter(page, 'Opening hours', 'Hours are set for several days at once, and Sankranti is marked as closed.', async () => {
    await openTab(page, 'Opening hours');
    await choose(page, 'Days', 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday');
    await press(page, 'Add hours');
    await typeInto(page, 'Date', '2027-01-14');
    await typeInto(page, 'Why', 'Sankranti');
    await press(page, 'Add closed date');
    await press(page, 'Save hours');
    await expect(button(page, 'Save hours')).toBeEnabled();
  });
  await narrator.chapter(page, 'The branch opens', 'One press, and members can find it.', async () => {
    await openTab(page, 'Details');
    await press(page, 'Open branch');
    await pointAt(page, page.getByText('Active', { exact: true }).first());
  });
  await signOutLikeAPerson(page);
}

async function theMatchmakerAsks(page: Page, narrator: JourneyNarrator, cast: Cast) {
  await page.goto(dataEntryUrl('/sign-in'));
  await narrator.chapter(page, 'Lakshmi signs in', `${lakshmi.name} looks after Sahithi Rao at the Hyderabad branch.`, () => signInLikeAPerson(page, lakshmi.phone));
  await narrator.chapter(page, 'She asks to move a member', 'She thinks Sahithi is better served in Warangal. She cannot move her; she can only ask, with a reason Sahithi will read.', async () => {
    await page.goto(dataEntryUrl(`/memberships/${cast.membershipId}`));
    await openTab(page, 'Bureau');
    await choose(page, 'New branch', branchName);
    await typeInto(page, 'Reason', 'Your parents have moved to Warangal');
    await press(page, 'Ask to move');
    await pointAt(page, page.getByText(/was asked to take over this member/).first());
  });
  await signOutLikeAPerson(page);
}

async function theMemberStays(page: Page, narrator: JourneyNarrator, cast: Cast) {
  await page.goto(publicUrl('/sign-in'));
  await narrator.chapter(page, 'Sahithi signs in', 'She has a message about her branch.', () => signInLikeAPerson(page, cast.sahithi.phone));
  await narrator.chapter(page, 'She decides', 'The page says who asks, why, and what would change. She wants to keep Lakshmi, so she stays.', async () => {
    await goToSection(page, 'Memberships');
    await press(page, 'Branches');
    await pointAt(page, page.getByText('Your parents have moved to Warangal').first());
    await press(page, /^\s*Stay at/);
    await pointAt(page, page.getByText(/^You stay at/).first());
  });
  await narrator.chapter(page, 'Find a branch', 'She looks up the new branch for her cousin: when it opens, which days it is closed, and the number to call.', async () => {
    await choose(page, 'City', 'Warangal');
    await pointAt(page, page.getByText(branchName).first());
    await pointAt(page, page.getByText(/^Closed on 14 Jan/).first());
  });
  await signOutLikeAPerson(page);
}

async function theNewBranchWorks(page: Page, narrator: JourneyNarrator) {
  await page.goto(dataEntryUrl('/sign-in'));
  await narrator.chapter(page, 'Vimala signs in', 'She runs the new Warangal branch and sees only that branch.', () => signInLikeAPerson(page, vimala.phone));
  await narrator.chapter(page, 'She adds a matchmaker', 'Harini already has access to the branch. Now members can choose her too.', async () => {
    await goToSection(page, 'Branches');
    await clickOn(page, page.getByText(new RegExp(branchName)).first());
    await openTab(page, 'People');
    await choose(page, 'Person', harini.name);
    await typeInto(page, 'Languages', 'Telugu, Urdu');
    await typeInto(page, 'Years of experience', '8');
    await press(page, 'Add matchmaker');
    await pointAt(page, page.getByText(/Telugu, Urdu · 8 years/).first());
  });
  await narrator.chapter(page, 'She accepts Karthik', 'Karthik lives in Warangal, and his move is waiting. Only now does he change branch.', async () => {
    await goToSection(page, 'Branches');
    await press(page, /move to look at/);
    await press(page, 'Accept member');
    await openTab(page, 'All moves');
    await pointAt(page, page.getByText('Done', { exact: true }).first());
  });
  await narrator.chapter(page, 'Nothing is hidden', 'The history of the branch shows every change, who made it and when.', async () => {
    await press(page, 'Back to branches');
    await clickOn(page, page.getByText(new RegExp(branchName)).first());
    await openTab(page, 'History');
    await pointAt(page, page.getByText('What happened').first());
  });
  await signOutLikeAPerson(page);
}

export async function runBranchJourney(page: Page) {
  const cast = await createBranchCast();
  const narrator = new JourneyNarrator('Branches that are run properly', 13);
  await theBureauOpensABranch(page, narrator);
  await staffTheNewBranch(cast);
  await theMatchmakerAsks(page, narrator, cast);
  await theMemberStays(page, narrator, cast);
  await theNewBranchWorks(page, narrator);
}
