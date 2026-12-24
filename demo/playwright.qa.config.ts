import { defineConfig } from '@playwright/test';
import { demoServers } from './support/demoServers';
import { demoSettings } from './support/demoSettings';

export default defineConfig({
  testDir: './tests',
  timeout: 10 * 60_000,
  expect: { timeout: 20_000 },
  workers: 1,
  fullyParallel: false,
  reporter: [['list'], ['json', { outputFile: 'qa-report/results.json' }], ['html', { outputFolder: 'qa-report/html', open: 'never' }]],
  outputDir: 'qa-results',
  use: {
    headless: demoSettings.isHeadless,
    channel: demoSettings.browserChannel,
    launchOptions: { executablePath: demoSettings.browserPath },
    viewport: { width: 1440, height: 900 },
    navigationTimeout: 180_000,
    actionTimeout: 15_000,
    screenshot: 'only-on-failure',
    video: 'retain-on-failure',
    trace: 'retain-on-failure',
  },
  globalTeardown: './support/qaTeardown.ts',
  webServer: demoServers,
});
