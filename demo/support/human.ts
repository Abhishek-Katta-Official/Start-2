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

export async function choose(page: Page, groupLabel: string, ...options: string[]) {
  const group = chipGroup(page, groupLabel);
  for (const option of options) {
    const chip = group.locator('[role="radio"],[role="checkbox"]').filter({ hasText: exactly(option) }).first();
    if ((await chip.getAttribute('aria-checked')) !== 'true') await clickOn(page, chip);
  }
}

export function cardFor(page: Page, name: string, actionLabel: string) {
  return page.locator('div').filter({ hasText: name }).filter({ has: page.getByRole('button', { name: exactly(actionLabel) }) }).last();
}

export async function pressInCard(page: Page, name: string, actionLabel: string) {
  await clickOn(page, cardFor(page, name, actionLabel).getByRole('button', { name: exactly(actionLabel) }).first());
}
