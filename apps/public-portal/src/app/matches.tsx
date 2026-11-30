import { ActivityIndicator } from 'react-native';
import { useQuery } from '@tanstack/react-query';
import { router } from 'expo-router';
import { describeError } from '../helpers/describeError';
import { profilesApi } from '@matrimony/api-client';
import { colors } from '@matrimony/config';
import { countLabel, Notice, PremiumButton, ProfileSummaryCard, ScreenContainer } from '@matrimony/ui';
import { RequireSession } from '../components/RequireSession';
import { describeProfileMeta } from '../helpers/describeProfileMeta';
import { useMyPreferences } from '../hooks/useMyPreferences';
import { useMyProfile } from '../hooks/useMyProfile';

function MatchList() {
  const profile = useMyProfile();
  const preferences = useMyPreferences();
  const isReady = profile.isSuccess && preferences.isSuccess;
  const preference = preferences.data;

  const matches = useQuery({
    queryKey: ['matches', preference],
    enabled: isReady && profile.data?.status === 'Published',
    queryFn: () =>
      profilesApi.search({
        gender: profile.data?.basic.gender === 'Male' ? 'Female' : 'Male',
        minAge: preference?.minAge ?? undefined,
        maxAge: preference?.maxAge ?? undefined,
        maritalStatuses: preference?.maritalStatuses ?? [],
        rankReligions: preference?.religions ?? [],
        rankCities: preference?.cities ?? [],
        rankEducations: preference?.educations ?? [],
        rankMotherTongues: preference?.motherTongues ?? [],
      }),
  });

  if (!isReady) {
    return <ActivityIndicator color={colors.primary} />;
  }
  if (profile.data?.status !== 'Published') {
    return <Notice tone="warning" title="Your profile is not published yet" message="Matches appear once a matchmaker verifies your profile." />;
  }
  if (!preference) {
    return (
      <>
        <Notice tone="info" title="Set your partner preferences" message="Matches are based on what you are looking for." />
        <PremiumButton label="Set preferences" onPress={() => router.navigate('/profile-wizard')} />
      </>
    );
  }

  return (
    <>
      {matches.isPending && <ActivityIndicator color={colors.primary} />}
      {matches.error && <Notice tone="danger" title={describeError(matches.error) ?? ''} />}
      {matches.data && <Notice tone="info" title={countLabel(matches.data.totalCount, 'match for your preferences', 'matches for your preferences')} message="Phase 3 adds the full match engine with weights and horoscope." />}
      {matches.data?.items.map((card) => (
        <ProfileSummaryCard
          key={card.id}
          name={card.displayName}
          initials={card.initials}
          meta={describeProfileMeta(card)}
          matchLabel={card.matchScore != null ? `${card.matchScore}% preference match · ${card.matchedCriteria.join(', ') || 'no ranked criteria'}` : undefined}
          badges={['Verified']}
        />
      ))}
    </>
  );
}

export default function MatchesScreen() {
  return (
    <ScreenContainer overline="Phase 2 · Path A" title="Matches" subtitle="Published profiles that fit your partner preferences, best fit first.">
      <RequireSession>
        <MatchList />
      </RequireSession>
    </ScreenContainer>
  );
}
