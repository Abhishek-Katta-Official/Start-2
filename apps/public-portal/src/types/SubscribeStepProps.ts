import type { UseMutationResult } from '@tanstack/react-query';
import type { BureauSubscriptionResult } from './BureauSubscriptionResult';

export interface SubscribeStepProps {
  subscription: UseMutationResult<BureauSubscriptionResult, Error, void>;
}
