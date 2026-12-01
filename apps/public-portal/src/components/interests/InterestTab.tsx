import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { InterestCard, Notice, describeError } from '@matrimony/ui';
import { useInterestInbox } from '../../hooks/useInterestInbox';
import { describeDailyUsage } from '../../mappers/interestInboxMapper';
import type { InterestTabProps } from '../../types/InterestTabProps';

export function InterestTab({ direction }: InterestTabProps) {
  const { inbox, act, onAct } = useInterestInbox();
  const items = (direction === 'Received' ? inbox.data?.received : inbox.data?.sent) ?? [];
  return (
    <>
      {inbox.isPending && <ActivityIndicator color={colors.primary} />}
      {(inbox.error ?? act.error) && <Notice tone="danger" title={describeError(inbox.error ?? act.error) ?? ''} />}
      {direction === 'Sent' && inbox.data && <Notice tone="info" title={describeDailyUsage(inbox.data)} />}
      {inbox.data && items.length === 0 && (
        <Notice tone="info" title={direction === 'Received' ? 'No interests received yet' : 'You have not sent any interests yet'} message="Send interests from Matches or Search." />
      )}
      {items.map((interest) => (
        <InterestCard key={interest.id} interest={interest} onAct={onAct} />
      ))}
    </>
  );
}
