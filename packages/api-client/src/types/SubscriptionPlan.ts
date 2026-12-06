import type { PlanEntitlement } from './PlanEntitlement';

export interface SubscriptionPlan {
  id: string;
  code: string;
  version: number;
  status: 'Draft' | 'Published' | 'Retired';
  name: string;
  tagline: string;
  priceLabel: string;
  priceMinorUnits: number | null;
  priceInRupees: number | null;
  currency: string;
  taxInclusive: boolean;
  isSelfService: boolean;
  kind: 'MembershipPlan' | 'BureauService';
  durationDays: number | null;
  features: string[];
  featureCodes: string[];
  entitlements: PlanEntitlement[];
  publishedOn: string | null;
}
