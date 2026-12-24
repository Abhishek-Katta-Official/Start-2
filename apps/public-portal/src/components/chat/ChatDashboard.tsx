import { router, type Href } from 'expo-router';
import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { Notice, ResponsiveGrid, describeError } from '@matrimony/ui';
import { useChatConversations } from '../../hooks/useChatConversations';
import { ConversationCard } from './ConversationCard';
import { LiveUpdatesNotice } from './LiveUpdatesNotice';
import { StartChatCard } from './StartChatCard';

export function ChatDashboard() {
  const { conversations, open, names, startable, error } = useChatConversations();
  return (
    <>
      <LiveUpdatesNotice />
      {conversations.isPending && <ActivityIndicator color={colors.primary} />}
      {error && <Notice tone="danger" title={describeError(error) ?? ''} />}
      {conversations.data?.length === 0 && startable.length === 0 && (
        <Notice tone="info" title="No conversations yet" message="Chat opens when a member accepts your interest, or you accept theirs." />
      )}
      <ResponsiveGrid>
        {conversations.data?.map((conversation) => (
          <ConversationCard
            key={conversation.id}
            conversation={conversation}
            name={names[conversation.otherMemberUserId] ?? conversation.conversationNumber}
            onOpen={(id) => router.push(`/chat/${id}` as Href)}
          />
        ))}
        {startable.map((connection) => (
          <StartChatCard key={connection.id} connection={connection} onStart={open.mutate} />
        ))}
      </ResponsiveGrid>
    </>
  );
}
