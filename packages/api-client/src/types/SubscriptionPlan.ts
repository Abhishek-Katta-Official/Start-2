export interface SubscriptionPlan {
  code: string;
  name: string;
  tagline: string;
  priceLabel: string;
  priceInRupees: number | null;
  kind: 'MembershipPlan' | 'BureauService';
  durationDays: number | null;
  features: string[];
  featureCodes: string[];
}
