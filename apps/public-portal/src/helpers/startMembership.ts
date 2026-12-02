import { memberManagementApi, membersApi, type MemberAccount } from '@matrimony/api-client';
import { mapStartConsents } from '../mappers/startMembershipMapper';

const recordConsents = (member: MemberAccount, consents: string[]) =>
  Promise.all(mapStartConsents(consents).map((consent) => memberManagementApi.recordConsent(member.id, consent))).then(() => member);

export const startMembership = (profileFor: string, consents: string[]): Promise<MemberAccount> =>
  profileFor === 'Myself'
    ? membersApi.register({ registrationKind: 'Self', profileFor, consents: mapStartConsents(consents) }).then((details) => details.member)
    : membersApi.start(profileFor).then((member) => recordConsents(member, consents));
