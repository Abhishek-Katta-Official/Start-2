import { expect, type Browser, type Page } from '@playwright/test';
import { createPhotoRequestCast } from '../data/cycle1/photoRequestCast';
import { waitUntilFound } from '../data/cycle1/cycleSearch';
import { candidateButton } from '../support/candidateButton';
import { button, cardFor, choose, clickOn, goToSection, openTab, pointAt, press, pressInCard, typeInto } from '../support/human';
import { JourneyNarrator } from './JourneyNarrator';
import { openPartnerWindow } from './openPartnerWindow';
import { publicUrl } from './portalUrl';
import { signInLikeAPerson } from './signInLikeAPerson';
import { signOutLikeAPerson } from './signOutLikeAPerson';

type Cast = Awaited<ReturnType<typeof createPhotoRequestCast>>;

async function openPhotoRequests(page: Page, tab: 'Received' | 'Sent') {
  await goToSection(page, 'Profile');
  await press(page, 'Photo requests');
  await openTab(page, tab);
}

async function arjunAsksForPhotos(page: Page, narrator: JourneyNarrator, cast: Cast) {
  await waitUntilFound(cast.arjun, cast.meera);
  await page.goto(publicUrl('/sign-in'));
  await narrator.chapter(page, 'Arjun signs in', `Arjun Reddy (${cast.arjun.profileNumber}) signs in with the code sent to his mobile.`, () => signInLikeAPerson(page, cast.arjun.phone));
  await narrator.chapter(page, 'Arjun finds Meera', `He searches brides in ${cast.city}, newest first. Search shows only the opposite gender.`, async () => {
    await goToSection(page, 'Search');
    await choose(page, 'Sort by *', 'Recently joined');
    await typeInto(page, 'City', cast.city);
    await press(page, 'Search');
    await pointAt(page, page.getByText(cast.meera.profileNumber).first());
  });
  await narrator.chapter(page, 'Photos shared on request', 'Meera keeps her photos "On request". Arjun sees how many are hidden, never the photos themselves.', async () => {
    await clickOn(page, candidateButton(page, cast.meera.profileNumber, 'View profile'));
    await pointAt(page, page.getByText('Photos shared on request').first());
  });
  await narrator.chapter(page, 'Arjun requests her photos', 'One tap sends a request. Asking again while it is pending does not send a second one.', async () => {
    await press(page, 'Request photo');
    await pointAt(page, page.getByText('Request pending').first());
  });
}

async function meeraDecides(partner: Page, narrator: JourneyNarrator, cast: Cast) {
  await partner.goto(publicUrl('/sign-in'));
  await narrator.chapter(partner, 'Meera opens her own window', 'A second window: Meera signs in on her phone to answer the requests.', () => signInLikeAPerson(partner, cast.meera.phone));
  await narrator.chapter(partner, 'Her photo requests inbox', 'Profile → Photo requests lists who asked. Arjun asked today; Karthik Varma asked earlier (sent through the API before the demo).', async () => {
    await openPhotoRequests(partner, 'Received');
    await pointAt(partner, partner.getByText(/Karthik/).first());
  });
  await narrator.chapter(partner, 'Meera declines Karthik', 'Declining is quiet: Karthik only reads "Not available right now", and he must wait before asking again.', async () => {
    await pressInCard(partner, 'Karthik', 'Decline');
    await expect(partner.getByText('Declined').first()).toBeVisible();
  });
  await narrator.chapter(partner, 'Meera approves Arjun', 'Approving shares only her "On request" photos, and only with Arjun.', async () => {
    await clickOn(partner, button(partner, /^Approve Arjun/));
    await expect(partner.getByText('Approved').first()).toBeVisible();
  });
}

async function arjunSeesAndWithdraws(page: Page, narrator: JourneyNarrator, cast: Cast) {
  await page.bringToFront();
  await narrator.chapter(page, 'Arjun now sees the photos', 'Back on Arjun\'s screen, the profile shows Meera\'s photos. Other members still cannot see them.', async () => {
    await page.reload();
    await expect(page.getByText('Request pending')).toHaveCount(0, { timeout: 30_000 });
    await pointAt(page, page.locator('img').first());
  });
  await narrator.chapter(page, 'Requests Arjun sent', 'The Sent tab shows each request with its status: Meera approved, Divya Nair has not answered yet.', async () => {
    await openPhotoRequests(page, 'Sent');
    await pointAt(page, page.getByText(/Divya/).first());
  });
  await narrator.chapter(page, 'Arjun withdraws a request', 'A pending request can be withdrawn at any time. Divya no longer sees it.', async () => {
    await pressInCard(page, 'Divya', 'Withdraw request');
    await expect(page.getByText('Withdrawn').first()).toBeVisible();
  });
}

async function meeraRevokes(partner: Page, narrator: JourneyNarrator) {
  await partner.bringToFront();
  await narrator.chapter(partner, 'Meera asks to revoke', 'Meera changes her mind. Revoke asks first, because Arjun will lose access at once.', async () => {
    await pressInCard(partner, 'Arjun', 'Revoke');
    await pointAt(partner, partner.getByText('Revoke photo access?').first());
  });
  await narrator.chapter(partner, 'Access revoked', '"Revoke access" confirms. The photos disappear from Arjun\'s view straight away.', async () => {
    await press(partner, 'Revoke access');
    await expect(partner.getByText('Revoked').first()).toBeVisible();
  });
  await narrator.chapter(partner, 'Meera signs out', 'Account → Security → Sign out ends her session.', () => signOutLikeAPerson(partner));
}

async function arjunLosesAccess(page: Page, narrator: JourneyNarrator, cast: Cast) {
  await page.bringToFront();
  await narrator.chapter(page, 'Photos hidden again', 'On Meera\'s profile Arjun sees the notice again instead of her photos.', async () => {
    await page.goto(publicUrl(`/profile-view/${cast.meera.profileId}`));
    await pointAt(page, page.getByText(/Not available right now|Photos shared on request/).first());
  });
  await narrator.chapter(page, 'Arjun signs out', 'Account → Security → Sign out ends his session.', () => signOutLikeAPerson(page));
}

export async function runPhotoRequestsJourney(page: Page, browser: Browser) {
  const cast = await createPhotoRequestCast();
  const narrator = new JourneyNarrator('Public Portal · photo requests', 16);
  const partner = await openPartnerWindow(browser, 'photo-requests-meera');
  await arjunAsksForPhotos(page, narrator, cast);
  await meeraDecides(partner.page, narrator, cast);
  await arjunSeesAndWithdraws(page, narrator, cast);
  await meeraRevokes(partner.page, narrator);
  await arjunLosesAccess(page, narrator, cast);
  await partner.context.close();
}
