import { router, useLocalSearchParams } from 'expo-router';
import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { onboardingApi } from '@matrimony/api-client';
import { ActionRow, Notice, OnboardingProgressPanel, ScreenContainer } from '@matrimony/ui';
import { RequireStaff } from '../../components/RequireStaff';
import { OnboardingStaffActions } from '../../components/onboarding/OnboardingStaffActions';
import { useOnboardingCase } from '../../hooks/useOnboardingCase';
import type { OnboardingStaffActionsProps } from '../../types/OnboardingStaffActionsProps';

function OnboardingCaseBody({ userId }: Pick<OnboardingStaffActionsProps, 'userId'>) {
  const view = useOnboardingCase(userId);
  return view.onboarding.isPending ? (
    <ActivityIndicator color={colors.primary} />
  ) : view.onboarding.data ? (
    <>
      {view.action.error && <Notice tone="danger" title={view.action.error} />}
      <OnboardingProgressPanel onboarding={view.onboarding.data} />
      <OnboardingStaffActions userId={userId} view={view} />
      <ActionRow actions={[{ label: 'Open member record', onPress: () => router.navigate({ pathname: '/members/[userId]', params: { userId } }), variant: 'ghost' }]} />
    </>
  ) : (
    <>
      <Notice tone="info" title="No onboarding case yet" message="Start one to track this member from registration to publication." />
      <ActionRow actions={[{ label: 'Start bureau-assisted onboarding', onPress: () => view.run(() => onboardingApi.start(userId, 'Bureau')) }]} />
    </>
  );
}

export default function OnboardingCaseScreen() {
  const { userId } = useLocalSearchParams<{ userId: string }>();
  return (
    <ScreenContainer overline="Member Onboarding System" title="Onboarding case" subtitle="Steps, open issues and history for one member. Approval checks every required step first.">
      <RequireStaff>
        <OnboardingCaseBody userId={userId} />
      </RequireStaff>
    </ScreenContainer>
  );
}
