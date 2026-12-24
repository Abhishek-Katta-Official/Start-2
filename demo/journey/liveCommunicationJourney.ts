import { expect, type Browser, type Page } from '@playwright/test';
import { createLiveCommunicationCast } from '../data/cycle2/liveCommunicationCast';
import { sendInterest } from '../data/qa/qaInterests';
import { choose, clickOn, field, goToSection, pointAt, press, typeInto } from '../support/human';
import { JourneyNarrator } from './JourneyNarrator';
import { openPartnerWindow } from './openPartnerWindow';
import { publicUrl } from './portalUrl';
import { signInLikeAPerson } from './signInLikeAPerson';
import { signOutLikeAPerson } from './signOutLikeAPerson';

type Cast = Awaited<ReturnType<typeof createLiveCommunicationCast>>;

const bell = (page: Page) => page.getByRole('button', { name: /^Notifications/ }).first();
const unreadBell = (page: Page) => page.getByRole('button', { name: /^Notifications, \d+ unread/ }).first();

async function nityaMeetsTheBell(page: Page, narrator: JourneyNarrator, cast: Cast) {
  await page.goto(publicUrl('/sign-in'));
  await narrator.chapter(page, 'Nitya signs in', 'Nitya\'s profile was approved a moment ago. The bell at the top already has news for her.', async () => {
    await signInLikeAPerson(page, cast.nitya.phone);
    await pointAt(page, unreadBell(page));
  });
  await narrator.chapter(page, 'Your profile is live', 'The notification centre keeps every alert. The approval arrived without anyone calling her.', async () => {
    await clickOn(page, bell(page));
    await pointAt(page, page.getByText('Your profile is live').first());
    await press(page, 'Mark all read');
    await expect(page.getByText('Nothing unread')).toBeVisible();
  });
  await narrator.chapter(page, 'An interest arrives live', 'Rohit sends an interest from his phone. The bell rises on Nitya\'s open screen, with no reload.', async () => {
    await goToSection(page, 'Matches');
    await sendInterest(cast.rohit, cast.nitya, 'Namaste Nitya, your profile made me smile.');
    await pointAt(page, unreadBell(page));
  });
  await narrator.chapter(page, 'Two interests, one alert', 'Manoj writes as well. Similar alerts are grouped, so her phone does not buzz again and again.', async () => {
    await sendInterest(cast.manoj, cast.nitya, 'Namaste Nitya, I would like to know you better.');
    await clickOn(page, bell(page));
    await pointAt(page, page.getByText('You have 2 new interests').first());
  });
}

async function nityaAccepts(page: Page, narrator: JourneyNarrator, cast: Cast) {
  await narrator.chapter(page, 'Straight to the right screen', 'Opening the alert marks it read and lands on Interests. She accepts Rohit.', async () => {
    await clickOn(page, page.getByText('You have 2 new interests').first());
    await clickOn(page, page.getByRole('button', { name: new RegExp(`^Accept: ${cast.rohit.firstName}`) }).first());
    await expect(page.getByRole('button', { name: new RegExp(`^Accept: ${cast.rohit.firstName}`) })).toHaveCount(0, { timeout: 20_000 });
  });
}

async function rohitOpensTheChat(partner: Page, narrator: JourneyNarrator, cast: Cast) {
  await partner.bringToFront();
  await partner.goto(publicUrl('/sign-in'));
  await narrator.chapter(partner, 'Rohit hears the good news', 'On Rohit\'s screen the bell shows that his interest was accepted.', async () => {
    await signInLikeAPerson(partner, cast.rohit.phone);
    await clickOn(partner, unreadBell(partner));
    await pointAt(partner, partner.getByText(/accepted/i).first());
  });
  await narrator.chapter(partner, 'Rohit starts a chat', 'Chat opens only between connected members, when either has a plan that includes chat.', async () => {
    await goToSection(partner, 'Chat');
    await press(partner, /^(Start chat|Chat with)/);
    await expect(field(partner, 'Message')).toBeVisible();
  });
}

async function theyTalk(page: Page, partner: Page, narrator: JourneyNarrator) {
  await narrator.chapter(partner, 'The first message', 'He writes. It is stored once, even if his connection drops while sending.', async () => {
    await typeInto(partner, 'Message', 'Hello Nitya! Is this weekend good for a call with our families?');
    await press(partner, 'Send');
    await pointAt(partner, partner.getByText(/Is this weekend good/).first());
  });
  await page.bringToFront();
  await narrator.chapter(page, 'An alert without the words', 'Nitya sees that a message is waiting. For her privacy the alert shows neither the text nor the name.', async () => {
    await clickOn(page, bell(page));
    await pointAt(page, page.getByText(/new message/i).first());
  });
  await narrator.chapter(page, 'She answers', 'The alert opens the conversation and she replies.', async () => {
    await clickOn(page, page.getByText(/new message/i).first());
    await typeInto(page, 'Message', 'Sunday at 11 works for us. Amma is looking forward to it.');
    await press(page, 'Send');
  });
  await narrator.chapter(page, 'Delivered', 'Rohit\'s open window received it at once, so her message now says Delivered.', () => pointAt(page, page.getByText('Delivered').first()));
  await partner.bringToFront();
  await narrator.chapter(partner, 'It is already there', 'Rohit did not touch his screen. The reply simply appeared.', () => pointAt(partner, partner.getByText(/Sunday at 11 works/).first()));
  await narrator.chapter(partner, 'Rohit signs out', 'Signing out closes the live connection too.', () => signOutLikeAPerson(partner));
}

async function nityaSetsQuietHours(page: Page, narrator: JourneyNarrator) {
  await page.bringToFront();
  await narrator.chapter(page, 'She decides what reaches her', 'Notification settings list every category and channel. Security alerts are always on, for her safety.', async () => {
    await clickOn(page, bell(page));
    await press(page, /settings/i);
    await pointAt(page, page.getByRole('switch', { name: /always on for your safety/ }).first());
  });
  await narrator.chapter(page, 'Quiet nights', 'Quiet hours hold alerts from 9 in the evening to 6 in the morning, in her own time zone. Nothing is lost; it waits until morning.', async () => {
    await choose(page, 'Quiet hours start', '21:00');
    await choose(page, 'Quiet hours end', '06:00');
    await press(page, 'Save settings');
    await expect(page.getByText('Notification settings saved').first()).toBeVisible();
  });
  await narrator.chapter(page, 'Nitya signs out', 'Account → Security → Sign out ends her session.', () => signOutLikeAPerson(page));
}

export async function runLiveCommunicationJourney(page: Page, browser: Browser) {
  const cast = await createLiveCommunicationCast();
  const narrator = new JourneyNarrator('Public Portal · live communication', 16);
  const partner = await openPartnerWindow(browser, 'live-communication-rohit');
  await nityaMeetsTheBell(page, narrator, cast);
  await nityaAccepts(page, narrator, cast);
  await rohitOpensTheChat(partner.page, narrator, cast);
  await theyTalk(page, partner.page, narrator);
  await nityaSetsQuietHours(page, narrator);
  await partner.context.close();
}
