import { useState } from 'react';
import { mapEngagementFeedback } from '../mappers/engagementFeedbackMapper';
import type { Engagement } from '../types/Engagement';
import { useSendInterest } from './useSendInterest';
import { useShortlistChanges } from './useShortlistChanges';

export function useEngagement(candidateUserId: string): Engagement {
  const [message, setMessage] = useState<string | null>(null);
  const sender = useSendInterest();
  const { add } = useShortlistChanges();
  const send = () => sender.mutate({ receiverUserId: candidateUserId, message: message?.trim() || null }, { onSuccess: () => setMessage(null) });
  return {
    isComposing: message !== null,
    message: message ?? '',
    isBusy: sender.isPending || add.isPending,
    feedback: mapEngagementFeedback(sender, add),
    changeMessage: setMessage,
    compose: () => setMessage(''),
    cancel: () => setMessage(null),
    shortlist: () => add.mutate({ candidateUserId, note: null }),
    send,
  };
}
