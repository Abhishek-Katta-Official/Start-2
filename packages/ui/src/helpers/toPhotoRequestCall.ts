import type { PhotoRequestDecision } from '../types/PhotoRequestDecision';

const calls: Partial<Record<PhotoRequestDecision, 'approve' | 'decline' | 'revoke' | 'withdraw'>> = {
  approve: 'approve',
  decline: 'decline',
  withdraw: 'withdraw',
  'confirm-revoke': 'revoke',
};

export function toPhotoRequestCall(decision: PhotoRequestDecision) {
  return calls[decision] ?? null;
}
