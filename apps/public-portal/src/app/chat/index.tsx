import { ScreenContainer } from '@matrimony/ui';
import { RequireSession } from '../../components/RequireSession';
import { ChatDashboard } from '../../components/chat/ChatDashboard';

export default function ChatScreen() {
  return (
    <ScreenContainer overline="Phase 5 · Connection" title="Chat" subtitle="Private conversations with members you are connected to.">
      <RequireSession>
        <ChatDashboard />
      </RequireSession>
    </ScreenContainer>
  );
}
