import type { ConsentDecision } from '@matrimony/api-client';

export const startConsentOptions = ['I accept the terms', 'I accept the privacy policy', 'Send offers and news (optional)'] as const;

export const mapStartConsents = (selected: readonly string[]): ConsentDecision[] => [
  { consentType: 'Terms', isGranted: selected.includes('I accept the terms') },
  { consentType: 'Privacy', isGranted: selected.includes('I accept the privacy policy') },
  { consentType: 'Marketing', isGranted: selected.includes('Send offers and news (optional)') },
];
