import { test } from '@playwright/test';
import { runTour } from '../support/runTour';
import { metadataPortalTour } from './metadataPortalTour';

test('Metadata Portal: control center', async ({ page }) => runTour(page, metadataPortalTour));
