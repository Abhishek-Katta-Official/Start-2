import type { Page } from '@playwright/test';
import { clickOn } from './human';

const exactly = (text: string) => new RegExp(`^\\s*${text.replace(/[.*+?^${}()|[\]\\]/g, '\\$&')}\\s*$`, 'i');

export async function chooseInGroup(page: Page, groupLabel: string, option: string) {
  const chip = page.getByRole('radiogroup', { name: groupLabel }).getByRole('radio', { name: exactly(option) }).first();
  if ((await chip.getAttribute('aria-checked')) !== 'true') await clickOn(page, chip);
}
