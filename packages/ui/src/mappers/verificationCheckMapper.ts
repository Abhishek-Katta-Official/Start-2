import type { VerificationCase, VerificationCentre, VerificationStatus, VerificationType } from '@matrimony/api-client';
import { shortDate } from '../formatting/shortDate';
import type { BadgeTone } from '../types/BadgeTone';
import type { VerificationCheckView } from '../types/VerificationCheckView';

const statuses: Record<VerificationStatus, readonly [string, BadgeTone]> = {
  EvidencePending: ['Document needed', 'pending'],
  Submitted: ['Waiting for review', 'pending'],
  InReview: ['Being reviewed', 'pending'],
  Verified: ['Checked', 'verified'],
  Rejected: ['Not approved', 'rejected'],
  Inconclusive: ['Could not confirm', 'rejected'],
  Expired: ['Ended', 'rejected'],
  Withdrawn: ['Withdrawn', 'pending'],
  Appealed: ['Second review', 'pending'],
};

const describeStatus = (type: VerificationType, latest: VerificationCase | null): readonly [string, BadgeTone] =>
  !latest ? ['Not checked', 'pending'] : latest.isCurrent ? [type.badgeLabel, 'verified'] : statuses[latest.status];

const describeCase = (item: VerificationCase) =>
  [`${item.decidedOn ? 'Detail compared' : 'On your profile'}: ${item.claimValue}`, `Request ${item.caseNumber}`, item.decidedOn ? `Decided ${shortDate(item.decidedOn)}` : null, item.isCurrent && item.validUntil ? `Valid until ${shortDate(item.validUntil)}` : null].filter((line): line is string => line !== null);

const describeCurrent = (cases: VerificationCase[], latest: VerificationCase | null) => {
  const current = cases.find((item) => item.isCurrent && item.id !== latest?.id);
  return current ? [`Your current check still shows until ${shortDate(current.validUntil)}`] : [];
};

const mapVerificationCheck = (type: VerificationType, cases: VerificationCase[]): VerificationCheckView => {
  const latest = [...cases].sort((left, right) => right.requestedOn.localeCompare(left.requestedOn))[0] ?? null;
  const [statusLabel, statusTone] = describeStatus(type, latest);
  return {
    type,
    latest,
    statusLabel,
    statusTone,
    details: latest ? [...describeCase(latest), ...describeCurrent(cases, latest)] : [],
    message: latest?.statusMessage ?? null,
    evidence: latest?.evidence.filter((file) => !file.isDeleted) ?? [],
    requestLabel: !type.canRequest ? null : latest ? 'Check again' : 'Get this checked',
  };
};

export const mapVerificationChecks = (centre: VerificationCentre): VerificationCheckView[] =>
  centre.types.map((type) => mapVerificationCheck(type, centre.cases.filter((item) => item.typeCode === type.code)));
