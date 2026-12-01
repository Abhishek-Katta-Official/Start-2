import type { UseMutationResult } from '@tanstack/react-query';
import type { MemberAccount } from '@matrimony/api-client';

export interface SubscribeStepProps {
  subscription: UseMutationResult<MemberAccount, Error, void>;
}
