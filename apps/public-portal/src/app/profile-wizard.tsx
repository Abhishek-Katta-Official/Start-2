import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { ScreenContainer, StepIndicator } from '@matrimony/ui';
import { RequireSession } from '../components/RequireSession';
import { BasicStep } from '../components/wizard/BasicStep';
import { CareerStep } from '../components/wizard/CareerStep';
import { ContactStep } from '../components/wizard/ContactStep';
import { FamilyStep } from '../components/wizard/FamilyStep';
import { HoroscopeStep } from '../components/wizard/HoroscopeStep';
import { LifestyleStep } from '../components/wizard/LifestyleStep';
import { PersonalStep } from '../components/wizard/PersonalStep';
import { PhotosStep } from '../components/wizard/PhotosStep';
import { PreferencesStep } from '../components/wizard/PreferencesStep';
import { ReviewStep } from '../components/wizard/ReviewStep';
import { wizardSteps } from '../constants/wizardSteps';
import { useMyPreferences } from '../hooks/useMyPreferences';
import { useMyProfile } from '../hooks/useMyProfile';
import { useWizardNavigation } from '../hooks/useWizardNavigation';
import { mapCompletedSteps } from '../mappers/completedStepsMapper';

const stepComponents = [BasicStep, PersonalStep, FamilyStep, CareerStep, LifestyleStep, HoroscopeStep, ContactStep, PhotosStep, PreferencesStep, ReviewStep];

function Wizard() {
  const profile = useMyProfile();
  const preferences = useMyPreferences();
  const navigation = useWizardNavigation(wizardSteps.length);
  const Step = stepComponents[navigation.stepIndex];
  return profile.isPending || preferences.isPending ? (
    <ActivityIndicator color={colors.primary} />
  ) : (
    <>
      <StepIndicator steps={wizardSteps} currentIndex={navigation.stepIndex} completedSteps={mapCompletedSteps(profile.data, preferences.data)} onSelect={navigation.select} />
      <Step key={navigation.stepIndex} profile={profile.data ?? null} onSaved={navigation.advance} />
    </>
  );
}

export default function ProfileWizardScreen() {
  return (
    <ScreenContainer overline="Phase 1 · Profile creation" title="Profile wizard" subtitle="Ten short steps, including a mandatory profile photo. Every step saves as a draft.">
      <RequireSession>
        <Wizard />
      </RequireSession>
    </ScreenContainer>
  );
}
