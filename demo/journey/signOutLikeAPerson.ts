import type { Page } from '@playwright/test';
import { goToSection, openTab, press } from '../support/human';

export async function signOutLikeAPerson(page: Page) {
  await goToSection(page, 'Account');
  await openTab(page, 'Security');
  await press(page, 'Sign out');
}
