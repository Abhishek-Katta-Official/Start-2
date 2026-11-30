import { ActivityIndicator } from 'react-native';
import { useQuery } from '@tanstack/react-query';
import { bureauApi, membersApi, nullWhenNotFound, profilesApi } from '@matrimony/api-client';
import { colors } from '@matrimony/config';
import { countLabel, humanize, Notice, ProfileSummaryCard, ScreenContainer } from '@matrimony/ui';
import { RequireStaff } from '../components/RequireStaff';
import { describeError } from '../helpers/describeError';
import { describeProfileMeta } from '../helpers/describeProfileMeta';

function AssignedMembers() {
  const me = useQuery({ queryKey: ['matchmaker', 'me'], queryFn: () => bureauApi.readMyMatchmakerRecord().catch(nullWhenNotFound) });
  const assigned = useQuery({
    queryKey: ['assigned', me.data?.id],
    queryFn: () => membersApi.listAssigned(me.data!.id),
    enabled: !!me.data,
  });
  const profiles = useQuery({ queryKey: ['staff-search', 'all'], queryFn: () => profilesApi.searchAsStaff({ pageSize: 50 }) });

  if (me.isPending) {
    return <ActivityIndicator color={colors.primary} />;
  }
  if (!me.data) {
    return <Notice tone="warning" title="You are not set up as a matchmaker" message="Assigned members are shown to matchmaker accounts." />;
  }

  const error = describeError(assigned.error ?? profiles.error);

  return (
    <>
      <Notice tone="info" title={`${me.data.displayName} · ${countLabel(assigned.data?.length ?? 0, 'assigned member', 'assigned members')}`} message="Members who subscribed to the bureau service with you." />
      {error && <Notice tone="danger" title={error} />}
      {assigned.data?.map((member) => {
        const card = profiles.data?.items.find((item) => item.ownerUserId === member.userId);
        return (
          <ProfileSummaryCard
            key={member.id}
            name={card?.displayName ?? 'Profile not started'}
            initials={card?.initials ?? '?'}
            meta={card ? describeProfileMeta(card) : `Profile for ${humanize(member.profileFor)}`}
            matchLabel={`Path: ${humanize(member.matchmakingPath)}`}
            badges={card ? [card.status] : []}
          />
        );
      })}
    </>
  );
}

export default function MembersScreen() {
  return (
    <ScreenContainer overline="Phase 2 · Path B" title="My members" subtitle="Assisted members assigned to you.">
      <RequireStaff>
        <AssignedMembers />
      </RequireStaff>
    </ScreenContainer>
  );
}
