import type { EngagementSettings, ShortlistSettings } from '@matrimony/api-client';
import { toWholeNumber } from '../helpers/toWholeNumber';
import type { EngagementFormValues } from '../types/forms/EngagementFormValues';

export const mapEngagementForm = (interest: EngagementSettings, shortlist: ShortlistSettings): EngagementFormValues => ({
  interestExpiryDays: `${interest.interestExpiryDays}`,
  coolingOffDays: `${interest.coolingOffDays}`,
  freeDailyInterestLimit: `${interest.freeDailyInterestLimit}`,
  paidDailyInterestLimit: `${interest.paidDailyInterestLimit}`,
  freeShortlistLimit: `${shortlist.freeLimit}`,
  paidShortlistLimit: `${shortlist.paidLimit}`,
});

export const mapInterestSettingsRequest = (values: EngagementFormValues): EngagementSettings => ({
  interestExpiryDays: toWholeNumber(values.interestExpiryDays),
  coolingOffDays: toWholeNumber(values.coolingOffDays),
  freeDailyInterestLimit: toWholeNumber(values.freeDailyInterestLimit),
  paidDailyInterestLimit: toWholeNumber(values.paidDailyInterestLimit),
});

export const mapShortlistSettingsRequest = (values: EngagementFormValues): ShortlistSettings => ({
  freeLimit: toWholeNumber(values.freeShortlistLimit),
  paidLimit: toWholeNumber(values.paidShortlistLimit),
});
