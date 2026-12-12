import { test } from '@playwright/test';
import { runTour } from '../support/runTour';
import { dataEntryPortalTour } from './dataEntryPortalTour';

test('Data Entry Portal: bureau workbench', async ({ page }) => runTour(page, dataEntryPortalTour));
