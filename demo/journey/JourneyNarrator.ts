import { test, type Page } from '@playwright/test';
import { demoSettings } from '../support/demoSettings';
import { renderCaption } from '../support/renderCaption';

export class JourneyNarrator {
  private chapterNumber = 0;

  constructor(
    private readonly portal: string,
    private readonly totalChapters: number,
  ) {}

  async chapter(page: Page, title: string, narration: string, body: () => Promise<void>) {
    const position = `Chapter ${++this.chapterNumber} of ${this.totalChapters}`;
    const caption = { portal: this.portal, title, narration, position };
    await test.step(`${position}: ${title}`, async () => {
      await page.evaluate(renderCaption, caption).catch(() => undefined);
      await body().catch((error: Error) => test.info().annotations.push({ type: 'demo step skipped', description: `${title}: ${error.message.split('\n')[0]}` }));
      await page.evaluate(renderCaption, caption).catch(() => undefined);
      await page.waitForTimeout(demoSettings.dwellMs);
      await test.info().attach(`${position}: ${title}`, { body: await page.screenshot(), contentType: 'image/png' });
    });
  }
}
