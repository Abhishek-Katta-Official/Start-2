import { expect, type Browser, type Page } from '@playwright/test';
import { cycle1Run } from '../data/cycle1/cycle1Run';
import { demoBrokers } from '../data/demoPeople';
import { seedDemoData } from '../data/seedDemoData';
import { choose, clickOn, goToSection, pointAt, press, typeInto } from '../support/human';
import { JourneyNarrator } from './JourneyNarrator';
import { openPartnerWindow } from './openPartnerWindow';
import { dataEntryUrl } from './portalUrl';
import { signInLikeAPerson } from './signInLikeAPerson';
import { signOutLikeAPerson } from './signOutLikeAPerson';

const suresh = demoBrokers[0];
const padma = demoBrokers[1];
const ownBranch = 'Hyderabad - Banjara Hills';
const otherBranch = 'Bengaluru - Jayanagar';
const consentGroup = 'Client agreed to the terms and signed the consent form *';

function watchIdentityRegistrations(page: Page) {
  const bodies: Record<string, unknown>[] = [];
  page.on('request', (request) => {
    if (request.method() === 'POST' && request.url().endsWith('/api/identity/users')) bodies.push(JSON.parse(request.postData() ?? '{}'));
  });
  return bodies;
}

async function showBranchChoices(page: Page, offered: string, withheld: string) {
  await clickOn(page, page.getByRole('combobox', { name: 'Branch', exact: true }).first());
  const dialog = page.getByRole('dialog').last();
  await pointAt(page, dialog.getByRole('radio', { name: offered }).first());
  await expect(dialog.getByRole('radio', { name: withheld })).toHaveCount(0);
  await clickOn(page, dialog.getByRole('radio', { name: offered }).first());
  if (await dialog.isVisible()) await clickOn(page, dialog.getByRole('button', { name: 'Done', exact: true }).last());
}

async function openRegister(page: Page) {
  await goToSection(page, 'Register');
  await expect(page.getByText('Register walk-in member').first()).toBeVisible();
}

async function sureshPreparesTheForm(page: Page, narrator: JourneyNarrator) {
  await page.goto(dataEntryUrl('/sign-in'));
  await narrator.chapter(page, 'Suresh signs in', `Suresh (matchmaker broker at the Hyderabad branch, ${suresh.phoneNumber}) opens the Bureau Workbench.`, () => signInLikeAPerson(page, suresh.phoneNumber));
  await narrator.chapter(page, 'Branches in his scope only', `The Branch choices come from Suresh's permissions: ${ownBranch} is chosen for him, and branches outside his scope, such as ${otherBranch}, are not offered.`, async () => {
    await openRegister(page);
    await showBranchChoices(page, ownBranch, otherBranch);
  });
  await narrator.chapter(page, 'Required details are checked', 'Pressing Register on an empty form names what is missing before anything is sent.', async () => {
    await press(page, 'Register and continue');
    await pointAt(page, page.getByText(/^Enter the phone/).first());
  });
}

async function fillClient(page: Page, phone: string) {
  await typeInto(page, 'Phone', phone);
  await typeInto(page, 'First name', 'Kavitha');
  await typeInto(page, 'Last name', 'Srinivasan');
  await typeInto(page, 'Date of birth (YYYY-MM-DD)', '1996-02-10');
  await choose(page, 'Gender', 'Female');
}

async function sureshRegistersKavitha(page: Page, narrator: JourneyNarrator, phone: string, sent: Record<string, unknown>[]) {
  await narrator.chapter(page, 'Client details', `Kavitha Srinivasan walks in. Suresh types her mobile (${phone}), name, date of birth and gender.`, () => fillClient(page, phone));
  await narrator.chapter(page, 'Matchmaker, source and consent', 'He assigns Lakshmi P., a matchmaker at this branch, keeps the source "Walk-in" and records that Kavitha signed the consent form.', async () => {
    await choose(page, 'Assign matchmaker *', 'Lakshmi P.');
    await choose(page, consentGroup, 'Yes');
  });
  await narrator.chapter(page, 'Register and open the member', 'Only the phone number goes to Identity; the branch and matchmaker go to the Member brick, which checks them against his scope. Her record opens.', async () => {
    await press(page, 'Register and continue');
    await expect(page).toHaveURL(/\/members\/[0-9a-f-]{36}/, { timeout: 30_000 });
    expect(sent.map((body) => Object.keys(body))).toEqual([['phoneNumber']]);
    await pointAt(page, page.getByText(/Kavitha/).first());
  });
  await narrator.chapter(page, 'No duplicate for the same phone', 'Registering the same mobile again creates nothing. The screen warns and offers the existing record instead.', async () => {
    await openRegister(page);
    await typeInto(page, 'Phone', phone);
    await typeInto(page, 'First name', 'Kavitha');
    await choose(page, 'Assign matchmaker *', 'Lakshmi P.');
    await choose(page, consentGroup, 'Yes');
    await press(page, 'Register and continue');
    await pointAt(page, page.getByText('This phone number already belongs to a member').first());
  });
  await narrator.chapter(page, 'Open the existing member', '"Open existing member" goes straight to Kavitha\'s record.', async () => {
    await press(page, 'Open existing member');
    await expect(page).toHaveURL(/\/members\/[0-9a-f-]{36}/, { timeout: 30_000 });
  });
}

async function padmaSeesHerBranch(browser: Browser, narrator: JourneyNarrator) {
  const partner = await openPartnerWindow(browser, 'walk-in-padma');
  await partner.page.goto(dataEntryUrl('/sign-in'));
  await narrator.chapter(partner.page, 'Padma at another branch', `A second window: Padma (branch staff in Bengaluru, ${padma.phoneNumber}) signs in.`, () => signInLikeAPerson(partner.page, padma.phoneNumber));
  await narrator.chapter(partner.page, 'Her own branch only', `Padma's Register screen offers ${otherBranch} and not Hyderabad: each person registers walk-ins only where they work.`, async () => {
    await openRegister(partner.page);
    await showBranchChoices(partner.page, otherBranch, ownBranch);
  });
  await narrator.chapter(partner.page, 'Padma signs out', 'Account → Security → Sign out ends her session.', () => signOutLikeAPerson(partner.page));
  await partner.context.close();
}

export async function runWalkInJourney(page: Page, browser: Browser) {
  await seedDemoData(() => undefined);
  const phone = cycle1Run.nextPhone();
  const sent = watchIdentityRegistrations(page);
  const narrator = new JourneyNarrator('Data Entry Portal · walk-in registration', 12);
  await sureshPreparesTheForm(page, narrator);
  await sureshRegistersKavitha(page, narrator, phone, sent);
  await padmaSeesHerBranch(browser, narrator);
  await page.bringToFront();
  await narrator.chapter(page, 'Suresh signs out', 'Account → Security → Sign out ends his session.', () => signOutLikeAPerson(page));
}
