import { useState } from 'react';
import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { Notice, ScreenContainer, describeError } from '@matrimony/ui';
import { MemberCuration } from '../components/curation/MemberCuration';
import { MemberPicker } from '../components/curation/MemberPicker';
import { RequireStaff } from '../components/RequireStaff';
import { useCurationMembers } from '../hooks/useCurationMembers';

function Curation() {
  const view = useCurationMembers();
  const [selectedUserId, setSelectedUserId] = useState<string | null>(null);
  const member = view.members.find((item) => item.userId === selectedUserId);
  return view.matchmaker.isPending ? (
    <ActivityIndicator color={colors.primary} />
  ) : !view.matchmaker.data ? (
    <Notice tone="warning" title="You are not set up as a matchmaker" message="Match curation is for matchmakers with assigned members." />
  ) : (
    <>
      {view.error && <Notice tone="danger" title={describeError(view.error) ?? ''} />}
      <MemberPicker members={view.members} selectedUserId={selectedUserId} onSelect={setSelectedUserId} />
      {member && <MemberCuration key={member.userId} member={member} published={view.published} />}
    </>
  );
}

export default function CurationScreen() {
  return (
    <ScreenContainer overline="Phase 3 · Match engine" title="Curate matches" subtitle="Add or remove candidates for your members, with a note explaining why.">
      <RequireStaff>
        <Curation />
      </RequireStaff>
    </ScreenContainer>
  );
}
