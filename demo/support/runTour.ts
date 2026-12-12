import { test, type Page } from '@playwright/test';
import type { DemoStop } from './DemoStop';
import type { DemoTour } from './DemoTour';
import { demoSettings } from './demoSettings';
import { renderCaption } from './renderCaption';

async function openStop(page: Page, tour: DemoTour, stop: DemoStop) {
  if (stop.link) return page.getByRole('link', { name: stop.link, exact: true }).first().click();
  if (stop.path) await page.goto(new URL(stop.path, tour.baseUrl).toString());
}

async function performSoftly(page: Page, stop: DemoStop) {
  try {
    await stop.act?.(page);
  } catch (error) {
    test.info().annotations.push({ type: 'demo step skipped', description: `${stop.title}: ${(error as Error).message.split('\n')[0]}` });
  }
}

async function visitStop(page: Page, tour: DemoTour, stop: DemoStop, position: string) {
  await openStop(page, tour, stop);
  await page.waitForLoadState('domcontentloaded');
  await page.evaluate(renderCaption, { portal: tour.portal, title: stop.title, narration: stop.narration, position });
  await performSoftly(page, stop);
  await page.waitForTimeout(demoSettings.dwellMs);
  await test.info().attach(`${position}: ${stop.title}`, { body: await page.screenshot(), contentType: 'image/png' });
}

export async function runTour(page: Page, tour: DemoTour) {
  await page.goto(tour.baseUrl);
  for (const [index, stop] of tour.stops.entries()) {
    await test.step(stop.title, () => visitStop(page, tour, stop, `${index + 1} of ${tour.stops.length}`));
  }
}
