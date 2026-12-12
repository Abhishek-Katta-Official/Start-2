import type { InterestDeclineReason } from '@matrimony/api-client';

const declineReasonLabels: Record<InterestDeclineReason, string> = {
  NOT_MY_PREFERENCE: 'Not my preference',
  LOCATION: 'Location',
  FAMILY_DECISION: 'Family decision',
  ALREADY_IN_TALKS: 'Already in talks',
  OTHER: 'Other',
};

const declineReasonCodes = Object.keys(declineReasonLabels) as InterestDeclineReason[];

export const declineReasonOptions: readonly string[] = declineReasonCodes.map((code) => declineReasonLabels[code]);

export const mapDeclineReasonLabel = (code: InterestDeclineReason | null | undefined): string | null => (code ? declineReasonLabels[code] : null);

export const mapDeclineReasonCode = (label: string | undefined): InterestDeclineReason | null =>
  declineReasonCodes.find((code) => declineReasonLabels[code] === label) ?? null;
