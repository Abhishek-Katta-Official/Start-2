import { router } from 'expo-router';
import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { ActionRow, Notice, OnboardingProgressPanel, ScreenContainer } from '@matrimony/ui';
import { RequireSession } from '../components/RequireSession';
import { onboardingStepRoutes } from '../constants/onboardingStepRoutes';
import { useMyOnboarding } from '../hooks/useMyOnboarding';

function Onboarding() {
  const { onboarding, action, start, submit } = useMyOnboarding();
  return onboarding.isPending ? (
    <ActivityIndicator color={colors.primary} />
  ) : onboarding.data ? (
    <>
      {action.error && <Notice tone="danger" title={action.error} />}
      <OnboardingProgressPanel onboarding={onboarding.data} onOpenStep={(code) => onboardingStepRoutes[code] && router.navigate(onboardingStepRoutes[code] as never)} />
      <ActionRow actions={[{ label: 'Continue my profile', onPress: () => router.navigate('/profile-wizard') }, ...(['ProfileInProgress', 'ResubmissionRequired'].includes(onboarding.data.status) ? [{ label: 'Submit for review', onPress: submit, variant: 'gold' as const }] : [])]} />
    </>
  ) : (
    <>
      {action.error && <Notice tone="danger" title={action.error} />}
      <Notice tone="info" title="Start your onboarding" message="We will guide you from registration to a published profile: membership, profile, preferences, photos, consent, verification and approval." />
      <ActionRow actions={[{ label: 'Start onboarding', onPress: start }]} />
    </>
  );
}

export default function OnboardingScreen() {
  return (
    <ScreenContainer overline="Member Onboarding System" title="Onboarding" subtitle="Every step from registration to a published profile, in one place.">
      <RequireSession>
        <Onboarding />
      </RequireSession>
    </ScreenContainer>
  );
}
