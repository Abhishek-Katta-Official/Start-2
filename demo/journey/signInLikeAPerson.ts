import { expect, type Page } from '@playwright/test';
import { field, press, typeInto } from '../support/human';

async function readDevelopmentCode(page: Page) {
  const notice = page.getByText(/Development code: \d{6}/).first();
  await expect(notice).toBeVisible({ timeout: 30_000 });
  return ((await notice.textContent()) ?? '').replace(/\D/g, '').slice(0, 6);
}

export async function signInLikeAPerson(page: Page, phoneNumber: string) {
  await typeInto(page, 'Mobile number', phoneNumber);
  await press(page, 'Send code');
  await typeInto(page, '6-digit code', await readDevelopmentCode(page));
  await press(page, 'Verify and continue');
  await expect(field(page, '6-digit code')).toBeHidden({ timeout: 30_000 });
}
