import { expect, type Browser, type Page } from '@playwright/test';
import { waitUntilFound } from '../data/cycle1/cycleSearch';
import { createVerificationCast } from '../data/cycle3/verificationCast';
import { okApi } from '../data/qa/rawApi';
import { demoSettings } from '../support/demoSettings';
import { button, choose, chooseInCardMenu, clickOn, goToSection, openTab, pointAt, press, typeInto } from '../support/human';
import { JourneyNarrator } from './JourneyNarrator';
import { openPartnerWindow } from './openPartnerWindow';
import { dataEntryUrl, publicUrl } from './portalUrl';
import { signInLikeAPerson } from './signInLikeAPerson';
import { signOutLikeAPerson } from './signOutLikeAPerson';

type Cast = Awaited<ReturnType<typeof createVerificationCast>>;

async function chooseCertificate(page: Page, cast: Cast) {
  const [chooser] = await Promise.all([page.waitForEvent('filechooser'), press(page, 'Choose a document')]);
  await chooser.setFiles({ name: 'degree.png', mimeType: 'image/png', buffer: cast.certificate });
  await pointAt(page, page.getByText('degree.png').first());
}

async function ananyaAsksForACheck(page: Page, narrator: JourneyNarrator, cast: Cast) {
  await page.goto(publicUrl('/sign-in'));
  await narrator.chapter(page, 'Ananya signs in', `Ananya Rao (${cast.ananya.profileNumber}) signs in with the code sent to her mobile.`, () => signInLikeAPerson(page, cast.ananya.phone));
  await narrator.chapter(page, 'What can be checked', 'The verification page offers three checks: age, education and job. Each one is free to ask for and none is required.', async () => {
    await goToSection(page, 'Verification');
    await pointAt(page, button(page, 'Get this checked: Education'));
  });
  await narrator.chapter(page, 'Consent comes first', 'She reads who opens her document, why, and when it is deleted. Nothing can be uploaded until she agrees.', async () => {
    await press(page, 'Get this checked: Education');
    await expect(button(page, 'Agree and continue')).toBeDisabled();
    await clickOn(page, page.getByRole('switch', { name: 'Agree to the education check', exact: true }));
    await press(page, 'Agree and continue');
  });
  await narrator.chapter(page, 'Her certificate goes to review', 'She adds her degree certificate (a sample made for this demo) and sends it. Other members see nothing yet.', async () => {
    await chooseCertificate(page, cast);
    await press(page, 'Send for review');
    await pointAt(page, page.getByText('Waiting for review').first());
  });
}

async function staffOpenTheCheck(staff: Page, narrator: JourneyNarrator, cast: Cast) {
  await staff.goto(dataEntryUrl('/sign-in'));
  await narrator.chapter(staff, 'Staff open the review desk', 'In a second window a platform administrator signs in to the Data Entry Portal. Ananya belongs to no bureau, so only platform staff may review her.', () => signInLikeAPerson(staff, demoSettings.platformAdminPhone));
  await narrator.chapter(staff, 'Checks waiting', 'Verification → Checks lists the requests, oldest first. The reviewer opens Ananya and starts the review.', async () => {
    await goToSection(staff, 'Verification');
    await openTab(staff, 'Checks');
    await clickOn(staff, staff.getByText(cast.ananya.displayName).first());
    await press(staff, 'Start review');
  });
  await narrator.chapter(staff, 'No decision without looking', 'Saving a decision is refused until every document has been opened.', async () => {
    await press(staff, 'Save decision');
    await pointAt(staff, staff.getByText(/open every document/i).first());
  });
}

async function staffDecide(staff: Page, narrator: JourneyNarrator) {
  await narrator.chapter(staff, 'The document opens privately', 'The certificate opens in its own tab, only for the person doing this review. The button then says it was opened.', async () => {
    const [document] = await Promise.all([staff.context().waitForEvent('page'), press(staff, 'Open degree.png')]);
    await document.waitForTimeout(demoSettings.dwellMs);
    await document.close();
    await pointAt(staff, button(staff, 'Open degree.png (opened)'));
  });
  await narrator.chapter(staff, 'Approved, with a full record', 'The reviewer approves. The history keeps who opened the document and who decided.', async () => {
    await press(staff, 'Save decision');
    await pointAt(staff, staff.getByText('Opened a document').first());
  });
  await narrator.chapter(staff, 'Staff sign out', 'The document itself is deleted 30 days after the decision.', () => signOutLikeAPerson(staff));
}

async function rohanSearches(viewer: Page, narrator: JourneyNarrator, cast: Cast) {
  await waitUntilFound(cast.rohan, cast.ananya);
  await viewer.goto(publicUrl('/sign-in'));
  await narrator.chapter(viewer, 'Rohan signs in', 'A third window: Rohan Desai is looking for a bride in the same city.', () => signInLikeAPerson(viewer, cast.rohan.phone));
  await narrator.chapter(viewer, 'Search by checked details', `He picks "Education checked" in ${cast.city}. Ananya is listed; Bhavana, who has not had a check, is not.`, async () => {
    await goToSection(viewer, 'Search');
    await choose(viewer, 'Sort by', 'Recently joined');
    await typeInto(viewer, 'City', cast.city);
    await choose(viewer, 'Checked details', 'Education checked');
    await press(viewer, 'Search');
    await pointAt(viewer, viewer.getByText(cast.ananya.profileNumber).first());
    await expect(viewer.getByText(cast.bhavana.profileNumber)).toHaveCount(0);
  });
  await narrator.chapter(viewer, 'What was checked, and what was not', 'Her profile says what was compared, when, and what it does not prove. There is no bare "Verified" tick.', async () => {
    await chooseInCardMenu(viewer, cast.ananya.firstName, 'View profile');
    await pointAt(viewer, viewer.getByText(/We did not contact the institution/).first());
  });
}

async function checkEndsWithTheDetail(page: Page, viewer: Page, narrator: JourneyNarrator, cast: Cast) {
  await page.bringToFront();
  await narrator.chapter(page, 'Changing the detail ends the check', 'Ananya changes her education to PhD (saved through the API for this demo). The old check no longer fits, so it ends and she may ask again.', async () => {
    const token = await cast.ananya.token();
    const { career } = await okApi('profiles/me', { token });
    await okApi('profiles/me/career', { method: 'PUT', token, body: { ...career, highestEducation: 'PhD' } });
    await expect.poll(async () => (await okApi(`profiles/${cast.ananya.profileId}/view`, { token: await cast.rohan.token() })).verifiedDetails.length, { timeout: 20_000 }).toBe(0);
    await page.reload();
    await pointAt(page, page.getByText(/This detail changed on the profile/).first());
    await pointAt(page, button(page, 'Check again: Education'));
  });
  await viewer.bringToFront();
  await narrator.chapter(viewer, 'The badge is gone', 'On Rohan\'s screen the profile no longer claims a check.', async () => {
    await viewer.reload();
    await pointAt(viewer, viewer.getByText(/PhD/).first());
    await expect(viewer.getByText('Education checked')).toHaveCount(0);
    await pointAt(viewer, viewer.getByText('No detail on this profile has been compared with a document.').first());
  });
  await narrator.chapter(viewer, 'Rohan signs out', 'Account → Security → Sign out ends his session.', () => signOutLikeAPerson(viewer));
}

export async function runVerificationJourney(page: Page, browser: Browser) {
  const cast = await createVerificationCast(browser);
  const narrator = new JourneyNarrator('Checked details', 17);
  const staff = await openPartnerWindow(browser, 'verification-staff');
  const viewer = await openPartnerWindow(browser, 'verification-rohan');
  await ananyaAsksForACheck(page, narrator, cast);
  await staffOpenTheCheck(staff.page, narrator, cast);
  await staffDecide(staff.page, narrator);
  await rohanSearches(viewer.page, narrator, cast);
  await checkEndsWithTheDetail(page, viewer.page, narrator, cast);
  await narrator.chapter(page, 'Ananya signs out', 'Her session ends and the portal forgets what it had loaded.', () => signOutLikeAPerson(page));
  await Promise.all([staff.context.close(), viewer.context.close()]);
}
