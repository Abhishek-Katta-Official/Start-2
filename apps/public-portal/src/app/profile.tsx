import { useState } from 'react';
import { ActivityIndicator } from 'react-native';
import { useMutation, useQueryClient } from '@tanstack/react-query';
import { router } from 'expo-router';
import { membersApi, sessionStore, useSession } from '@matrimony/api-client';
import { colors } from '@matrimony/config';
import { ChoiceChips, FormCard, InfoCard, Notice, PremiumButton, ResponsiveGrid, ScreenContainer, StatusBadge, humanize } from '@matrimony/ui';
import { RequireSession } from '../components/RequireSession';
import { profileOptions } from '../constants/profileOptions';
import { describeError } from '../helpers/describeError';
import { useMyMember } from '../hooks/useMyMember';
import { useMyProfile } from '../hooks/useMyProfile';

const statusTones = { Draft: 'pending', Submitted: 'pending', Published: 'verified', Rejected: 'rejected', Suspended: 'rejected' } as const;

function ProfileOverview() {
  const session = useSession();
  const queryClient = useQueryClient();
  const member = useMyMember();
  const profile = useMyProfile();
  const [profileFor, setProfileFor] = useState<string[]>(['Myself']);
  const starter = useMutation({
    mutationFn: membersApi.start,
    onSuccess: (saved) => {
      queryClient.setQueryData(['member', 'me'], saved);
      router.navigate('/profile-wizard');
    },
  });

  if (member.isPending || profile.isPending) {
    return <ActivityIndicator color={colors.primary} />;
  }

  if (!member.data) {
    return (
      <FormCard title="Who is this profile for?" subtitle="Parents and relatives can create a profile on behalf of the candidate.">
        <ChoiceChips label="Profile for" options={profileOptions.profileFor} selected={profileFor} onChange={setProfileFor} />
        {starter.error && <Notice tone="danger" title={describeError(starter.error) ?? ''} />}
        <PremiumButton label="Start my profile" onPress={() => starter.mutate(profileFor[0] ?? 'Myself')} />
      </FormCard>
    );
  }

  const status = profile.data?.status ?? 'Draft';

  return (
    <>
      <ResponsiveGrid>
        <InfoCard title="Completion" value={`${profile.data?.completionPercent ?? 0}%`} description="Fill every section for better matches." accentColor={colors.gold} />
        <InfoCard title="Profile for" value={humanize(member.data.profileFor)} description={`Created as ${humanize(member.data.creationMode)}`} accentColor={colors.accentPlum} />
        <InfoCard title="Matchmaking path" value={humanize(member.data.matchmakingPath)} description="Self-service or an assisted bureau." accentColor={colors.accentEmerald} />
      </ResponsiveGrid>
      <StatusBadge label={status} tone={statusTones[status]} />
      {status === 'Submitted' && <Notice tone="info" title="Waiting for verification" message="A matchmaker will review your profile shortly." />}
      {status === 'Published' && <Notice tone="success" title="Your profile is verified and published" message="Choose how you want to find matches." />}
      {status === 'Rejected' && <Notice tone="danger" title="Changes requested" message={profile.data?.rejectionReason ?? undefined} />}
      <ResponsiveGrid>
        {status !== 'Submitted' && <PremiumButton label={status === 'Published' ? 'Edit profile' : 'Continue profile'} onPress={() => router.navigate('/profile-wizard')} />}
        {status === 'Published' && <PremiumButton label="Choose matchmaking path" variant="gold" onPress={() => router.navigate('/path')} />}
        <PremiumButton
          label={`Sign out ${session?.user.phoneNumber ?? ''}`}
          variant="ghost"
          onPress={() => {
            sessionStore.clear();
            queryClient.clear();
            router.replace('/');
          }}
        />
      </ResponsiveGrid>
    </>
  );
}

export default function ProfileScreen() {
  return (
    <ScreenContainer overline="Phase 1 · Onboarding" title="My Profile" subtitle="Your biodata, verification status and next step.">
      <RequireSession>
        <ProfileOverview />
      </RequireSession>
    </ScreenContainer>
  );
}
