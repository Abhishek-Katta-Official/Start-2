import type { PhotoAccessRequest } from '@matrimony/api-client';
import type { PhotoRequestDecision } from './PhotoRequestDecision';

export interface PhotoRequestRowProps {
  request: PhotoAccessRequest;
  isConfirming: boolean;
  onDecide: (request: PhotoAccessRequest, decision: PhotoRequestDecision) => void;
}
