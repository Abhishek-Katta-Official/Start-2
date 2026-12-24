import { expect, test, type Page } from '@playwright/test';
import { demoSettings } from '../support/demoSettings';
import { portalRoutes } from '../data/qa/portalRoutes';
import { createQaPerson } from '../data/qa/qaPeople';
import { listUnnamedControls, openPortalPath, portals, saveShot, signInOnPortal } from '../support/qaPortal';

const widths = { laptop: 1440, tablet: 800, phone: 390 };
const portalNames = ['public', 'dataEntry', 'metadata'] as const;

async function readSignInPhone(portal: (typeof portalNames)[number]) {
  if (portal === 'public') return (await createQaPerson('Jyoti', 'Female')).phone;
  return portal === 'dataEntry' ? demoSettings.bureauStaffPhone : demoSettings.platformAdminPhone;
}

async function describeOverlaps(page: Page) {
  return page.evaluate(() => {
    const texts = Array.from(document.querySelectorAll<HTMLElement>('[dir="auto"]')).filter((element) => element.children.length === 0 && element.textContent?.trim() && element.getBoundingClientRect().width > 1 && getComputedStyle(element).visibility !== 'hidden');
    const overlaps: string[] = [];
    for (let index = 1; index < texts.length; index += 1) {
      const [before, after] = [texts[index - 1].getBoundingClientRect(), texts[index].getBoundingClientRect()];
      const depth = Math.min(before.bottom, after.bottom) - Math.max(before.top, after.top);
      const width = Math.min(before.right, after.right) - Math.max(before.left, after.left);
      const isSameLayer = texts[index - 1].closest('[role="dialog"],nav,header') === texts[index].closest('[role="dialog"],nav,header');
      if (isSameLayer && depth > 4 && width > 4) overlaps.push(`${texts[index - 1].textContent} / ${texts[index].textContent}`);
    }
    return overlaps;
  });
}

for (const portal of portalNames) {
  test(`${portal}: every screen loads without refused requests, errors, overflow or unnamed controls`, async ({ page }) => {
    const problems: string[] = [];
    let route = '';
    page.on('response', (response) => {
      if (response.url().startsWith(demoSettings.apiUrl) && response.status() >= 400 && response.status() !== 404) problems.push(`${route}: ${response.status()} ${new URL(response.url()).pathname}`);
    });
    page.on('pageerror', (error) => problems.push(`${route}: ${error.message.slice(0, 160)}`));
    await signInOnPortal(page, portals[portal], await readSignInPhone(portal));
    problems.length = 0;
    for (route of portalRoutes[portal]) {
      await page.setViewportSize({ width: widths.laptop, height: 900 });
      await openPortalPath(page, portals[portal], route);
      await page.waitForLoadState('networkidle', { timeout: 5_000 }).catch(() => undefined);
      await page.waitForTimeout(300);
      problems.push(...(await listUnnamedControls(page)).map((control) => `${route}: unnamed ${control}`));
      for (const [device, width] of Object.entries(widths)) {
        await page.setViewportSize({ width, height: 900 });
        await page.waitForTimeout(150);
        const scrollWidth = await page.evaluate(() => document.documentElement.scrollWidth);
        if (scrollWidth > width + 1) problems.push(`${route}: ${scrollWidth}px wide on ${device}`);
        problems.push(...(await describeOverlaps(page)).slice(0, 3).map((overlap) => `${route}: overlapping text on ${device}: ${overlap}`));
      }
      if (process.env.QA_ALL_SHOTS === '1') await saveShot(page, `screen-${portal}${route.replace(/\W+/g, '-')}`);
    }
    expect(problems).toEqual([]);
  });
}
