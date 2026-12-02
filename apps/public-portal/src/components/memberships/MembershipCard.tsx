import { router, type Href } from 'expo-router';
import { ActionRow, FormCard, Notice, humanize, useBureauNames } from '@matrimony/ui';
import { describeMembership, describeMyRole } from '../../mappers/membershipCardMapper';
import type { MembershipCardProps } from '../../types/MembershipCardProps';

export function MembershipCard({ membership }: MembershipCardProps) {
  const names = useBureauNames();
  const member = membership.details.member;
  return (
    <FormCard title={`${member.memberNumber} · ${humanize(member.status)}`} subtitle={describeMyRole(membership)}>
      <Notice tone={member.status === 'Active' ? 'success' : 'info'} title={humanize(member.profileFor)} items={describeMembership(membership, names)} />
      <ActionRow actions={[
        { label: 'Manage membership', onPress: () => router.push(`/memberships/${member.id}` as Href) },
        ...(membership.details.accessRole === 'Self' ? [{ label: 'Open profile', onPress: () => router.push('/profile'), variant: 'ghost' as const }] : []),
      ]} />
    </FormCard>
  );
}
