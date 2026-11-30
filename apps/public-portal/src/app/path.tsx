import { useMutation, useQueryClient } from '@tanstack/react-query';
import { router } from 'expo-router';
import { membersApi } from '@matrimony/api-client';
import { colors } from '@matrimony/config';
import { InfoCard, Notice, PremiumButton, ResponsiveGrid, ScreenContainer } from '@matrimony/ui';
import { RequireSession } from '../components/RequireSession';
import { describeError } from '../helpers/describeError';
import { useMyProfile } from '../hooks/useMyProfile';

function PathChoice() {
  const queryClient = useQueryClient();
  const profile = useMyProfile();
  const chooser = useMutation({
    mutationFn: membersApi.choosePath,
    onSuccess: (member) => {
      queryClient.setQueryData(['member', 'me'], member);
      router.navigate(member.matchmakingPath === 'SelfService' ? '/plans' : '/bureau');
    },
  });

  if (profile.data?.status !== 'Published') {
    return <Notice tone="warning" title="Finish verification first" message="You can choose a path once a matchmaker has published your profile." />;
  }

  return (
    <>
      {chooser.error && <Notice tone="danger" title={describeError(chooser.error) ?? ''} />}
      <ResponsiveGrid>
        <InfoCard title="Path A · Self-service" value="Digital" description="Choose a plan from Free to Luxury, search and filter profiles, and view matches yourself." accentColor={colors.accentEmerald} />
        <InfoCard title="Path B · Assisted" value="Bureau" description="Choose a local branch and a matchmaker who verifies your profile and searches the database for you." accentColor={colors.gold} />
      </ResponsiveGrid>
      <ResponsiveGrid>
        <PremiumButton label="Go self-service" onPress={() => chooser.mutate('SelfService')} />
        <PremiumButton label="Choose a bureau" variant="gold" onPress={() => chooser.mutate('Assisted')} />
      </ResponsiveGrid>
    </>
  );
}

export default function PathScreen() {
  return (
    <ScreenContainer overline="Phase 2 · Matchmaking path" title="Choose your path" subtitle="You can change this later.">
      <RequireSession>
        <PathChoice />
      </RequireSession>
    </ScreenContainer>
  );
}
