import { useState } from 'react';
import { ActivityIndicator } from 'react-native';
import { useMutation } from '@tanstack/react-query';
import { profilesApi } from '@matrimony/api-client';
import { colors } from '@matrimony/config';
import { ChoiceChips, countLabel, FormCard, Notice, PremiumButton, ProfileSummaryCard, ScreenContainer } from '@matrimony/ui';
import { RequireStaff } from '../components/RequireStaff';
import { searchOptions } from '../constants/searchOptions';
import { describeError } from '../helpers/describeError';
import { describeProfileMeta } from '../helpers/describeProfileMeta';

function DatabaseSearch() {
  const [gender, setGender] = useState<string[]>([]);
  const [cities, setCities] = useState<string[]>([]);
  const [religions, setReligions] = useState<string[]>([]);
  const search = useMutation({ mutationFn: profilesApi.searchAsStaff });

  return (
    <>
      <FormCard title="Search the database" subtitle="Includes draft, submitted and rejected profiles.">
        <ChoiceChips label="Gender" options={searchOptions.genders} selected={gender} onChange={setGender} />
        <ChoiceChips label="City" options={searchOptions.cities} selected={cities} onChange={setCities} allowsMultiple />
        <ChoiceChips label="Religion" options={searchOptions.religions} selected={religions} onChange={setReligions} allowsMultiple />
        <PremiumButton label="Search" onPress={() => search.mutate({ gender: gender[0], cities, religions, pageSize: 50 })} />
      </FormCard>
      {search.isPending && <ActivityIndicator color={colors.primary} />}
      {search.error && <Notice tone="danger" title={describeError(search.error) ?? ''} />}
      {search.data && <Notice tone="info" title={countLabel(search.data.totalCount, 'profile', 'profiles')} />}
      {search.data?.items.map((card) => (
        <ProfileSummaryCard key={card.id} name={card.displayName} initials={card.initials} meta={describeProfileMeta(card)} matchLabel={`${card.completionPercent}% complete`} badges={[card.status]} />
      ))}
    </>
  );
}

export default function ProfilesScreen() {
  return (
    <ScreenContainer overline="Phase 2 · Path B" title="Profiles" subtitle="Matchmaker database search across every profile status.">
      <RequireStaff>
        <DatabaseSearch />
      </RequireStaff>
    </ScreenContainer>
  );
}
