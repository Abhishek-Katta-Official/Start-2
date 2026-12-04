import type { InterestPolicySettings } from './InterestPolicySettings';

export interface InterestPolicyRequest {
  scope: 'Platform' | 'Tenant' | 'Branch';
  scopeId: string | null;
  settings: InterestPolicySettings;
  notes: string | null;
}
