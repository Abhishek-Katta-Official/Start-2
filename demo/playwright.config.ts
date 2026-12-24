import { defineConfig } from '@playwright/test';
import { demoServers } from './support/demoServers';
import { demoSettings } from './support/demoSettings';

export default defineConfig({
  testDir: './tours',
  timeout: 30 * 60_000,
  workers: 1,
  fullyParallel: false,
  reporter: [['list'], ['html', { outputFolder: 'report', open: 'never' }]],
  outputDir: 'results',
  use: {
    headless: demoSettings.isHeadless,
    channel: demoSettings.browserChannel,
    viewport: { width: 1440, height: 900 },
    navigationTimeout: 180_000,
    actionTimeout: 30_000,
    launchOptions: { slowMo: demoSettings.slowMoMs, executablePath: demoSettings.browserPath },
    video: { mode: 'on', size: { width: 1440, height: 900 } },
    trace: 'retain-on-failure',
  },
  webServer: demoServers,
});
