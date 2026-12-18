import { ActivityIndicator, StyleSheet, View } from 'react-native';
import { colors, spacing } from '@matrimony/config';
import { FormCard, Notice, describeError } from '@matrimony/ui';
import { useChatThread } from '../../hooks/useChatThread';
import { describeConversationNote } from '../../mappers/chatMapper';
import type { ChatThreadProps } from '../../types/ChatThreadProps';
import { ChatComposer } from './ChatComposer';
import { ChatMessageBubble } from './ChatMessageBubble';
import { ChatSafetyActions } from './ChatSafetyActions';

export function ChatThread({ conversationId }: ChatThreadProps) {
  const thread = useChatThread(conversationId);
  const conversation = thread.conversation.data;
  return (
    <FormCard title={thread.partnerName ?? conversation?.conversationNumber ?? 'Conversation'} subtitle={conversation?.conversationNumber}>
      {thread.messages.isPending && <ActivityIndicator color={colors.primary} />}
      {thread.error && <Notice tone="danger" title={describeError(thread.error) ?? ''} />}
      {conversation && describeConversationNote(conversation) && <Notice tone="warning" title={describeConversationNote(conversation) ?? ''} />}
      {thread.messages.data?.messages.length === 0 && <Notice tone="info" title="No messages yet. Say hello." />}
      <View style={styles.messages}>
        {thread.messages.data?.messages.map((message) => <ChatMessageBubble key={message.id} message={message} onDelete={thread.remove} deliveryState={thread.deliveryStateOf(message)} />)}
      </View>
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

const styles = StyleSheet.create({
  messages: { gap: spacing.sm },
});
