import type { Page } from '@playwright/test';
import { clickOn } from './human';

const exactly = (text: string) => new RegExp(`^\\s*•?\\s*${text.replace(/[.*+?^${}()|[\]\\]/g, '\\$&')}\\s*$`, 'i');

export async function chooseInGroup(page: Page, groupLabel: string, option: string) {
  const trigger = page.getByRole('combobox', { name: groupLabel, exact: true }).first();
  if (await trigger.count()) await clickOn(page, trigger);
  const choice = page.getByRole('radiogroup', { name: groupLabel }).getByRole('radio', { name: exactly(option) }).first();
  if ((await choice.getAttribute('aria-checked')) !== 'true') await clickOn(page, choice);
  else await page.keyboard.press('Escape');
}
