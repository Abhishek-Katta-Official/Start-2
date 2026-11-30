import { useState } from 'react';
import { ActivityIndicator } from 'react-native';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { profilesApi } from '@matrimony/api-client';
import { colors } from '@matrimony/config';
import { countLabel, FormCard, Notice, PremiumButton, ProfileSummaryCard, ScreenContainer, TextField } from '@matrimony/ui';
import { RequireStaff } from '../components/RequireStaff';
import { describeError } from '../helpers/describeError';
import { describeProfileMeta } from '../helpers/describeProfileMeta';

function VerificationQueue() {
  const queryClient = useQueryClient();
  const queue = useQuery({ queryKey: ['review-queue'], queryFn: profilesApi.listReviewQueue });
  const [rejectingId, setRejectingId] = useState<string | null>(null);
  const [reason, setReason] = useState('');
  const refresh = () => queryClient.invalidateQueries({ queryKey: ['review-queue'] });

  const approver = useMutation({ mutationFn: profilesApi.approve, onSuccess: refresh });
  const rejecter = useMutation({
    mutationFn: ({ id, text }: { id: string; text: string }) => profilesApi.reject(id, text),
    onSuccess: () => {
      setRejectingId(null);
      setReason('');
      refresh();
    },
  });

  if (queue.isPending) {
    return <ActivityIndicator color={colors.primary} />;
  }

  const error = describeError(queue.error ?? approver.error ?? rejecter.error);

  return (
    <>
      {error && <Notice tone="danger" title={error} />}
      <Notice tone="info" title={countLabel(queue.data?.length ?? 0, 'profile waiting', 'profiles waiting')} message="Approve to publish a profile, or reject with a reason the member will see." />
      {queue.data?.map((card) => (
        <ProfileSummaryCard
          key={card.id}
          name={card.displayName}
          initials={card.initials}
          meta={describeProfileMeta(card)}
          matchLabel={`Submitted ${card.submittedOn ? new Date(card.submittedOn).toLocaleString() : ''} · ${card.completionPercent}% complete`}
          badges={[card.status]}
        >
          <PremiumButton label="Approve" onPress={() => approver.mutate(card.id)} />
          <PremiumButton label="Reject" variant="secondary" onPress={() => setRejectingId(card.id)} />
        </ProfileSummaryCard>
      ))}
      {rejectingId && (
        <FormCard title="Reason for rejection" subtitle="The member sees this and can fix the profile.">
          <TextField label="Reason" value={reason} onChangeText={setReason} multiline />
          <PremiumButton label="Send rejection" variant="gold" onPress={() => rejecter.mutate({ id: rejectingId, text: reason })} />
          <PremiumButton label="Cancel" variant="ghost" onPress={() => setRejectingId(null)} />
        </FormCard>
      )}
    </>
  );
}

export default function VerificationScreen() {
  return (
    <ScreenContainer overline="Phase 1 · Verification" title="Verification queue" subtitle="Profiles submitted by members, oldest first.">
      <RequireStaff>
        <VerificationQueue />
      </RequireStaff>
    </ScreenContainer>
  );
}
