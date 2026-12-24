import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { FormCard, Notice, describeError } from '@matrimony/ui';
import { useChatThread } from '../../hooks/useChatThread';
import { describeConversationNote } from '../../mappers/chatMapper';
import type { ChatThreadProps } from '../../types/ChatThreadProps';
import { ChatComposer } from './ChatComposer';
import { ChatMessageList } from './ChatMessageList';
import { ChatSafetyActions } from './ChatSafetyActions';
import { LiveUpdatesNotice } from './LiveUpdatesNotice';

export function ChatThread({ conversationId }: ChatThreadProps) {
  const thread = useChatThread(conversationId);
  const conversation = thread.conversation.data;
  return (
    <FormCard title={thread.partnerName ?? conversation?.conversationNumber ?? 'Conversation'} subtitle={conversation?.conversationNumber}>
      {thread.messages.isPending && <ActivityIndicator color={colors.primary} />}
      {thread.error && <Notice tone="danger" title={describeError(thread.error) ?? ''} />}
      {conversation && describeConversationNote(conversation) && <Notice tone="warning" title={describeConversationNote(conversation) ?? ''} />}
      {thread.messages.data?.messages.length === 0 && <Notice tone="info" title="No messages yet. Say hello." />}
      <ChatMessageList page={thread.messages.data} onDelete={thread.remove} deliveryStateOf={thread.deliveryStateOf} />
      <LiveUpdatesNotice />
      {conversation?.canSend && <ChatComposer draft={thread.draft} onChangeDraft={thread.setDraft} onSend={thread.send} isSending={thread.isSending} />}
      <ChatSafetyActions
        canClose={conversation?.status === 'Active'}
        isReported={thread.report.isSuccess}
        onClose={() => thread.close.mutate()}
        onReport={thread.report.mutate}
      />
    </FormCard>
  );
}
