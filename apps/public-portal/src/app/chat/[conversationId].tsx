import { useLocalSearchParams } from 'expo-router';
import { ScreenContainer } from '@matrimony/ui';
import { RequireSession } from '../../components/RequireSession';
import { ChatThread } from '../../components/chat/ChatThread';

export default function ChatConversationScreen() {
  const { conversationId } = useLocalSearchParams<{ conversationId: string }>();
  return (
    <ScreenContainer overline="Chat" title="Conversation" subtitle="New messages appear as they arrive. Report anything that makes you uncomfortable.">
      <RequireSession>
        <ChatThread conversationId={conversationId} />
      </RequireSession>
    </ScreenContainer>
  );
}
