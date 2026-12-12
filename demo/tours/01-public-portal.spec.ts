import { test } from '@playwright/test';
import { runTour } from '../support/runTour';
import { publicPortalTour } from './publicPortalTour';

test('Public Portal: member journey', async ({ page }) => runTour(page, publicPortalTour));
