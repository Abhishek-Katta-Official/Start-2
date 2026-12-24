import type { VerifiedDetail } from '@matrimony/api-client';
import { verifiedDetailLabels } from '../constants/verifiedDetailLabels';
import { shortDate } from '../formatting/shortDate';

export const mapVerifiedBadges = (typeCodes: readonly string[] | null | undefined): string[] =>
  (typeCodes ?? []).map((code) => verifiedDetailLabels[code]).filter((label): label is string => Boolean(label));

export const describeVerifiedDates = (detail: VerifiedDetail) =>
  `${detail.method} on ${shortDate(detail.verifiedOn)}${detail.validUntil ? `, valid until ${shortDate(detail.validUntil)}` : ''}`;
