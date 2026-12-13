import { expect, type Page } from '@playwright/test';
import { createPrivacyCast } from '../data/cycle1/privacyCast';
import { chooseInGroup } from '../support/chooseInGroup';
import { goToSection, openTab, pointAt, press, pressInCard } from '../support/human';
import { JourneyNarrator } from './JourneyNarrator';
import { publicUrl } from './portalUrl';
import { signInLikeAPerson } from './signInLikeAPerson';
import { signOutLikeAPerson } from './signOutLikeAPerson';

type Cast = Awaited<ReturnType<typeof createPrivacyCast>>;

async function openPrivacyCentre(page: Page, narrator: JourneyNarrator, cast: Cast) {
  await page.goto(publicUrl('/sign-in'));
  await narrator.chapter(page, 'Priya signs in', `Priya Sharma (${cast.priya.profileNumber}) signs in with the code sent to her mobile.`, () => signInLikeAPerson(page, cast.priya.phone));
  await narrator.chapter(page, 'Open the privacy centre', 'Profile → Privacy opens one place for visibility, blocked members and consents.', async () => {
    await goToSection(page, 'Profile');
    await press(page, 'Privacy');
    await expect(page.getByText('Privacy centre').first()).toBeVisible();
  });
}

async function changeVisibility(page: Page, narrator: JourneyNarrator) {
  await narrator.chapter(page, 'Who can find my profile', 'Priya limits discovery to signed-in members. "Hidden" would remove her from search, matches and recommendations.', async () => {
    await pointAt(page, page.getByRole('radiogroup', { name: 'Who can find my profile' }).getByRole('radio', { name: /Hidden from search/ }));
    await chooseInGroup(page, 'Who can find my profile', 'Signed-in members');
  });
  await narrator.chapter(page, 'Who can see my photos', 'Photos only for connections. Blocked members never see them, whatever she picks.', () => chooseInGroup(page, 'Who can see my photos', 'Connections'));
  await narrator.chapter(page, 'Who can see my contact details', 'Phone and email stay private: Nobody.', () => chooseInGroup(page, 'Who can see my contact details', 'Nobody'));
  await narrator.chapter(page, 'Online and last seen', 'The online dot for connections only; last seen for members. Last seen also decides who sees the "Active this week" badge in search.', async () => {
    await chooseInGroup(page, 'Who can see when I am online', 'Connections');
    await chooseInGroup(page, 'Who can see when I was last seen', 'Members');
  });
  await narrator.chapter(page, 'Save the settings', 'Nothing changes until she saves. A save from an older screen on another device is refused, so changes are never lost.', async () => {
    await pointAt(page, page.getByText('You have unsaved changes').first());
    await press(page, 'Save privacy settings');
    await expect(page.getByText('Privacy settings saved').first()).toBeVisible();
  });
}

async function manageBlocks(page: Page, narrator: JourneyNarrator) {
  await narrator.chapter(page, 'Blocked members', 'Priya blocked Mohan and Suman earlier from her phone (recorded through the API: the portal has no Block button yet). Each block shows the name and the date.', async () => {
    await openTab(page, 'Blocked');
    await pointAt(page, page.getByText(/Mohan/).first());
    await pointAt(page, page.getByText(/Blocked on/).first());
  });
  await narrator.chapter(page, 'Unblock asks first', 'Unblocking lets the member find her, send interests and message again, so the screen asks. She keeps Suman blocked.', async () => {
    await pressInCard(page, 'Suman', 'Unblock');
    await pointAt(page, page.getByText(/^Unblock Suman/).first());
    await pressInCard(page, 'Suman', 'Keep blocked');
  });
  await narrator.chapter(page, 'Unblock Mohan', 'She confirms for Mohan only. Suman stays on the list.', async () => {
    await pressInCard(page, 'Mohan', 'Unblock');
    await pressInCard(page, 'Mohan', 'Unblock');
    await expect(page.locator('#root').getByText(/Mohan/)).toHaveCount(0, { timeout: 20_000 });
    await pointAt(page, page.getByText(/Suman/).first());
  });
}

async function manageConsents(page: Page, narrator: JourneyNarrator) {
  await narrator.chapter(page, 'Consents', 'The terms and privacy notice she accepted at registration are listed with the wording version. Required consents cannot be withdrawn while the account is open.', async () => {
    await openTab(page, 'Consents');
    await pointAt(page, page.getByText(/required while your account is open/).first());
  });
  await narrator.chapter(page, 'Withdraw asks first', 'An optional consent, "Show my profile to eligible members", can be withdrawn. The screen explains what happens and she can keep it.', async () => {
    await pressInCard(page, 'Show my profile to eligible members', 'Withdraw');
    await pointAt(page, page.getByText('Withdraw consent for Show my profile to eligible members?').first());
    await press(page, 'Keep consent');
  });
  await narrator.chapter(page, 'Consent withdrawn', 'She withdraws it. Records made before stay as evidence; the card now reads Withdrawn with the date.', async () => {
    await pressInCard(page, 'Show my profile to eligible members', 'Withdraw');
    await pressInCard(page, 'Show my profile to eligible members', 'Withdraw');
    await expect(page.getByText('Withdrawn').first()).toBeVisible();
  });
  await narrator.chapter(page, 'Priya signs out', 'Account → Security → Sign out ends her session.', () => signOutLikeAPerson(page));
}

export async function runPrivacyCentreJourney(page: Page) {
  const cast = await createPrivacyCast();
  const narrator = new JourneyNarrator('Public Portal · privacy centre', 14);
  await openPrivacyCentre(page, narrator, cast);
  await changeVisibility(page, narrator);
  await manageBlocks(page, narrator);
  await manageConsents(page, narrator);
}
