import { realtimeTopics, useRealtimeTopic, type RealtimeEnvelope } from '@matrimony/api-client';
import { readRealtimeConversationId } from '../helpers/readRealtimeConversationId';
import { readRealtimeSequence } from '../helpers/readRealtimeSequence';
import { useChatThreadRefresh } from './useChatThreadRefresh';
import { useRealtimeConnected } from './useRealtimeConnected';

export function useChatThreadRealtime(conversationId: string) {
  const { refreshConversation, refreshThread, catchUp } = useChatThreadRefresh(conversationId);
  const whenThisThread = (refresh: (envelope: RealtimeEnvelope) => unknown) => (envelope: RealtimeEnvelope) => void (readRealtimeConversationId(envelope) === conversationId && refresh(envelope));
  useRealtimeTopic(realtimeTopics.chatMessageSent, whenThisThread((envelope) => catchUp(readRealtimeSequence(envelope))));
  useRealtimeTopic(realtimeTopics.chatMessagesDelivered, whenThisThread(refreshConversation));
  useRealtimeTopic(realtimeTopics.chatConversationChanged, whenThisThread(refreshThread));
  useRealtimeConnected(() => void Promise.all([catchUp(), refreshConversation()]));
}
