import { useState } from 'react';
import { ActivityIndicator } from 'react-native';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { bureauApi, membersApi, subscriptionsApi } from '@matrimony/api-client';
import { colors } from '@matrimony/config';
import { ChoiceChips, FormCard, InfoCard, Notice, PremiumButton, ResponsiveGrid, ScreenContainer } from '@matrimony/ui';
import { RequireSession } from '../components/RequireSession';
import { describeError } from '../helpers/describeError';
import { useMyMember } from '../hooks/useMyMember';

function BureauChoice() {
  const queryClient = useQueryClient();
  const member = useMyMember();
  const branches = useQuery({ queryKey: ['branches'], queryFn: bureauApi.listBranches });
  const [branchNames, setBranchNames] = useState<string[]>([]);
  const branch = branches.data?.find((item) => item.name === branchNames[0]);
  const matchmakers = useQuery({
    queryKey: ['matchmakers', branch?.id],
    queryFn: () => bureauApi.listMatchmakers(branch!.id),
    enabled: !!branch,
  });
  const [matchmakerNames, setMatchmakerNames] = useState<string[]>([]);
  const matchmaker = matchmakers.data?.find((item) => item.displayName === matchmakerNames[0]);

  const subscriber = useMutation({
    mutationFn: async () => {
      await subscriptionsApi.subscribe('BUREAU_SERVICE', branch!.id, matchmaker!.id);
      return membersApi.assignBureau(branch!.id, matchmaker!.id);
    },
    onSuccess: (saved) => {
      queryClient.setQueryData(['member', 'me'], saved);
      queryClient.invalidateQueries({ queryKey: ['subscriptions', 'me'] });
    },
  });

  if (branches.isPending || member.isPending) {
    return <ActivityIndicator color={colors.primary} />;
  }

  const assignedMatchmaker = member.data?.matchmakerId;

  return (
    <>
      {assignedMatchmaker && (
        <Notice tone="success" title="Your matchmaker is working for you" message="They will verify your profile and search the bureau database on your behalf." />
      )}
      <FormCard title="1. Choose a branch" subtitle="Local branches of Sri Lakshmi Marriage Bureau.">
        <ChoiceChips label="Branch" options={branches.data?.map((item) => item.name) ?? []} selected={branchNames} onChange={(names) => { setBranchNames(names); setMatchmakerNames([]); }} />
        {branch && <Notice tone="info" title={branch.address} message={branch.phoneNumber} />}
      </FormCard>
      {branch && (
        <FormCard title="2. Choose a matchmaker" subtitle="One expert owns your search.">
          {matchmakers.isPending && <ActivityIndicator color={colors.primary} />}
          <ChoiceChips label="Matchmaker" options={matchmakers.data?.map((item) => item.displayName) ?? []} selected={matchmakerNames} onChange={setMatchmakerNames} />
          {matchmaker && (
            <ResponsiveGrid>
              <InfoCard title="Experience" value={`${matchmaker.yearsOfExperience} years`} accentColor={colors.gold} />
              <InfoCard title="Languages" value={matchmaker.languages} accentColor={colors.accentPlum} />
            </ResponsiveGrid>
          )}
        </FormCard>
      )}
      {branch && matchmaker && (
        <FormCard title="3. Subscribe to the bureau service" subtitle="₹9,999 for 180 days. Payment is simulated until Razorpay is connected.">
          {subscriber.error && <Notice tone="danger" title={describeError(subscriber.error) ?? ''} />}
          {subscriber.isPending ? <ActivityIndicator color={colors.primary} /> : <PremiumButton label="Subscribe and assign my matchmaker" variant="gold" onPress={() => subscriber.mutate()} />}
        </FormCard>
      )}
    </>
  );
}

export default function BureauScreen() {
  return (
    <ScreenContainer overline="Phase 2 · Path B" title="Local marriage bureau" subtitle="Choose a branch and a matchmaker for assisted matchmaking.">
      <RequireSession>
        <BureauChoice />
      </RequireSession>
    </ScreenContainer>
  );
}
