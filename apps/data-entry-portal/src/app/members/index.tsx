import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { Notice, ProfileSummaryCard, ScreenContainer, countLabel, describeError } from '@matrimony/ui';
import { RequireStaff } from '../components/RequireStaff';
import { useAssignedMembers } from '../hooks/useAssignedMembers';

function AssignedMembers() {
  const view = useAssignedMembers();
  return view.matchmaker.isPending ? (
    <ActivityIndicator color={colors.primary} />
  ) : !view.matchmaker.data ? (
    <Notice tone="warning" title="You are not set up as a matchmaker" message="Assigned members are shown to matchmaker accounts." />
  ) : (
    <>
      <Notice tone="info" title={`${view.matchmaker.data.displayName} · ${countLabel(view.cards.length, 'assigned member', 'assigned members')}`} message="Members who subscribed to the bureau service with you." />
      {view.error && <Notice tone="danger" title={describeError(view.error) ?? ''} />}
      {view.cards.map(({ key, ...card }) => (
        <ProfileSummaryCard key={key} {...card} />
      ))}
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
