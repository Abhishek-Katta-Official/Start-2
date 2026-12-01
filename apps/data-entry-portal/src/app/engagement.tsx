import { useState } from 'react';
import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { Notice, ScreenContainer, describeError } from '@matrimony/ui';
import { MemberPicker } from '../components/curation/MemberPicker';
import { MemberEngagement } from '../components/engagement/MemberEngagement';
import { RequireStaff } from '../components/RequireStaff';
import { useCurationMembers } from '../hooks/useCurationMembers';

function AssistedEngagement() {
  const view = useCurationMembers();
  const [selectedUserId, setSelectedUserId] = useState<string | null>(null);
  const member = view.members.find((item) => item.userId === selectedUserId);
  return view.matchmaker.isPending ? (
    <ActivityIndicator color={colors.primary} />
  ) : !view.matchmaker.data ? (
    <Notice tone="warning" title="You are not set up as a matchmaker" message="Interests on behalf of members are for matchmakers with assigned members." />
  ) : (
    <>
      {view.error && <Notice tone="danger" title={describeError(view.error) ?? ''} />}
      <MemberPicker members={view.members} selectedUserId={selectedUserId} onSelect={setSelectedUserId} />
      {member && <MemberEngagement key={member.userId} member={member} published={view.published} />}
    </>
  );
}

export default function EngagementScreen() {
  return (
    <ScreenContainer overline="Phase 4 · Engagement" title="Interests" subtitle="Shortlist candidates and send or answer interests on behalf of your assisted members.">
      <RequireStaff>
        <AssistedEngagement />
      </RequireStaff>
    </ScreenContainer>
  );
}
