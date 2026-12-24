import { expect, test, type Page } from '@playwright/test';
import { portals } from '../support/qaPortal';

const motionSettings = ['no-preference', 'reduce'] as const;

async function openTermsPopup(page: Page) {
  await page.goto(`${portals.public}/register`);
  await page.getByText('Select an option').first().click();
  await expect(page.getByLabel('Close options')).toBeVisible();
}

async function capturePopupEdge(page: Page) {
  const done = await page.getByText('Done', { exact: true }).boundingBox();
  return page.screenshot({ clip: { x: done!.x - 40, y: done!.y + done!.height + 14, width: 80, height: 24 } });
}

test.describe('EXP-G17 popup background colours', () => {
  for (const reducedMotion of motionSettings) {
    test(`the colours around an open popup keep changing (reduced motion: ${reducedMotion})`, async ({ page }) => {
      await page.emulateMedia({ reducedMotion });
      await openTermsPopup(page);
      await page.waitForTimeout(1_000);
      const before = await capturePopupEdge(page);
      await page.waitForTimeout(1_500);
      expect((await capturePopupEdge(page)).equals(before)).toBe(false);
    });
  }
});
