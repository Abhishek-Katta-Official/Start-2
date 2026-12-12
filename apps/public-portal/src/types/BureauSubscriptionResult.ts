import type { MemberAccount, SubscriptionCheckout } from '@matrimony/api-client';

export interface BureauSubscriptionResult {
  checkout: SubscriptionCheckout;
  member: MemberAccount;
}
