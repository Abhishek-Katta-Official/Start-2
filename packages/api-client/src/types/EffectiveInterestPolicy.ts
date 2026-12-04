import type { InterestPolicySettings } from './InterestPolicySettings';

export interface EffectiveInterestPolicy {
  version: string;
  settings: InterestPolicySettings;
}
