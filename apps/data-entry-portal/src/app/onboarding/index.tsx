import { router } from 'expo-router';
import { ChoiceChips, DataTable, ScreenContainer, humanize, shortDate } from '@matrimony/ui';
import { RequireStaff } from '../../components/RequireStaff';
import { onboardingStatuses } from '../../constants/onboardingStatuses';
import { useOnboardingCases } from '../../hooks/useOnboardingCases';

function OnboardingCases() {
  const view = useOnboardingCases();
  return (
    <>
      <ChoiceChips label="Status" options={onboardingStatuses} selected={[view.status]} onChange={(selected) => view.setStatus(selected[0] ?? 'All')} />
      <DataTable
        title="Onboarding cases in your scope"
        columns={['Member', 'Channel', 'Progress', 'Next step', 'Started', 'Status']}
        rows={(view.cases.data ?? []).map((item) => ({ key: item.memberUserId, cells: [`…${item.memberUserId.slice(-6)}`, humanize(item.channel), `${item.progressPercent}%`, item.nextStep ?? '—', shortDate(item.startedOn), humanize(item.status)], onPress: () => router.navigate({ pathname: '/onboarding/[userId]', params: { userId: item.memberUserId } }) }))}
        emptyMessage="No onboarding cases in this view."
      />
    </>
  );
}

export default function OnboardingCasesScreen() {
  return (
    <ScreenContainer overline="Member Onboarding System" title="Onboarding" subtitle="Members moving from registration to a published profile, with what each one still needs.">
      <RequireStaff>
        <OnboardingCases />
      </RequireStaff>
    </ScreenContainer>
  );
}
