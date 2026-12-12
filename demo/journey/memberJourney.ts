import { expect, type Browser, type Page } from '@playwright/test';
import { demoSettings } from '../support/demoSettings';
import { button, choose, clickOn, goToSection, openTab, pointAt, press, pressInCard, typeInto } from '../support/human';
import { brokerApprovesProfile } from './brokerApprovesProfile';
import { JourneyNarrator } from './JourneyNarrator';
import { journeyPerson as person } from './journeyPerson';
import { acceptInterestFrom, readProfileNumber, replyInChatWith } from './partnerActions';
import { signInLikeAPerson } from './signInLikeAPerson';
import { signOutLikeAPerson } from './signOutLikeAPerson';
import { wizardSteps } from './wizardSteps';

const publicUrl = (path: string) => new URL(path, demoSettings.portalUrls.public).toString();

async function exploreAsGuest(page: Page, narrator: JourneyNarrator) {
  await page.goto(publicUrl('/'));
  await narrator.chapter(page, 'Arrive as a guest', 'Ravi opens Matrimony Premium. Guests can browse Discover and the plans before signing in.', async () => {
    await pointAt(page, page.getByRole('link', { name: 'Discover', exact: true }).first());
    await page.mouse.wheel(0, 400);
  });
  await narrator.chapter(page, 'Compare plans', 'Published plans with their prices and features. "On request" plans are bureau services.', () => goToSection(page, 'Plans'));
}

async function signInAndStart(page: Page, narrator: JourneyNarrator) {
  await narrator.chapter(page, 'Sign in with a mobile code', `Ravi types his number (${person.phone}). In Development the code is shown on screen, as an SMS would carry it.`, async () => {
    await page.goto(publicUrl('/sign-in'));
    await signInLikeAPerson(page, person.phone);
  });
  await narrator.chapter(page, 'Who is this profile for?', 'Ravi creates his own profile and accepts the terms and privacy policy (consent is recorded).', async () => {
    await choose(page, 'Profile for', 'Myself');
    await choose(page, 'Consent (terms and privacy are required) *', 'I Accept The Terms', 'I Accept The Privacy Policy');
    await press(page, 'Start my profile');
  });
}

async function buildProfile(page: Page, narrator: JourneyNarrator) {
  for (const step of wizardSteps) await narrator.chapter(page, step.title, step.narration, () => step.fill(page));
}

async function reviewPublishedProfile(page: Page, narrator: JourneyNarrator) {
  await page.bringToFront();
  await narrator.chapter(page, 'Profile published', 'Back on Ravi\'s screen: the broker\'s approval published his profile, so others can now find him.', async () => {
    await goToSection(page, 'Profile');
    await page.reload();
    await expect(page.getByText(/Published/i).first()).toBeVisible({ timeout: 30_000 });
  });
  await narrator.chapter(page, 'Partner preferences', 'The preferences from the wizard are an active, versioned set used by Search and Matching.', () => goToSection(page, 'Preferences'));
  await narrator.chapter(page, 'Onboarding progress', 'Every onboarding step is tracked from registration to publication.', () => goToSection(page, 'Onboarding'));
}

async function buyPlan(page: Page, narrator: JourneyNarrator) {
  await narrator.chapter(page, 'Choose Premium', 'Premium unlocks more interests per day and chat.', async () => {
    await goToSection(page, 'Plans');
    await press(page, /^Choose Premium$/i);
  });
  await narrator.chapter(page, 'Pay at checkout', 'The Simulated gateway captures the order at once; the subscription activates when Payment confirms it.', async () => {
    await press(page, /^Pay /);
    await expect(page.getByText(/paid|success|active/i).first()).toBeVisible({ timeout: 60_000 });
  });
  await narrator.chapter(page, 'Payment history', 'The order appears with its PAY- number and Paid status.', () => goToSection(page, 'Payments'));
}

async function searchAndConnect(page: Page, narrator: JourneyNarrator) {
  const partner = await readProfileNumber(person.partner.phone);
  const shortlisted = await readProfileNumber(person.shortlisted.phone);
  await narrator.chapter(page, 'Search for a partner', 'Ravi sorts by "Recently joined" and filters by city. Values inside one filter widen the search; different filters narrow it.', async () => {
    await goToSection(page, 'Search');
    await choose(page, 'Sort by *', 'Recently Joined');
    await typeInto(page, 'City', 'Hyderabad');
    await press(page, 'Search');
    await pointAt(page, page.getByText(partner).first());
  });
  await narrator.chapter(page, 'Shortlist a profile', `Ravi saves ${person.shortlisted.name} (${shortlisted}) to his private shortlist to compare later.`, () => pressInCard(page, shortlisted, 'Shortlist'));
  await narrator.chapter(page, 'Send an interest', `Ravi sends ${person.partner.name} (${partner}) an interest with a short message.`, async () => {
    await pressInCard(page, partner, 'Send interest');
    await typeInto(page, 'Message', `Hello ${person.partner.name}, I liked your profile. Our families share similar values. Would you like to connect?`);
    await pressInCard(page, 'Send an interest', 'Send interest');
  });
  await narrator.chapter(page, 'View her profile', `Only the details ${person.partner.name} chose to share are shown; contact details stay hidden.`, () => pressInCard(page, partner, 'View profile'));
  await narrator.chapter(page, 'Daily matches', 'Recommendations with a compatibility score and a "Why?" explanation.', async () => {
    await goToSection(page, 'Matches');
    await clickOn(page, button(page, 'Why?'));
  });
}

async function connectAndChat(page: Page, narrator: JourneyNarrator) {
  await narrator.chapter(page, `${person.partner.name} accepts`, `On her own phone, ${person.partner.name} accepts Ravi's interest. The Interests screen shows the connection.`, async () => {
    await acceptInterestFrom(person.partner.phone, person.phone);
    await goToSection(page, 'Interests');
    await choose(page, 'Show', 'Sent');
  });
  await narrator.chapter(page, 'Start a chat', 'Connected members on a chat-enabled plan can talk. Ravi opens the conversation and writes.', async () => {
    await goToSection(page, 'Chat');
    await press(page, 'Start chat');
    await typeInto(page, 'Message', `Hi ${person.partner.name}! Thank you for accepting. When would be a good time to talk?`);
    await press(page, 'Send');
  });
  await narrator.chapter(page, `${person.partner.name} replies`, 'Her reply arrives in the thread (the screen polls for new messages).', async () => {
    await replyInChatWith(person.partner.phone, person.phone, 'Hi Ravi! Lovely to hear from you. This weekend works for me.');
    await expect(page.getByText(/This weekend works for me/).first()).toBeVisible({ timeout: 45_000 });
  });
}

async function manageAndSignOut(page: Page, narrator: JourneyNarrator) {
  await narrator.chapter(page, 'Shortlists', 'Named private lists with notes, tags, reminders and comparison.', () => goToSection(page, 'Shortlists'));
  await narrator.chapter(page, 'Memberships', 'Accounts this login manages, such as a son or daughter\'s profile.', () => goToSection(page, 'Memberships'));
  await narrator.chapter(page, 'Marriage bureau', 'Path B: Ravi could add the assisted bureau service and get a matchmaker.', () => page.goto(publicUrl('/bureau')).then(() => undefined));
  await narrator.chapter(page, 'Account and security', 'Profile details, contacts, password and the devices where Ravi is signed in.', async () => {
    await goToSection(page, 'Account');
    for (const tab of ['Contacts', 'Security', 'Sessions', 'My account']) await openTab(page, tab);
  });
  await narrator.chapter(page, 'Sign out', 'Sign-out revokes the session immediately and returns to Discover.', () => signOutLikeAPerson(page));
}

export async function runMemberJourney(page: Page, browser: Browser) {
  const narrator = new JourneyNarrator('Public Portal · member journey', 32);
  await exploreAsGuest(page, narrator);
  await signInAndStart(page, narrator);
  await buildProfile(page, narrator);
  await brokerApprovesProfile(browser);
  await reviewPublishedProfile(page, narrator);
  await buyPlan(page, narrator);
  await searchAndConnect(page, narrator);
  await connectAndChat(page, narrator);
  await manageAndSignOut(page, narrator);
}
