import type { ConsentPurpose, ConsentRecord, MemberBlock } from '@matrimony/api-client';
import { humanize, shortDate } from '@matrimony/ui';
import { consentStatusTones } from '../constants/consentStatusTones';
import type { BlockedMemberView } from '../types/BlockedMemberView';
import type { ConsentView } from '../types/ConsentView';

const describeConsentDate = (consent: ConsentRecord) =>
  consent.status === 'Withdrawn'
    ? `Withdrawn ${shortDate(consent.withdrawnOn)}`
    : `Recorded ${shortDate(consent.capturedOn)}${consent.expiresOn ? ` · expires ${shortDate(consent.expiresOn)}` : ''}`;

const mapConsent = (consent: ConsentRecord, purpose: ConsentPurpose | undefined): ConsentView => ({
  id: consent.id,
  name: purpose?.name ?? humanize(consent.purposeCode.toLowerCase()),
  statusLabel: consent.status,
  tone: consentStatusTones[consent.status] ?? 'pending',
  detail: `${describeConsentDate(consent)} · wording version ${consent.textVersion}${purpose?.isRequired ? ' · required while your account is open' : ''}`,
  canWithdraw: consent.status === 'Granted' && !purpose?.isRequired,
});

export const mapBlockedMembers = (blocks: readonly MemberBlock[] | undefined): BlockedMemberView[] =>
  (blocks ?? []).map((block) => ({ blockedUserId: block.blockedUserId, name: block.blockedDisplayName, blockedOnLabel: `Blocked on ${shortDate(block.blockedOn)}` }));

export const mapConsents = (consents: readonly ConsentRecord[] | undefined, purposes: readonly ConsentPurpose[] | undefined): ConsentView[] =>
  (consents ?? []).map((consent) => mapConsent(consent, purposes?.find((purpose) => purpose.code === consent.purposeCode)));
