import { expect, type Browser, type Page } from '@playwright/test';
import { createMatchmakerCast } from '../data/cycle4/matchmakerCast';
import { lakshmi, readService } from '../data/qa/qaMatchmaker';
import { button, choose, clickOn, goToSection, pointAt, press, pressInCard, typeInto } from '../support/human';
import { JourneyNarrator } from './JourneyNarrator';
import { openPartnerWindow } from './openPartnerWindow';
import { dataEntryUrl, publicUrl } from './portalUrl';
import { signInLikeAPerson } from './signInLikeAPerson';
import { signOutLikeAPerson } from './signOutLikeAPerson';

type Cast = Awaited<ReturnType<typeof createMatchmakerCast>>;

const allow = (page: Page, action: string) => clickOn(page, page.getByRole('switch', { name: action, exact: true }).first());

async function divyaLooks(member: Page, narrator: JourneyNarrator, cast: Cast) {
  await member.goto(publicUrl('/sign-in'));
  await narrator.chapter(member, 'Divya signs in', `Divya Menon (${cast.divya.profileNumber}) has already chosen ${lakshmi.name} as her matchmaker at the Hyderabad branch.`, () => signInLikeAPerson(member, cast.divya.phone));
  await narrator.chapter(member, 'Nothing is allowed by default', 'Her Matchmaker page shows who looks after her. Until she says so, the matchmaker may do nothing in her name.', async () => {
    await goToSection(member, 'Matchmaker');
    await pointAt(member, member.getByText('You have not given permission').first());
  });
}

async function lakshmiIsStopped(staff: Page, narrator: JourneyNarrator, cast: Cast) {
  await staff.goto(dataEntryUrl('/sign-in'));
  await narrator.chapter(staff, 'Lakshmi signs in', 'In a second window the matchmaker signs in to the Data Entry Portal.', () => signInLikeAPerson(staff, lakshmi.phone));
  await narrator.chapter(staff, 'She cannot send an interest yet', 'On Interests she picks Divya. The buttons are off, and the page says why.', async () => {
    await goToSection(staff, 'Interests');
    await clickOn(staff, button(staff, new RegExp(cast.divya.firstName)));
    await pointAt(staff, staff.getByText('The member has not allowed some of this').first());
    await expect(button(staff, 'Send interest')).toBeDisabled();
  });
}

async function proposeAndAnswer(staff: Page, member: Page, narrator: JourneyNarrator, cast: Cast) {
  await narrator.chapter(staff, 'She proposes a match', 'She may always suggest someone. She finds Karthik by name and writes why he fits. Karthik is not told.', async () => {
    await goToSection(staff, 'My members');
    await clickOn(staff, staff.getByText(new RegExp(cast.divya.firstName)).first());
    await typeInto(staff, 'Find a candidate', cast.karthik.profileNumber);
    await choose(staff, 'Candidate', await readOption(staff, cast));
    await typeInto(staff, 'Why this match', 'Same city, and both of you want to stay close to your parents.');
    await press(staff, 'Propose this match');
    await pointAt(staff, staff.getByText(/^Why this match: Same city/).first());
  });
  await member.bringToFront();
  await narrator.chapter(member, 'Divya sees the suggestion', 'She reads the reason in Lakshmi\'s own words, looks at the profile and answers that she is interested.', async () => {
    await member.reload();
    await pointAt(member, member.getByText(/^Why this match: Same city/).first());
    await press(member, 'Interested');
    await pointAt(member, member.getByText('No interest has been sent yet').first());
  });
}

async function readOption(staff: Page, cast: Cast) {
  await clickOn(staff, staff.getByRole('combobox', { name: /^Candidate/ }).first());
  const option = staff.getByRole('option', { name: new RegExp(cast.karthik.profileNumber) }).first();
  const label = (await option.innerText()).trim();
  await staff.keyboard.press('Escape');
  return label;
}

async function permissionInUse(staff: Page, member: Page, narrator: JourneyNarrator, cast: Cast) {
  await narrator.chapter(member, 'Divya allows one thing', 'She lets Lakshmi send interests for 30 days. Answering interests and managing her shortlist stay off.', async () => {
    await allow(member, 'Send interests for me');
    await choose(member, 'For how long', '30 days');
    await press(member, 'Save');
    await pointAt(member, member.getByText(/^Allowed until/).first());
  });
  await staff.bringToFront();
  await narrator.chapter(staff, 'Now the interest can go out', 'Lakshmi sends the interest to Karthik in Divya\'s name. The shortlist button is still off.', async () => {
    await goToSection(staff, 'Interests');
    await staff.reload();
    await clickOn(staff, button(staff, new RegExp(cast.divya.firstName)));
    await typeInto(staff, 'Find a candidate', cast.karthik.profileNumber);
    await expect(staff.getByRole('button', { name: /Send interest/ })).toHaveCount(1);
    await expect(button(staff, 'Shortlist')).toBeDisabled();
    await pressInCard(staff, cast.karthik.firstName, 'Send interest');
    await press(staff, 'Send interest');
    await pointAt(staff, staff.getByText(/1 of \d+ interests sent today/).first());
  });
}

async function divyaChecksAndWithdraws(member: Page, staff: Page, narrator: JourneyNarrator, cast: Cast) {
  await member.bringToFront();
  await narrator.chapter(member, 'What was done for you', 'Every action taken in her name is listed with who did it and when.', async () => {
    await expect.poll(async () => (await readService(cast.divya)).activity.some((item: { title: string }) => item.title === 'Interest sent'), { timeout: 20_000 }).toBe(true);
    await member.reload();
    await pointAt(member, member.getByText(/Interest sent/).first());
  });
  await narrator.chapter(member, 'She takes the permission back', 'One press ends it at once. Only she can give it again; the branch cannot.', async () => {
    await press(member, 'Withdraw permission');
    await pointAt(member, member.getByText('You have not given permission').first());
  });
  await staff.bringToFront();
  await narrator.chapter(staff, 'Lakshmi is stopped again', 'The next time she opens Divya, the page says the member took the permission back.', async () => {
    await goToSection(staff, 'My members');
    await staff.reload();
    await clickOn(staff, staff.getByText(new RegExp(cast.divya.firstName)).first());
    await pointAt(staff, staff.getByText(/The member took it back/).first());
  });
  await narrator.chapter(staff, 'Lakshmi signs out', 'Her session ends.', () => signOutLikeAPerson(staff));
}

export async function runMatchmakerJourney(page: Page, browser: Browser) {
  const cast = await createMatchmakerCast();
  const narrator = new JourneyNarrator('A matchmaker who works with your permission', 13);
  const staff = await openPartnerWindow(browser, 'matchmaker-staff');
  await divyaLooks(page, narrator, cast);
  await lakshmiIsStopped(staff.page, narrator, cast);
  await proposeAndAnswer(staff.page, page, narrator, cast);
  await permissionInUse(staff.page, page, narrator, cast);
  await divyaChecksAndWithdraws(page, staff.page, narrator, cast);
  await page.bringToFront();
  await narrator.chapter(page, 'Divya signs out', 'She decided what was done in her name, from start to finish.', () => signOutLikeAPerson(page));
  await staff.context.close();
}
