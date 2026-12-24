import { router, type Href } from 'expo-router';
import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { ActionRow, Notice, ScreenContainer, describeError } from '@matrimony/ui';
import { RequireSession } from '../../components/RequireSession';
import { MembershipCard } from '../../components/memberships/MembershipCard';
import { useMyMemberships } from '../../hooks/useMyMemberships';

function MyMemberships() {
  const memberships = useMyMemberships();
  return memberships.isPending ? (
    <ActivityIndicator color={colors.primary} />
  ) : (
    <>
      {memberships.error && <Notice tone="danger" title={describeError(memberships.error) ?? ''} />}
      {memberships.data?.length === 0 && <Notice tone="info" title="No membership yet" message="Start your own profile, or register a family member you are looking for a match for." />}
      {memberships.data?.map((membership) => <MembershipCard key={membership.details.member.id} membership={membership} />)}
    </>
  );
}

export default function MembershipsScreen() {
  return (
    <ScreenContainer
      overline="Membership"
      title="My memberships"
      subtitle="Every membership you own or manage for your family, with its number, status, bureau and managers."
      actions={<ActionRow actions={[
        { label: 'Register a family member', onPress: () => router.push('/memberships/new' as Href) },
        { label: 'Accept an invitation', onPress: () => router.push('/invitation' as Href), variant: 'secondary' },
        { label: 'Branches', onPress: () => router.push('/branches' as Href), variant: 'ghost' },
      ]} />}
    >
      <RequireSession>
        <MyMemberships />
      </RequireSession>
    </ScreenContainer>
  );
}
