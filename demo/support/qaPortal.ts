import path from 'node:path';
import { expect, type Locator, type Page } from '@playwright/test';
import { demoSettings } from './demoSettings';
import { signInWithOtp } from './signInWithOtp';

const screenshotFolder = path.resolve(__dirname, '..', '..', 'docs', 'qa', 'screenshots', '2026-12-13');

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
  return `docs/qa/screenshots/2026-12-13/${name}.png`;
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

export async function readSelectedChips(group: Locator) {
  return group.getByRole('radio').evaluateAll((chips) => {
    const colors = chips.map((chip) => getComputedStyle(chip).backgroundColor);
    const counts = new Map<string, number>();
    for (const color of colors) counts.set(color, (counts.get(color) ?? 0) + 1);
    const common = Array.from(counts.entries()).sort((a, b) => b[1] - a[1])[0]?.[0];
    return chips.filter((_, index) => colors[index] !== common).map((chip) => (chip.textContent ?? '').trim());
  });
}
