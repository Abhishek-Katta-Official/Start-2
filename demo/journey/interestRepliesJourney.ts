import { expect, type Browser, type Page } from '@playwright/test';
import { createInterestRepliesCast } from '../data/cycle1/interestRepliesCast';
import { waitUntilFound } from '../data/cycle1/cycleSearch';
import { candidateButton } from '../support/candidateButton';
import { okApi } from '../data/qa/rawApi';
import type { QaPerson } from '../data/qa/qaPeople';
import { choose, clickOn, goToSection, pointAt, press, pressInCard, typeInto } from '../support/human';
import { JourneyNarrator } from './JourneyNarrator';
import { openPartnerWindow } from './openPartnerWindow';
import { publicUrl } from './portalUrl';
import { signInLikeAPerson } from './signInLikeAPerson';
import { signOutLikeAPerson } from './signOutLikeAPerson';

type Cast = Awaited<ReturnType<typeof createInterestRepliesCast>>;

const kindMessage = 'They have decided not to take this forward. We wish you the very best.';

async function readShownName(receiver: QaPerson, sender: QaPerson) {
  const inbox = await okApi<{ received: { otherUserId: string; otherDisplayName: string }[] }>('interests', { token: await receiver.token() });
  return inbox.received.find((item) => item.otherUserId === sender.userId)!.otherDisplayName;
}

async function tryToSendInterest(page: Page, cast: Cast) {
  await goToSection(page, 'Search');
  await choose(page, 'Sort by *', 'Recently joined');
  await typeInto(page, 'City', cast.city);
  await press(page, 'Search');
  await clickOn(page, candidateButton(page, cast.tarun.profileNumber, 'Send interest'));
  await typeInto(page, 'Message', 'Namaste Tarun, I liked your profile and would be happy to connect.');
  await pressInCard(page, 'Send an interest', 'Send interest');
}

async function snehaMeetsTheBacklog(page: Page, narrator: JourneyNarrator, cast: Cast) {
  await page.goto(publicUrl('/sign-in'));
  await narrator.chapter(page, 'Sneha signs in', `Sneha Patil (${cast.sneha.profileNumber}) received ten interests four days ago and has not answered any of them.`, () => signInLikeAPerson(page, cast.sneha.phone));
  await narrator.chapter(page, 'Replies waiting', 'The Interests screen counts the interests waiting for her reply. Ten or more waiting longer than three days pauses her own sending.', async () => {
    await goToSection(page, 'Interests');
    await pointAt(page, page.getByText('10 interests are waiting for your reply').first());
    await pointAt(page, page.getByText(/Sending new interests is paused/).first());
  });
  await narrator.chapter(page, 'Sending is paused', 'She tries to send Tarun Mehta an interest from Search. The platform explains why it is paused and what to do.', async () => {
    await tryToSendInterest(page, cast);
    await pointAt(page, page.getByText(/Reply to your waiting interests first/).first());
  });
}

async function snehaReplies(page: Page, narrator: JourneyNarrator, names: string[]) {
  const [vikram, naveen, rahul] = names;
  await narrator.chapter(page, 'Actions come from the server', `Each card shows only what the server allows right now: ${vikram}'s card offers Accept, Decline and Ask for more information.`, async () => {
    await goToSection(page, 'Interests');
    await choose(page, 'Show', 'Received');
    await pointAt(page, page.getByRole('button', { name: `Accept: ${vikram}` }));
    await pointAt(page, page.getByRole('button', { name: `Decline: ${vikram}` }));
  });
  await narrator.chapter(page, 'A polite decline', 'The decline sheet offers an optional reason. Only Sneha and her matchmaker see it.', async () => {
    await clickOn(page, page.getByRole('button', { name: `Decline: ${vikram}` }));
    await choose(page, 'Reason', 'Family decision');
  });
  await narrator.chapter(page, 'Declined kindly', `${vikram} receives a kind message, never the reason. His card has no more actions.`, async () => {
    await press(page, 'Confirm decline');
    await expect(page.getByText('Declined politely').first()).toBeVisible();
    await expect(page.getByRole('button', { name: `Decline: ${vikram}` })).toHaveCount(0);
  });
  await narrator.chapter(page, 'Sending resumes', 'Nine are still waiting, below the threshold of ten, so the banner now only encourages her to reply.', async () => {
    await page.reload();
    await pointAt(page, page.getByText('9 interests are waiting for your reply').first());
    await pointAt(page, page.getByText(/A quick reply, even a polite decline/).first());
  });
  await narrator.chapter(page, 'Ask for more information', `Sneha asks ${naveen} a question before deciding. Phone numbers, emails and links are not allowed in the message.`, async () => {
    await clickOn(page, page.getByRole('button', { name: `Ask for more information: ${naveen}` }));
    await typeInto(page, 'Message', 'Could you tell me a little about your family and where you plan to settle?');
    await press(page, 'Send');
    await expect(page.getByText('Your question was sent').first()).toBeVisible();
  });
  await narrator.chapter(page, 'Accept an interest', `She accepts ${rahul}. Accepting connects them and opens chat on a chat-enabled plan.`, async () => {
    await clickOn(page, page.getByRole('button', { name: `Accept: ${rahul}` }));
    await expect(page.getByText('Accepted. You are now connected.').first()).toBeVisible();
  });
}

async function snehaSendsAgain(page: Page, narrator: JourneyNarrator, cast: Cast) {
  await narrator.chapter(page, 'Sending works again', 'With her backlog under the threshold, the interest to Tarun goes through.', async () => {
    await tryToSendInterest(page, cast);
    await expect(page.getByText('Interest sent. You will be notified when they reply.').first()).toBeVisible();
  });
  await narrator.chapter(page, 'Her sent interest', 'On the Sent tab the card for Tarun offers only what a sender may do now, such as Withdraw.', async () => {
    await goToSection(page, 'Interests');
    await choose(page, 'Show', 'Sent');
    await pointAt(page, page.getByRole('button', { name: /^Withdraw: Tarun/ }));
  });
}

async function vikramReadsTheReply(browser: Browser, narrator: JourneyNarrator, cast: Cast) {
  const partner = await openPartnerWindow(browser, 'interest-replies-vikram');
  await partner.page.goto(publicUrl('/sign-in'));
  await narrator.chapter(partner.page, 'Vikram opens his own window', 'A second window: Vikram Rao signs in on his phone.', () => signInLikeAPerson(partner.page, cast.senders[0].phone));
  await narrator.chapter(partner.page, 'Vikram reads a kind message', 'His sent interest reads Declined with a kind message. The reason Sneha chose is never shown to him.', async () => {
    await goToSection(partner.page, 'Interests');
    await choose(partner.page, 'Show', 'Sent');
    await pointAt(partner.page, partner.page.getByText(kindMessage).first());
    await expect(partner.page.getByText('Family decision')).toHaveCount(0);
  });
  await narrator.chapter(partner.page, 'Vikram signs out', 'Account → Security → Sign out ends his session.', () => signOutLikeAPerson(partner.page));
  await partner.context.close();
}

export async function runInterestRepliesJourney(page: Page, browser: Browser) {
  const cast = await createInterestRepliesCast();
  await waitUntilFound(cast.sneha, cast.tarun);
  const names = [];
  for (const sender of cast.senders.slice(0, 3)) names.push(await readShownName(cast.sneha, sender));
  const narrator = new JourneyNarrator('Public Portal · interest replies', 15);
  await snehaMeetsTheBacklog(page, narrator, cast);
  await snehaReplies(page, narrator, names);
  await snehaSendsAgain(page, narrator, cast);
  await vikramReadsTheReply(browser, narrator, cast);
  await page.bringToFront();
  await narrator.chapter(page, 'Sneha signs out', 'Account → Security → Sign out ends her session.', () => signOutLikeAPerson(page));
}
