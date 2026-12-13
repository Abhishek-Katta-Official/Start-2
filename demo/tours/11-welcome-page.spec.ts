import { test } from '@playwright/test';
import { runTour } from '../support/runTour';
import { welcomePageTour } from './welcomePageTour';

test('Welcome page', async ({ page }) => runTour(page, welcomePageTour));
