import type { VerificationDecision } from '@matrimony/api-client';

export const checkDecisions: Record<string, VerificationDecision> = {
  'Approve the check': 'Approve',
  'Ask for another document': 'RequestMoreInformation',
  'Could not confirm': 'MarkInconclusive',
  Reject: 'Reject',
};
