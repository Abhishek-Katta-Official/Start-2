import type { Page } from '@playwright/test';

export function candidateButton(page: Page, profileNumber: string, action: 'View profile' | 'Send interest' | 'Shortlist') {
  const name = new RegExp(`^\\s*${action}( of| to)? `, 'i');
  return page.locator('div').filter({ hasText: profileNumber }).filter({ has: page.getByRole('button', { name }) }).last().getByRole('button', { name }).first();
}
