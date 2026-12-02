import { ScreenContainer, StepIndicator } from '@matrimony/ui';
import { RequireSession } from '../../components/RequireSession';
import { FamilyRegistrationStep } from '../../components/memberships/FamilyRegistrationStep';
import { useFamilyRegistration } from '../../hooks/useFamilyRegistration';
import { familyRegistrationSteps } from '../../mappers/familyRegistrationMapper';

function FamilyRegistrationFlow() {
  const registration = useFamilyRegistration();
  return (
    <>
      <StepIndicator steps={familyRegistrationSteps} currentIndex={registration.step} />
      <FamilyRegistrationStep registration={registration} />
    </>
  );
}

export default function NewMembershipScreen() {
  return (
    <ScreenContainer overline="Family-managed membership" title="Register a family member" subtitle="Create a membership for your son, daughter or another relative and manage it for them.">
      <RequireSession>
        <FamilyRegistrationFlow />
      </RequireSession>
    </ScreenContainer>
  );
}
