import { router } from 'expo-router';
import { ActionRow, FormCard, Notice, ScreenContainer, TextField, describeError } from '@matrimony/ui';
import { RequireSession } from '../components/RequireSession';
import { useInvitationAcceptance } from '../hooks/useInvitationAcceptance';

function InvitationForm() {
  const invitation = useInvitationAcceptance();
  return (
    <FormCard title="Enter your invitation code" subtitle="A family member or the bureau gave you a 10-character code. You get exactly the access they chose.">
      {invitation.accept.error && <Notice tone="danger" title={describeError(invitation.accept.error) ?? ''} />}
      {invitation.accept.isSuccess && <Notice tone="success" title="You are now linked to the membership" />}
      <TextField label="Invitation code" value={invitation.code} onChangeText={invitation.setCode} maxLength={12} isRequired />
      <ActionRow actions={[
        { label: invitation.accept.isPending ? 'Checking…' : 'Accept invitation', onPress: () => invitation.accept.mutate() },
        { label: 'My memberships', onPress: () => router.push('/memberships'), variant: 'ghost' },
      ]} />
    </FormCard>
  );
}

export default function InvitationScreen() {
  return (
    <ScreenContainer overline="Membership" title="Accept an invitation" subtitle="Join a membership you were invited to manage.">
      <RequireSession>
        <InvitationForm />
      </RequireSession>
    </ScreenContainer>
  );
}
