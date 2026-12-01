import { ActionRow, ChecklistCard, Notice, ScreenContainer, describeError } from '@matrimony/ui';
import { RequireStaff } from '../components/RequireStaff';
import { WalkInFormCard } from '../components/register/WalkInFormCard';
import { registrationSteps } from '../constants/registrationSteps';
import { openMember } from '../helpers/openMember';
import { useWalkInRegistration } from '../hooks/useWalkInRegistration';

function WalkInRegistration() {
  const registration = useWalkInRegistration();
  const existing = registration.register.data?.isExisting ? registration.register.data.user : null;
  return (
    <ScreenContainer
      overline="Walk-in client"
      title="Register walk-in member"
      subtitle="Create the account for a client at the branch; you can finish the profile now or later."
      aside={<ChecklistCard title="After registration" items={registrationSteps} />}
    >
      {registration.register.error && <Notice tone="danger" title={describeError(registration.register.error) ?? ''} />}
      {existing && <Notice tone="warning" title="This phone number already belongs to a member" message={`${existing.phoneNumber} is registered. Open the existing record instead of creating a duplicate.`} />}
      {existing && <ActionRow actions={[{ label: 'Open existing member', onPress: () => openMember(existing.id) }]} />}
      <WalkInFormCard registration={registration} />
    </ScreenContainer>
  );
}

export default function RegisterScreen() {
  return (
    <RequireStaff>
      <WalkInRegistration />
    </RequireStaff>
  );
}
