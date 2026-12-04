import type { PartnerPreference } from './PartnerPreference';
import type { PreferenceCriterion } from './PreferenceCriterion';
import type { PreferenceIssue } from './PreferenceIssue';

export interface PreferenceSet extends PartnerPreference {
  id: string;
  ownerUserId: string;
  profileId: string | null;
  preferenceNumber: string | null;
  name: string;
  description: string | null;
  status: string;
  isPrimary: boolean;
  visibility: string;
  currentVersionNumber: number | null;
  revision: number;
  hasUnpublishedChanges: boolean;
  effectiveFrom: string | null;
  effectiveTo: string | null;
  lastConfirmedOn: string | null;
  publishedOn: string | null;
  completionPercent: number;
  canActivate: boolean;
  criteria: PreferenceCriterion[];
  publishedCriteria: PreferenceCriterion[];
  issues: PreferenceIssue[];
  updatedOn: string | null;
}
