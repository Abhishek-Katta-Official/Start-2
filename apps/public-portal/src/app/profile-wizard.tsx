import { useState } from 'react';
import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { ScreenContainer, StepIndicator } from '@matrimony/ui';
import { RequireSession } from '../components/RequireSession';
import { BasicStep } from '../components/wizard/BasicStep';
import { CareerStep } from '../components/wizard/CareerStep';
import { ContactStep } from '../components/wizard/ContactStep';
import { FamilyStep } from '../components/wizard/FamilyStep';
import { LifestyleStep } from '../components/wizard/LifestyleStep';
import { PersonalStep } from '../components/wizard/PersonalStep';
import { PreferencesStep } from '../components/wizard/PreferencesStep';
import { ReviewStep } from '../components/wizard/ReviewStep';
import { wizardSteps } from '../constants/wizardSteps';
import { useMyPreferences } from '../hooks/useMyPreferences';
import { useMyProfile } from '../hooks/useMyProfile';

const stepComponents = [BasicStep, PersonalStep, FamilyStep, CareerStep, LifestyleStep, ContactStep, PreferencesStep, ReviewStep];
const sectionNames = ['Basic', 'Personal', 'Family', 'Career', 'Lifestyle', 'Contact'];

function Wizard() {
  const profile = useMyProfile();
  const preferences = useMyPreferences();
  const [stepIndex, setStepIndex] = useState(0);

  if (profile.isPending || preferences.isPending) {
    return <ActivityIndicator color={colors.primary} />;
  }

  const completed = sectionNames
    .map((name, index) => (profile.data?.completedSections.includes(name) ? index : -1))
    .filter((index) => index >= 0)
    .concat(preferences.data ? [6] : []);
  const Step = stepComponents[stepIndex];

  return (
    <>
      <StepIndicator steps={wizardSteps} currentIndex={stepIndex} completedSteps={completed} onSelect={setStepIndex} />
      <Step key={stepIndex} profile={profile.data ?? null} onSaved={() => setStepIndex((index) => Math.min(index + 1, wizardSteps.length - 1))} />
    </>
  );
}

export default function ProfileWizardScreen() {
  return (
    <ScreenContainer overline="Phase 1 · Profile creation" title="Profile wizard" subtitle="Eight short steps. Every step saves as a draft.">
      <RequireSession>
        <Wizard />
      </RequireSession>
    </ScreenContainer>
  );
}
