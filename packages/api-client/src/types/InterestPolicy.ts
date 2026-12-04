import type { InterestPolicySettings } from './InterestPolicySettings';

export interface InterestPolicy {
  id: string;
  scope: 'Platform' | 'Tenant' | 'Branch';
  scopeId: string | null;
  status: 'Draft' | 'Published' | 'Superseded';
  version: number;
  settings: InterestPolicySettings;
  notes: string | null;
  effectiveFrom: string | null;
  effectiveTo: string | null;
}
