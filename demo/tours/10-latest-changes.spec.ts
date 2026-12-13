import { test } from '@playwright/test';
import { runTour } from '../support/runTour';
import { latestChangesTour } from './latestChangesTour';

test('Latest changes: royal design, sidebar, dropdowns, photos and gallery', async ({ page }) => runTour(page, latestChangesTour));
