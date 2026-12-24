import path from 'node:path';
import { expect, type Page } from '@playwright/test';
import { demoSettings } from './demoSettings';
import { signInWithOtp } from './signInWithOtp';

const qaShotDate = process.env.QA_SHOT_DATE ?? '2026-12-24';
const screenshotFolder = path.resolve(__dirname, '..', '..', 'docs', 'qa', 'screenshots', qaShotDate);

export const portals = demoSettings.portalUrls;

export async function signInOnPortal(page: Page, portalUrl: string, phone: string) {
  await page.goto(new URL('/sign-in', portalUrl).toString());
  await signInWithOtp(page, phone);
}

export async function openPortalPath(page: Page, portalUrl: string, route: string) {
  await page.goto(new URL(route, portalUrl).toString());
  await page.waitForLoadState('domcontentloaded');
}

export async function saveShot(page: Page, name: string) {
  const file = path.join(screenshotFolder, `${name}.png`);
  await page.screenshot({ path: file, fullPage: true });
  return `docs/qa/screenshots/${qaShotDate}/${name}.png`;
}

export function captureBearerToken(page: Page) {
  let token: string | null = null;
  page.on('request', (request) => {
    const header = request.headers()['authorization'];
    if (request.url().startsWith(demoSettings.apiUrl) && header?.startsWith('Bearer ')) token = header.slice(7);
  });
  return () => token;
}

export function exactText(text: string) {
  return new RegExp(`^\\s*${text.replace(/[.*+?^${}()|[\]\\]/g, '\\$&')}\\s*$`, 'i');
}

export async function expectNoHorizontalOverflow(page: Page) {
  const widths = await page.evaluate(() => ({ scroll: document.documentElement.scrollWidth, client: document.documentElement.clientWidth }));
  expect(widths.scroll, `page is ${widths.scroll}px wide in a ${widths.client}px viewport`).toBeLessThanOrEqual(widths.client + 1);
}

export async function listUnnamedControls(page: Page) {
  return page.evaluate(() => {
    const selector = 'button, [role="button"], [role="radio"], [role="checkbox"], [role="switch"], [role="tab"], [role="link"], a[href], input, textarea, select';
    const isShown = (element: Element) => {
      const box = (element as HTMLElement).getBoundingClientRect();
      return box.width > 0 && box.height > 0 && getComputedStyle(element).visibility !== 'hidden';
    };
    const nameOf = (element: Element) => {
      const labelledBy = element.getAttribute('aria-labelledby');
      const fromLabelledBy = labelledBy ? labelledBy.split(' ').map((id) => document.getElementById(id)?.textContent ?? '').join(' ') : '';
      const labels = (element as HTMLInputElement).labels ? Array.from((element as HTMLInputElement).labels ?? []).map((label) => label.textContent ?? '').join(' ') : '';
      return [element.getAttribute('aria-label'), fromLabelledBy, labels, element.getAttribute('title'), element.getAttribute('placeholder'), element.textContent].map((value) => (value ?? '').trim()).find(Boolean) ?? '';
    };
    return Array.from(document.querySelectorAll(selector)).filter(isShown).filter((element) => !nameOf(element)).map((element) => element.outerHTML.slice(0, 160));
  });
}

export async function listDuplicateButtonNames(page: Page) {
  return page.evaluate(() => {
    const names = Array.from(document.querySelectorAll('[role="button"], button'))
      .filter((element) => (element as HTMLElement).getBoundingClientRect().width > 0)
      .map((element) => (element.getAttribute('aria-label') ?? element.textContent ?? '').trim());
    const counts = new Map<string, number>();
    for (const name of names) counts.set(name, (counts.get(name) ?? 0) + 1);
    return Array.from(counts.entries()).filter(([, count]) => count > 1).map(([name, count]) => `${name} x${count}`);
  });
}

export function dropdown(page: Page, label: string) {
  return page.getByRole('combobox', { name: label, exact: true }).filter({ visible: true }).first();
}

export async function openDropdown(page: Page, label: string) {
  await dropdown(page, label).click();
  return page.getByRole('dialog').last();
}

export async function closeDropdown(page: Page) {
  const dialog = page.getByRole('dialog').last();
  if (await dialog.isVisible()) await dialog.getByRole('button', { name: 'Done', exact: true }).click();
  await expect(dialog).toBeHidden();
}

export async function pick(page: Page, label: string, option: string) {
  const dialog = await openDropdown(page, label);
  const choice = dialog.getByRole('radio', { name: exactText(option) });
  await choice.click();
  await expect(choice).toHaveCount(0);
}

export async function listOptions(page: Page, label: string) {
  const dialog = await openDropdown(page, label);
  await expect(dialog.getByRole('radio').first()).toBeVisible();
  const options = (await dialog.getByRole('radio').allTextContents()).map((text) => text.replace(/^•/, '').trim());
  await closeDropdown(page);
  return options;
}
