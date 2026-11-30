import { useState } from 'react';
import { ActivityIndicator } from 'react-native';
import { useMutation } from '@tanstack/react-query';
import { router } from 'expo-router';
import { ApiError, profilesApi } from '@matrimony/api-client';
import { colors } from '@matrimony/config';
import { ChoiceChips, countLabel, FormCard, Notice, PremiumButton, ProfileSummaryCard, ScreenContainer, TextField } from '@matrimony/ui';
import { FieldRow } from '../components/FieldRow';
import { RequireSession } from '../components/RequireSession';
import { profileOptions } from '../constants/profileOptions';
import { describeProfileMeta } from '../helpers/describeProfileMeta';
import { toNumberOrNull } from '../helpers/toNumberOrNull';
import { useMyProfile } from '../hooks/useMyProfile';

function SearchPanel() {
  const profile = useMyProfile();
  const defaultGender = profile.data?.basic.gender === 'Male' ? 'Female' : 'Male';
  const [gender, setGender] = useState<string[]>([defaultGender]);
  const [minAge, setMinAge] = useState('');
  const [maxAge, setMaxAge] = useState('');
  const [cities, setCities] = useState<string[]>([]);
  const [religions, setReligions] = useState<string[]>([]);
  const [educations, setEducations] = useState<string[]>([]);
  const [motherTongues, setMotherTongues] = useState<string[]>([]);
  const search = useMutation({ mutationFn: profilesApi.search });

  const run = () =>
    search.mutate({
      gender: gender[0],
      minAge: toNumberOrNull(minAge) ?? undefined,
      maxAge: toNumberOrNull(maxAge) ?? undefined,
      cities,
      religions,
      educations,
      motherTongues,
    });

  const error = search.error instanceof ApiError ? search.error : null;

  return (
    <>
      <FormCard title="Filters" subtitle="Education and mother tongue need the Basic plan or higher.">
        <ChoiceChips label="Looking for" options={profileOptions.genders} selected={gender} onChange={setGender} />
        <FieldRow>
          <TextField label="Minimum age" value={minAge} onChangeText={setMinAge} keyboardType="number-pad" maxLength={2} />
          <TextField label="Maximum age" value={maxAge} onChangeText={setMaxAge} keyboardType="number-pad" maxLength={2} />
        </FieldRow>
        <ChoiceChips label="City" options={profileOptions.cities} selected={cities} onChange={setCities} allowsMultiple />
        <ChoiceChips label="Religion" options={profileOptions.religions} selected={religions} onChange={setReligions} allowsMultiple />
        <ChoiceChips label="Education (Basic plan+)" options={profileOptions.educations} selected={educations} onChange={setEducations} allowsMultiple />
        <ChoiceChips label="Mother tongue (Basic plan+)" options={profileOptions.motherTongues} selected={motherTongues} onChange={setMotherTongues} allowsMultiple />
        <PremiumButton label="Search" onPress={run} />
      </FormCard>
      {search.isPending && <ActivityIndicator color={colors.primary} />}
      {error && <Notice tone={error.code === 'search.upgrade_required' ? 'warning' : 'danger'} title={error.message} />}
      {error?.code === 'search.upgrade_required' && <PremiumButton label="See plans" variant="gold" onPress={() => router.navigate('/plans')} />}
      {search.data && <Notice tone="info" title={countLabel(search.data.totalCount, 'profile found', 'profiles found')} />}
      {search.data?.items.map((card) => (
        <ProfileSummaryCard key={card.id} name={card.displayName} initials={card.initials} meta={describeProfileMeta(card)} badges={['Verified']} />
      ))}
    </>
  );
}

export default function SearchScreen() {
  return (
    <ScreenContainer overline="Phase 2 · Path A" title="Search" subtitle="Filter published, verified profiles.">
      <RequireSession>
        <SearchPanel />
      </RequireSession>
    </ScreenContainer>
  );
}
