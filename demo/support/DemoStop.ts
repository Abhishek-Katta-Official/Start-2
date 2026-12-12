import type { Page } from '@playwright/test';

export interface DemoStop {
  title: string;
  narration: string;
  link?: string;
  path?: string;
  act?: (page: Page) => Promise<void>;
}
