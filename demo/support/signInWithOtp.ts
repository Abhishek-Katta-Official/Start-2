import { expect, type Page } from '@playwright/test';

async function readDevelopmentCode(page: Page) {
  const notice = page.getByText(/Development code: \d{6}/).first();
  await expect(notice).toBeVisible();
  return ((await notice.textContent()) ?? '').replace(/\D/g, '').slice(0, 6);
}

export async function signInWithOtp(page: Page, phoneNumber: string) {
  await page.getByLabel('Mobile number').fill(phoneNumber);
  await page.getByText('Send code', { exact: true }).click();
  await page.getByLabel('6-digit code').fill(await readDevelopmentCode(page));
  await page.getByText('Verify and continue', { exact: true }).click();
  await expect(page.getByLabel('6-digit code')).toBeHidden({ timeout: 30_000 });
}
