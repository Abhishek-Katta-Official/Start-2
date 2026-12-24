import type { Browser } from '@playwright/test';
import { installCursor } from '../support/installCursor';

export async function openPartnerWindow(browser: Browser, videoFolder: string) {
  const context = await browser.newContext({ viewport: { width: 1440, height: 900 }, recordVideo: { dir: `demo/results/${videoFolder}`, size: { width: 1440, height: 900 } } });
  await context.addInitScript(installCursor);
  return { context, page: await context.newPage() };
}
