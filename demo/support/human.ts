import { expect, type Locator, type Page } from '@playwright/test';
import { demoSettings } from './demoSettings';

const escapeText = (text: string) => text.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
const exactly = (text: string) => new RegExp(`^\\s*${escapeText(text)}\\s*$`, 'i');

export async function pointAt(page: Page, target: Locator) {
  await expect(target).toBeVisible({ timeout: 30_000 });
  await target.scrollIntoViewIfNeeded();
  const box = await target.boundingBox();
  if (!box) throw new Error('The element has no position on screen.');
  await page.mouse.move(box.x + box.width / 2, box.y + box.height / 2, { steps: demoSettings.mouseSteps });
  await page.waitForTimeout(demoSettings.hoverMs);
}

export async function clickOn(page: Page, target: Locator) {
  await pointAt(page, target);
  await page.mouse.down();
  await page.waitForTimeout(90);
  await page.mouse.up();
  await page.waitForTimeout(demoSettings.afterClickMs);
}

export function button(page: Page, label: string | RegExp) {
  return page.getByRole('button', { name: typeof label === 'string' ? exactly(label) : label }).first();
}

export function field(page: Page, label: string) {
  return page.getByLabel(label, { exact: true }).first();
}

export async function press(page: Page, label: string | RegExp) {
  await clickOn(page, button(page, label));
}

export async function openTab(page: Page, label: string) {
  await clickOn(page, page.getByRole('tab', { name: exactly(label) }).first());
}

export async function goToSection(page: Page, label: string) {
  await clickOn(page, page.getByRole('link', { name: label, exact: true }).first());
  await page.waitForTimeout(demoSettings.afterClickMs);
}

export async function typeInto(page: Page, label: string, text: string) {
  await clickOn(page, field(page, label));
  await page.keyboard.press('Control+A');
  await page.keyboard.type(text, { delay: demoSettings.typingDelayMs });
}

function chipGroup(page: Page, groupLabel: string) {
  const isChip = "@role='radio' or @role='checkbox'";
  const label = `//*[not(ancestor-or-self::*[${isChip}])][normalize-space(text())="${groupLabel}"]`;
  return page.locator(`xpath=${label}/ancestor::div[.//*[${isChip}]][1]`).first();
}

const optionText = (option: string) => new RegExp(`^\\s*•?\\s*${escapeText(option)}\\s*$`, 'i');
const choiceRoles = '[role="radio"],[role="checkbox"]';

async function closeDropdown(page: Page, dialog: Locator) {
  if (!(await dialog.isVisible())) return;
  await clickOn(page, dialog.getByRole('button', { name: 'Done', exact: true }).last());
  if (await dialog.isVisible()) await page.keyboard.press('Escape');
  await expect(dialog).toBeHidden({ timeout: 10_000 });
}

async function chooseFromDropdown(page: Page, trigger: Locator, options: string[]) {
  await clickOn(page, trigger);
  const dialog = page.getByRole('dialog').filter({ has: page.locator(choiceRoles) }).last();
  for (const option of options) {
    const choice = dialog.locator(choiceRoles).filter({ hasText: optionText(option) }).first();
    if ((await choice.getAttribute('aria-checked')) !== 'true') await clickOn(page, choice);
  }
  await closeDropdown(page, dialog);
}

export async function choose(page: Page, groupLabel: string, ...options: string[]) {
  const trigger = page.getByRole('combobox', { name: new RegExp(`^${escapeText(groupLabel.replace(/\s*\*$/, ''))}( \\*)?$`) }).filter({ visible: true });
  await trigger.first().waitFor({ timeout: 3_000 }).catch(() => undefined);
  if (await trigger.count()) return chooseFromDropdown(page, trigger.first(), options);
  const group = chipGroup(page, groupLabel);
  for (const option of options) {
    const chip = group.locator(choiceRoles).filter({ hasText: exactly(option) }).first();
    if ((await chip.getAttribute('aria-checked')) !== 'true') await clickOn(page, chip);
  }
}

export function cardFor(page: Page, name: string, actionLabel: string) {
  return page.locator('div').filter({ hasText: name }).filter({ has: page.getByRole('button', { name: exactly(actionLabel) }) }).last();
}

export async function pressInCard(page: Page, name: string, actionLabel: string) {
  await clickOn(page, cardFor(page, name, actionLabel).getByRole('button', { name: exactly(actionLabel) }).first());
}

export async function chooseInCardMenu(page: Page, name: string, itemLabel: string) {
  await clickOn(page, page.locator('div').filter({ hasText: name }).getByRole('button', { name: new RegExp(`^More: .*${escapeText(name)}`) }).last());
  await clickOn(page, page.getByRole('menuitem', { name: exactly(itemLabel) }).first());
}
